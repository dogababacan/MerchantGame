using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using MedievalMerchant.Data;

namespace MedievalMerchant.Inventory
{
    public class PlayerInventory : MonoBehaviour
    {
        [Header("Inventory Settings")]
        [SerializeField] private int maxSlots = 20;
        [SerializeField] private int maxWeight = 100;

        private List<InventoryItem> items = new List<InventoryItem>();
        private int currentCoins = 100;

        public System.Action<InventoryItem> OnItemAdded;
        public System.Action<InventoryItem> OnItemRemoved;
        public System.Action<int> OnCoinsChanged;

        public int CurrentCoins => currentCoins;
        public int UsedSlots => items.Count(i => i.IsValid);
        public int CurrentWeight => items.Where(i => i.IsValid).Sum(i => i.item.weight * i.quantity);
        public bool IsFull => UsedSlots >= maxSlots || CurrentWeight >= maxWeight;

        private void Update()
        {
            UpdatePerishableItems();
        }

        public bool AddItem(TradeItem item, int quantity = 1)
        {
            if (item == null || quantity <= 0) return false;

            // Try to stack with existing items
            var existing = items.FirstOrDefault(i => i.CanStackWith(item));
            if (existing != null)
            {
                int overflow = existing.AddQuantity(quantity);
                OnItemAdded?.Invoke(existing);
                return overflow == 0;
            }

            // Create new stack if we have space
            if (!IsFull)
            {
                var newItem = new InventoryItem(item, quantity);
                items.Add(newItem);
                OnItemAdded?.Invoke(newItem);
                return true;
            }

            return false;
        }

        public bool RemoveItem(TradeItem item, int quantity = 1)
        {
            var inventoryItem = items.FirstOrDefault(i => i.item == item && i.quantity >= quantity);
            if (inventoryItem == null) return false;

            inventoryItem.quantity -= quantity;
            if (inventoryItem.quantity <= 0)
            {
                items.Remove(inventoryItem);
            }

            OnItemRemoved?.Invoke(inventoryItem);
            return true;
        }

        public void AddCoins(int amount)
        {
            currentCoins = Mathf.Max(0, currentCoins + amount);
            OnCoinsChanged?.Invoke(currentCoins);
        }

        public bool SpendCoins(int amount)
        {
            if (currentCoins < amount) return false;
            currentCoins -= amount;
            OnCoinsChanged?.Invoke(currentCoins);
            return true;
        }

        public List<InventoryItem> GetItems() => items.Where(i => i.IsValid).ToList();

        private void UpdatePerishableItems()
        {
            foreach (var item in items.ToList())
            {
                item.UpdateCondition(Time.deltaTime);
                if (!item.IsValid)
                {
                    items.Remove(item);
                    OnItemRemoved?.Invoke(item);
                }
            }
        }
    }
}