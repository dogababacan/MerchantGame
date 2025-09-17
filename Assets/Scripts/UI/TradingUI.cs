using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MedievalMerchant.Trading;
using MedievalMerchant.Inventory;
using System.Collections.Generic;

namespace MedievalMerchant.UI
{
    public class TradingUI : MonoBehaviour
    {
        [Header("Trading Panel")]
        [SerializeField] private GameObject tradingPanel;
        [SerializeField] private TextMeshProUGUI merchantNameText;
        [SerializeField] private TextMeshProUGUI playerCoinsText;

        [Header("Merchant Inventory")]
        [SerializeField] private Transform merchantItemsParent;
        [SerializeField] private GameObject merchantItemPrefab;

        [Header("Player Inventory")]
        [SerializeField] private Transform playerItemsParent;
        [SerializeField] private GameObject playerItemPrefab;

        private Merchant currentMerchant;
        private PlayerInventory playerInventory;

        public static TradingUI Instance { get; private set; }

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

            // Start with UI closed
            if (tradingPanel != null)
                tradingPanel.SetActive(false);
        }

        private void Start()
        {
            // Find player inventory
            playerInventory = FindObjectOfType<PlayerInventory>();
            if (playerInventory != null)
            {
                playerInventory.OnCoinsChanged += UpdateCoinsDisplay;
            }
        }

        public void OpenTradingUI(Merchant merchant)
        {
            if (merchant == null || !merchant.IsInteractable) return;

            currentMerchant = merchant;

            // Show UI
            tradingPanel.SetActive(true);

            // Update merchant info
            if (merchantNameText != null)
                merchantNameText.text = merchant.Data.merchantName;

            // Update coin display
            UpdateCoinsDisplay(playerInventory?.CurrentCoins ?? 0);

            // Populate inventories
            PopulateMerchantInventory();
            PopulatePlayerInventory();

            // Lock cursor for UI interaction
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void CloseTradingUI()
        {
            if (tradingPanel != null)
                tradingPanel.SetActive(false);

            currentMerchant = null;

            // Unlock cursor for gameplay
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void UpdateCoinsDisplay(int coins)
        {
            if (playerCoinsText != null)
                playerCoinsText.text = $"Coins: {coins}";
        }

        private void PopulateMerchantInventory()
        {
            // Clear existing items
            foreach (Transform child in merchantItemsParent)
            {
                Destroy(child.gameObject);
            }

            // Add merchant's items
            var merchantItems = currentMerchant.GetAvailableItems();
            foreach (var item in merchantItems)
            {
                if (item.quantity > 0)
                {
                    CreateMerchantItemUI(item);
                }
            }
        }

        private void PopulatePlayerInventory()
        {
            // Clear existing items
            foreach (Transform child in playerItemsParent)
            {
                Destroy(child.gameObject);
            }

            // Add player's items
            if (playerInventory != null)
            {
                var playerItems = playerInventory.GetItems();
                foreach (var item in playerItems)
                {
                    CreatePlayerItemUI(item);
                }
            }
        }

        private void CreateMerchantItemUI(InventoryItem item)
        {
            GameObject itemUI = Instantiate(merchantItemPrefab, merchantItemsParent);

            // Setup item display
            var nameText = itemUI.transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
            var priceText = itemUI.transform.Find("Price")?.GetComponent<TextMeshProUGUI>();
            var quantityText = itemUI.transform.Find("Quantity")?.GetComponent<TextMeshProUGUI>();
            var buyButton = itemUI.transform.Find("BuyButton")?.GetComponent<Button>();

            if (nameText) nameText.text = item.item.itemName;
            if (priceText) priceText.text = $"{item.item.basePrice}g";
            if (quantityText) quantityText.text = $"x{item.quantity}";

            if (buyButton)
            {
                buyButton.onClick.AddListener(() => BuyItem(item));
            }
        }

        private void CreatePlayerItemUI(InventoryItem item)
        {
            GameObject itemUI = Instantiate(playerItemPrefab, playerItemsParent);

            var nameText = itemUI.transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
            var quantityText = itemUI.transform.Find("Quantity")?.GetComponent<TextMeshProUGUI>();
            var sellButton = itemUI.transform.Find("SellButton")?.GetComponent<Button>();

            if (nameText) nameText.text = item.item.itemName;
            if (quantityText) quantityText.text = $"x{item.quantity}";

            if (sellButton)
            {
                sellButton.onClick.AddListener(() => SellItem(item));
                // Only enable if merchant wants this item
                sellButton.interactable = currentMerchant.CanBuyItem(item.item);
            }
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

                        Debug.Log($"Bought {item.item.itemName} for {price} coins");
                    }
                }
            }
            else
            {
                Debug.Log("Not enough coins!");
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

                Debug.Log($"Sold {item.item.itemName} for {sellPrice} coins");
            }
        }

        private void Update()
        {
            // Close UI with Escape key
            if (tradingPanel.activeInHierarchy && Input.GetKeyDown(KeyCode.Escape))
            {
                CloseTradingUI();
            }
        }
    }
}