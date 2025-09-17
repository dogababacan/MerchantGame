using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Portus.Data;

namespace Portus.Runtime
{
    public class GameState : MonoBehaviour
    {
        [Header("Player Resources")]
        [SerializeField] private int startingMoney = 100;
        [SerializeField] private int maxCapacity = 20;

        private int currentMoney;
        private List<InventorySlot> inventory = new List<InventorySlot>();

        public static GameState Instance { get; private set; }

        public int Money => currentMoney;
        public int UsedCapacity => inventory.Sum(slot => slot.quantity * slot.good.weight);
        public int MaxCapacity => maxCapacity;
        public int AvailableCapacity => maxCapacity - UsedCapacity;

        public System.Action<int> OnMoneyChanged;
        public System.Action<int, int> OnCapacityChanged; // used, max
        public System.Action<InventorySlot> OnInventoryChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Initialize();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Initialize()
        {
            currentMoney = startingMoney;
            inventory.Clear();
            NotifyUIChanges();
        }

        public bool CanAfford(int amount)
        {
            return currentMoney >= amount;
        }

        public bool HasCapacity(GoodData good, int quantity)
        {
            int requiredWeight = good.weight * quantity;
            return AvailableCapacity >= requiredWeight;
        }

        public bool SpendMoney(int amount)
        {
            if (!CanAfford(amount)) return false;

            currentMoney -= amount;
            OnMoneyChanged?.Invoke(currentMoney);
            return true;
        }

        public void AddMoney(int amount)
        {
            currentMoney += Mathf.Max(0, amount);
            OnMoneyChanged?.Invoke(currentMoney);
        }

        public bool AddToInventory(GoodData good, int quantity)
        {
            if (good == null || quantity <= 0) return false;
            if (!HasCapacity(good, quantity)) return false;

            var existingSlot = inventory.FirstOrDefault(s => s.good == good);
            if (existingSlot != null)
            {
                existingSlot.quantity += quantity;
            }
            else
            {
                inventory.Add(new InventorySlot(good, quantity));
            }

            OnCapacityChanged?.Invoke(UsedCapacity, MaxCapacity);
            OnInventoryChanged?.Invoke(existingSlot ?? inventory.Last());
            return true;
        }

        public bool RemoveFromInventory(GoodData good, int quantity)
        {
            var slot = inventory.FirstOrDefault(s => s.good == good && s.quantity >= quantity);
            if (slot == null) return false;

            slot.quantity -= quantity;
            if (slot.quantity <= 0)
            {
                inventory.Remove(slot);
            }

            OnCapacityChanged?.Invoke(UsedCapacity, MaxCapacity);
            OnInventoryChanged?.Invoke(slot);
            return true;
        }

        public int GetInventoryCount(GoodData good)
        {
            return inventory.FirstOrDefault(s => s.good == good)?.quantity ?? 0;
        }

        public List<InventorySlot> GetInventory()
        {
            return inventory.Where(s => s.quantity > 0).ToList();
        }

        private void NotifyUIChanges()
        {
            OnMoneyChanged?.Invoke(currentMoney);
            OnCapacityChanged?.Invoke(UsedCapacity, MaxCapacity);
        }

        // TODO: Add reputation system
        // TODO: Add time/day progression for perishables
    }

    [System.Serializable]
    public class InventorySlot
    {
        public GoodData good;
        public int quantity;

        public InventorySlot(GoodData goodData, int qty)
        {
            good = goodData;
            quantity = qty;
        }
    }
}