using UnityEngine;
using MedievalMerchant.Data;
using MedievalMerchant.Inventory;

namespace MedievalMerchant.Trading
{
    public class Merchant : MonoBehaviour
    {
        [Header("Merchant Configuration")]
        [SerializeField] private MerchantData merchantData;
        [SerializeField] private Transform interactionPoint;

        private InventoryItem[] merchantInventory;
        private bool isInitialized = false;

        public MerchantData Data => merchantData;
        public bool IsInteractable => merchantData != null && isInitialized;

        private void Start()
        {
            InitializeMerchant();
        }

        private void InitializeMerchant()
        {
            if (merchantData == null) return;

            // Initialize merchant's inventory
            if (merchantData.sellableItems != null && merchantData.sellableItems.Count > 0)
            {
                merchantInventory = new InventoryItem[merchantData.sellableItems.Count];
                for (int i = 0; i < merchantData.sellableItems.Count; i++)
                {
                    var item = merchantData.sellableItems[i];
                    int quantity = Random.Range(1, item.maxStackSize + 1);
                    merchantInventory[i] = new InventoryItem(item, quantity);
                }
            }

            isInitialized = true;
        }

        public InventoryItem[] GetAvailableItems()
        {
            return merchantInventory ?? new InventoryItem[0];
        }

        public bool CanBuyItem(TradeItem item)
        {
            return merchantData != null && merchantData.WantsToBuy(item);
        }

        public bool HasItemForSale(TradeItem item)
        {
            if (merchantInventory == null) return false;

            foreach (var inventoryItem in merchantInventory)
            {
                if (inventoryItem.item == item && inventoryItem.quantity > 0)
                    return true;
            }
            return false;
        }

        public bool SellItemToPlayer(TradeItem item, int quantity)
        {
            if (merchantInventory == null) return false;

            foreach (var inventoryItem in merchantInventory)
            {
                if (inventoryItem.item == item && inventoryItem.quantity >= quantity)
                {
                    inventoryItem.quantity -= quantity;
                    return true;
                }
            }
            return false;
        }

        public void BuyItemFromPlayer(TradeItem item, int quantity)
        {
            // Merchant receives item (could expand inventory or just accept for coins)
            Debug.Log($"{merchantData.merchantName} bought {quantity} {item.itemName}");
        }

        private void OnDrawGizmosSelected()
        {
            if (interactionPoint != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(interactionPoint.position, 0.5f);
            }
        }
    }
}