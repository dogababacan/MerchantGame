using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MedievalMerchant.Inventory;

namespace MedievalMerchant.UI
{
    public class TradeItemUI : MonoBehaviour
    {
        [Header("UI Components")]
        [SerializeField] private Image itemIcon;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private TextMeshProUGUI quantityText;
        [SerializeField] private TextMeshProUGUI priceText;
        [SerializeField] private Button tradeButton;

        private InventoryItem item;
        private int price;
        private bool isPlayerSelling;
        private System.Action<InventoryItem, bool> onTradeClicked;

        public void Setup(InventoryItem inventoryItem, int tradePrice, bool playerSelling, System.Action<InventoryItem, bool> callback)
        {
            item = inventoryItem;
            price = tradePrice;
            isPlayerSelling = playerSelling;
            onTradeClicked = callback;

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (item == null || !item.IsValid) return;

            // Set item icon
            if (itemIcon != null && item.item.icon != null)
            {
                itemIcon.sprite = item.item.icon;
            }

            // Set item name
            if (itemNameText != null)
            {
                itemNameText.text = item.item.itemName;
            }

            // Set quantity
            if (quantityText != null)
            {
                quantityText.text = $"x{item.quantity}";
            }

            // Set price
            if (priceText != null)
            {
                string action = isPlayerSelling ? "Sell for" : "Buy for";
                priceText.text = $"{action}: {price} coins";
            }

            // Setup button
            if (tradeButton != null)
            {
                tradeButton.onClick.RemoveAllListeners();
                tradeButton.onClick.AddListener(OnTradeButtonClicked);

                var buttonText = tradeButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = isPlayerSelling ? "Sell" : "Buy";
                }
            }
        }

        private void OnTradeButtonClicked()
        {
            onTradeClicked?.Invoke(item, isPlayerSelling);
        }
    }
}