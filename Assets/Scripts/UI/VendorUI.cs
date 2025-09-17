using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using Portus.Data;
using Portus.Runtime;

namespace Portus.UI
{
    public class VendorUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text vendorNameText;
        [SerializeField] private TMP_Dropdown goodsDropdown;
        [SerializeField] private TMP_InputField quantityInput;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text stockText;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private TMP_Text messageText;

        [Header("Settings")]
        [SerializeField] private float messageDisplayTime = 3f;

        private Vendor currentVendor;
        private List<GoodData> availableGoods = new List<GoodData>();
        private List<GoodData> playerGoods = new List<GoodData>();
        private bool showingVendorGoods = true;

        private void Start()
        {
            SetupUI();
            currentVendor = GetComponentInParent<Vendor>();
            if (currentVendor != null)
            {
                InitializeForVendor();
            }
        }

        private void OnEnable()
        {
            if (TradeController.Instance != null)
            {
                TradeController.Instance.OnTradeMessage += ShowMessage;
                TradeController.Instance.OnTradeCompleted += OnTradeCompleted;
            }

            if (GameState.Instance != null)
            {
                GameState.Instance.OnInventoryChanged += OnInventoryChanged;
            }
        }

        private void OnDisable()
        {
            if (TradeController.Instance != null)
            {
                TradeController.Instance.OnTradeMessage -= ShowMessage;
                TradeController.Instance.OnTradeCompleted -= OnTradeCompleted;
            }

            if (GameState.Instance != null)
            {
                GameState.Instance.OnInventoryChanged -= OnInventoryChanged;
            }
        }

        private void SetupUI()
        {
            if (goodsDropdown != null)
            {
                goodsDropdown.onValueChanged.AddListener(OnGoodSelectionChanged);
            }

            if (quantityInput != null)
            {
                quantityInput.onValueChanged.AddListener(OnQuantityChanged);
                quantityInput.text = "1";
            }

            if (buyButton != null)
            {
                buyButton.onClick.AddListener(OnBuyClicked);
            }

            if (sellButton != null)
            {
                sellButton.onClick.AddListener(OnSellClicked);
            }
        }

        private void InitializeForVendor()
        {
            if (vendorNameText != null)
            {
                vendorNameText.text = currentVendor.VendorName;
            }

            RefreshGoodsDisplay();

            if (currentVendor != null)
            {
                currentVendor.OnStockChanged += RefreshGoodsDisplay;
            }
        }

        private void RefreshGoodsDisplay()
        {
            if (currentVendor == null) return;

            // Show vendor goods by default, switch to player goods when selling
            availableGoods = currentVendor.GetAvailableGoods();
            playerGoods = GetPlayerTradableGoods();

            UpdateDropdown();
            UpdatePriceAndStock();
        }

        private List<GoodData> GetPlayerTradableGoods()
        {
            if (GameState.Instance == null || currentVendor == null) return new List<GoodData>();

            var acceptedGoods = currentVendor.GetAcceptedGoods();
            var playerInventory = GameState.Instance.GetInventory();

            return playerInventory
                .Where(slot => acceptedGoods.Contains(slot.good))
                .Select(slot => slot.good)
                .ToList();
        }

        private void UpdateDropdown()
        {
            if (goodsDropdown == null) return;

            goodsDropdown.ClearOptions();

            var goodsToShow = showingVendorGoods ? availableGoods : playerGoods;
            if (goodsToShow.Count == 0)
            {
                goodsDropdown.AddOptions(new List<string> { "No goods available" });
                goodsDropdown.interactable = false;
                return;
            }

            var options = goodsToShow.Select(good => good.goodName).ToList();
            goodsDropdown.AddOptions(options);
            goodsDropdown.interactable = true;

            // Update button states
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            bool hasVendorGoods = availableGoods.Count > 0;
            bool hasPlayerGoods = playerGoods.Count > 0;

            if (buyButton != null)
            {
                buyButton.interactable = hasVendorGoods;
                buyButton.GetComponentInChildren<TMP_Text>().text =
                    hasVendorGoods ? "Buy" : "Nothing to Buy";
            }

            if (sellButton != null)
            {
                sellButton.interactable = hasPlayerGoods;
                sellButton.GetComponentInChildren<TMP_Text>().text =
                    hasPlayerGoods ? "Sell" : "Nothing to Sell";
            }
        }

        private void OnGoodSelectionChanged(int index)
        {
            UpdatePriceAndStock();
        }

        private void OnQuantityChanged(string value)
        {
            UpdatePriceAndStock();
        }

        private void UpdatePriceAndStock()
        {
            var selectedGood = GetSelectedGood();
            if (selectedGood == null) return;

            int quantity = GetQuantity();
            bool isPlayerSelling = !showingVendorGoods;
            int unitPrice = currentVendor.GetPrice(selectedGood, isPlayerSelling);
            int totalPrice = unitPrice * quantity;

            if (priceText != null)
            {
                string action = isPlayerSelling ? "Sell for" : "Buy for";
                priceText.text = $"{action}: {totalPrice} coins ({unitPrice} each)";
            }

            if (stockText != null)
            {
                if (isPlayerSelling)
                {
                    int playerStock = GameState.Instance?.GetInventoryCount(selectedGood) ?? 0;
                    stockText.text = $"You have: {playerStock}";
                }
                else
                {
                    int vendorStock = currentVendor.GetStock(selectedGood);
                    stockText.text = $"Stock: {vendorStock}";
                }
            }
        }

        private void OnBuyClicked()
        {
            showingVendorGoods = true;
            UpdateDropdown();

            var good = GetSelectedGood();
            int quantity = GetQuantity();

            if (good != null && TradeController.Instance != null)
            {
                TradeController.Instance.BuyFromVendor(currentVendor, good, quantity);
            }
        }

        private void OnSellClicked()
        {
            showingVendorGoods = false;
            UpdateDropdown();

            var good = GetSelectedGood();
            int quantity = GetQuantity();

            if (good != null && TradeController.Instance != null)
            {
                TradeController.Instance.SellToVendor(currentVendor, good, quantity);
            }
        }

        private GoodData GetSelectedGood()
        {
            if (goodsDropdown == null || goodsDropdown.value < 0) return null;

            var goodsList = showingVendorGoods ? availableGoods : playerGoods;
            if (goodsDropdown.value >= goodsList.Count) return null;

            return goodsList[goodsDropdown.value];
        }

        private int GetQuantity()
        {
            if (quantityInput == null) return 1;

            if (int.TryParse(quantityInput.text, out int quantity))
            {
                return Mathf.Max(1, quantity);
            }
            return 1;
        }

        private void OnTradeCompleted(GoodData good, int quantity, bool successful)
        {
            if (successful)
            {
                RefreshGoodsDisplay();
            }
        }

        private void OnInventoryChanged(InventorySlot slot)
        {
            RefreshGoodsDisplay();
        }

        private void ShowMessage(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
                messageText.gameObject.SetActive(true);

                CancelInvoke(nameof(HideMessage));
                Invoke(nameof(HideMessage), messageDisplayTime);
            }
        }

        private void HideMessage()
        {
            if (messageText != null)
            {
                messageText.gameObject.SetActive(false);
            }
        }
    }
}