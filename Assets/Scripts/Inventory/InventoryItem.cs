using UnityEngine;
using MedievalMerchant.Data;

namespace MedievalMerchant.Inventory
{
    [System.Serializable]
    public class InventoryItem
    {
        public TradeItem item;
        public int quantity;
        public float condition = 1f; // 1f = perfect, 0f = spoiled

        public InventoryItem(TradeItem tradeItem, int qty = 1)
        {
            item = tradeItem;
            quantity = Mathf.Max(1, qty);
            condition = 1f;
        }

        public bool IsValid => item != null && quantity > 0 && condition > 0f;

        public int GetCurrentValue()
        {
            if (!IsValid) return 0;
            return Mathf.RoundToInt(item.basePrice * condition * quantity);
        }

        public void UpdateCondition(float deltaTime)
        {
            if (item == null || !item.isPerishable) return;

            condition -= item.spoilageRate * deltaTime;
            condition = Mathf.Max(0f, condition);

            if (condition <= 0f)
            {
                quantity = 0;
            }
        }

        public bool CanStackWith(TradeItem otherItem)
        {
            return item == otherItem && quantity < item.maxStackSize;
        }

        public int AddQuantity(int amount)
        {
            int canAdd = Mathf.Min(amount, item.maxStackSize - quantity);
            quantity += canAdd;
            return amount - canAdd; // Return overflow
        }
    }
}