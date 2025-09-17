using UnityEngine;
using UnityEngine.UIElements;
using MedievalMerchant.Trading;
using MedievalMerchant.Inventory;
using MedievalMerchant.Player;

namespace MedievalMerchant.UI
{
    public class TradingUIToolkit : MonoBehaviour
    {
        [Header("UI Documents")]
        [SerializeField] private UIDocument uiDocument;

        private VisualElement root;
        private VisualElement tradingPanel;
        private Label merchantNameLabel;
        private Label playerCoinsLabel;
        private Button closeButton;
        private ScrollView merchantItemsList;
        private ScrollView playerItemsList;

        private Merchant currentMerchant;
        private PlayerInventory playerInventory;
        private PlayerController playerController;

        public static TradingUIToolkit Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            if (uiDocument == null)
                uiDocument = GetComponent<UIDocument>();

            root = uiDocument.rootVisualElement;

            // Get UI elements
            tradingPanel = root.Q<VisualElement>("trading-panel");
            merchantNameLabel = root.Q<Label>("merchant-name");
            playerCoinsLabel = root.Q<Label>("player-coins");
            closeButton = root.Q<Button>("close-button");
            merchantItemsList = root.Q<ScrollView>("merchant-items-list");
            playerItemsList = root.Q<ScrollView>("player-items-list");

            // Setup button events
            if (closeButton != null)
                closeButton.clicked += CloseTradingUI;

            // Hide panel initially
            if (tradingPanel != null)
                tradingPanel.style.display = DisplayStyle.None;
        }

        private void Start()
        {
            // Find player components
            playerInventory = FindObjectOfType<PlayerInventory>();
            playerController = FindObjectOfType<PlayerController>();

            if (playerInventory != null)
            {
                playerInventory.OnCoinsChanged += UpdateCoinsDisplay;
            }
        }

        public void OpenTradingUI(Merchant merchant)
        {
            if (merchant == null || !merchant.IsInteractable) return;

            currentMerchant = merchant;

            // Show panel
            if (tradingPanel != null)
                tradingPanel.style.display = DisplayStyle.Flex;

            // Update merchant info
            if (merchantNameLabel != null)
                merchantNameLabel.text = merchant.Data.merchantName;

            // Update coin display
            UpdateCoinsDisplay(playerInventory?.CurrentCoins ?? 0);

            // Populate inventories
            PopulateMerchantInventory();
            PopulatePlayerInventory();

            // Show cursor for UI interaction and disable camera look
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;

            // Disable camera movement
            if (playerController != null)
                playerController.SetLookInputEnabled(false);

            // Hide interaction prompt since UI is now open
            if (GameHUDToolkit.Instance != null)
                GameHUDToolkit.Instance.HideInteractionPrompt();
        }

        public void CloseTradingUI()
        {
            if (tradingPanel != null)
                tradingPanel.style.display = DisplayStyle.None;

            currentMerchant = null;

            // Hide cursor for gameplay and re-enable camera look
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;

            // Re-enable camera movement
            if (playerController != null)
                playerController.SetLookInputEnabled(true);

            // Restore interaction prompt if still near merchant
            if (GameHUDToolkit.Instance != null && currentMerchant != null)
                GameHUDToolkit.Instance.ShowInteractionPrompt(currentMerchant.Data.merchantName);
        }

        private void UpdateCoinsDisplay(int coins)
        {
            if (playerCoinsLabel != null)
                playerCoinsLabel.text = $"Coins: {coins}";
        }

        private void PopulateMerchantInventory()
        {
            if (merchantItemsList == null) return;

            // Clear existing items
            merchantItemsList.Clear();

            // Add merchant's items
            var merchantItems = currentMerchant.GetAvailableItems();
            foreach (var item in merchantItems)
            {
                if (item.quantity > 0)
                {
                    CreateMerchantItemElement(item);
                }
            }
        }

        private void PopulatePlayerInventory()
        {
            if (playerItemsList == null) return;

            // Clear existing items
            playerItemsList.Clear();

            // Add player's items
            if (playerInventory != null)
            {
                var playerItems = playerInventory.GetItems();
                foreach (var item in playerItems)
                {
                    CreatePlayerItemElement(item);
                }
            }
        }

        private void CreateMerchantItemElement(InventoryItem item)
        {
            // Create item container
            var itemContainer = new VisualElement();
            itemContainer.AddToClassList("item-container");

            // Item info container
            var itemInfo = new VisualElement();
            itemInfo.AddToClassList("item-info");

            var nameLabel = new Label(item.item.itemName);
            nameLabel.AddToClassList("item-name");

            var priceLabel = new Label($"{item.item.basePrice}g");
            priceLabel.AddToClassList("item-price");

            var quantityLabel = new Label($"x{item.quantity}");
            quantityLabel.AddToClassList("item-quantity");

            itemInfo.Add(nameLabel);
            itemInfo.Add(priceLabel);
            itemInfo.Add(quantityLabel);

            // Buy button
            var buyButton = new Button(() => BuyItem(item)) { text = "Buy" };
            buyButton.AddToClassList("buy-button");

            itemContainer.Add(itemInfo);
            itemContainer.Add(buyButton);

            merchantItemsList.Add(itemContainer);
        }

        private void CreatePlayerItemElement(InventoryItem item)
        {
            // Create item container
            var itemContainer = new VisualElement();
            itemContainer.AddToClassList("item-container");

            // Item info container
            var itemInfo = new VisualElement();
            itemInfo.AddToClassList("item-info");

            var nameLabel = new Label(item.item.itemName);
            nameLabel.AddToClassList("item-name");

            var quantityLabel = new Label($"x{item.quantity}");
            quantityLabel.AddToClassList("item-quantity");

            itemInfo.Add(nameLabel);
            itemInfo.Add(quantityLabel);

            // Sell button
            var sellButton = new Button(() => SellItem(item)) { text = "Sell" };
            sellButton.AddToClassList("sell-button");

            // Only enable if merchant wants this item
            sellButton.SetEnabled(currentMerchant.CanBuyItem(item.item));

            itemContainer.Add(itemInfo);
            itemContainer.Add(sellButton);

            playerItemsList.Add(itemContainer);
        }

        private void BuyItem(InventoryItem item)
        {
            if (playerInventory == null || currentMerchant == null) return;

            int price = item.item.basePrice;

            // Check if player can afford
            if (playerInventory.CurrentCoins >= price)
            {
                // Try to buy from merchant
                if (currentMerchant.SellItemToPlayer(item.item, 1))
                {
                    // Add to player inventory and deduct coins
                    if (playerInventory.AddItem(item.item, 1))
                    {
                        playerInventory.SpendCoins(price);

                        // Refresh UI
                        PopulateMerchantInventory();
                        PopulatePlayerInventory();

                        // Show success notification
                        if (GameHUDToolkit.Instance != null)
                        {
                            GameHUDToolkit.Instance.ShowTradingFeedback(item.item.itemName, price, true, true);
                        }
                    }
                }
            }
            else
            {
                // Show error notification
                if (GameHUDToolkit.Instance != null)
                {
                    GameHUDToolkit.Instance.ShowTradingFeedback(item.item.itemName, price, true, false);
                }
            }
        }

        private void SellItem(InventoryItem item)
        {
            if (playerInventory == null || currentMerchant == null) return;

            int sellPrice = Mathf.RoundToInt(item.item.basePrice * 0.7f); // Sell for 70% of base price

            // Remove from player inventory
            if (playerInventory.RemoveItem(item.item, 1))
            {
                // Give coins to player
                playerInventory.AddCoins(sellPrice);

                // Merchant buys the item
                currentMerchant.BuyItemFromPlayer(item.item, 1);

                // Refresh UI
                PopulateMerchantInventory();
                PopulatePlayerInventory();

                // Show success notification
                if (GameHUDToolkit.Instance != null)
                {
                    GameHUDToolkit.Instance.ShowTradingFeedback(item.item.itemName, sellPrice, false, true);
                }
            }
        }

        private void Update()
        {
            // Close UI with Escape key using new Input System
            if (tradingPanel != null && tradingPanel.style.display == DisplayStyle.Flex &&
                UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                CloseTradingUI();
            }
        }
    }
}