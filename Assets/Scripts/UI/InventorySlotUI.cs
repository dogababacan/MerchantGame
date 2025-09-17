using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MedievalMerchant.Inventory;

namespace MedievalMerchant.UI
{
    public class InventorySlotUI : MonoBehaviour
    {
        [Header("UI Components")]
        [SerializeField] private Image itemIcon;
        [SerializeField] private TextMeshProUGUI quantityText;
        [SerializeField] private Image conditionBar;
        [SerializeField] private GameObject emptySlotIndicator;

        private InventoryItem currentItem;

        public void SetItem(InventoryItem item)
        {
            currentItem = item;

            if (item == null || !item.IsValid)
            {
                ClearSlot();
                return;
            }

            // Set item icon
            if (itemIcon != null && item.item.icon != null)
            {
                itemIcon.sprite = item.item.icon;
                itemIcon.color = Color.white;
            }

            // Set quantity text
            if (quantityText != null)
            {
                quantityText.text = item.quantity > 1 ? item.quantity.ToString() : "";
            }

            // Set condition bar
            if (conditionBar != null)
            {
                conditionBar.fillAmount = item.condition;
                conditionBar.color = GetConditionColor(item.condition);
                conditionBar.gameObject.SetActive(item.item.isPerishable);
            }

            // Hide empty slot indicator
            if (emptySlotIndicator != null)
            {
                emptySlotIndicator.SetActive(false);
            }
        }

        public void ClearSlot()
        {
            currentItem = null;

            if (itemIcon != null)
            {
                itemIcon.sprite = null;
                itemIcon.color = Color.clear;
            }

            if (quantityText != null)
            {
                quantityText.text = "";
            }

            if (conditionBar != null)
            {
                conditionBar.gameObject.SetActive(false);
            }

            if (emptySlotIndicator != null)
            {
                emptySlotIndicator.SetActive(true);
            }
        }

        private Color GetConditionColor(float condition)
        {
            if (condition > 0.7f) return Color.green;
            if (condition > 0.4f) return Color.yellow;
            return Color.red;
        }

        public void OnSlotClicked()
        {
            if (currentItem != null && currentItem.IsValid)
            {
                Debug.Log($"Clicked on {currentItem.item.itemName} x{currentItem.quantity}");
                // Add item interaction logic here
            }
        }
    }
}