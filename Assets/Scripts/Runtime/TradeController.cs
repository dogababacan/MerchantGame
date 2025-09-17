using UnityEngine;
using Portus.Data;

namespace Portus.Runtime
{
    public class TradeController : MonoBehaviour
    {
        [Header("Debug")]
        [SerializeField] private bool enableLogging = true;

        public static TradeController Instance { get; private set; }

        public System.Action<string> OnTradeMessage;
        public System.Action<GoodData, int, bool> OnTradeCompleted; // good, quantity, wasSuccessful

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public bool BuyFromVendor(Vendor vendor, GoodData good, int quantity)
        {
            if (!ValidateTradeInputs(vendor, good, quantity)) return false;

            // Check vendor can sell
            if (!vendor.CanSell(good, quantity))
            {
                ShowMessage($"{vendor.VendorName} doesn't have enough {good.goodName}");
                OnTradeCompleted?.Invoke(good, quantity, false);
                return false;
            }

            // Calculate cost
            int unitPrice = vendor.GetPrice(good, false);
            int totalCost = unitPrice * quantity;

            // Check player can afford
            if (!GameState.Instance.CanAfford(totalCost))
            {
                ShowMessage($"Not enough money! Need {totalCost} coins");
                OnTradeCompleted?.Invoke(good, quantity, false);
                return false;
            }

            // Check player has capacity
            if (!GameState.Instance.HasCapacity(good, quantity))
            {
                ShowMessage($"Not enough capacity for {quantity} {good.goodName}");
                OnTradeCompleted?.Invoke(good, quantity, false);
                return false;
            }

            // Execute trade
            if (GameState.Instance.SpendMoney(totalCost) &&
                GameState.Instance.AddToInventory(good, quantity) &&
                vendor.SellToPlayer(good, quantity))
            {
                ShowMessage($"Bought {quantity} {good.goodName} for {totalCost} coins");
                OnTradeCompleted?.Invoke(good, quantity, true);
                return true;
            }

            ShowMessage("Trade failed - please try again");
            OnTradeCompleted?.Invoke(good, quantity, false);
            return false;
        }

        public bool SellToVendor(Vendor vendor, GoodData good, int quantity)
        {
            if (!ValidateTradeInputs(vendor, good, quantity)) return false;

            // Check vendor will buy
            if (!vendor.WillBuy(good))
            {
                ShowMessage($"{vendor.VendorName} doesn't want {good.goodName}");
                OnTradeCompleted?.Invoke(good, quantity, false);
                return false;
            }

            // Check player has goods
            if (GameState.Instance.GetInventoryCount(good) < quantity)
            {
                ShowMessage($"You don't have enough {good.goodName}");
                OnTradeCompleted?.Invoke(good, quantity, false);
                return false;
            }

            // Calculate earnings
            int unitPrice = vendor.GetPrice(good, true);
            int totalEarnings = unitPrice * quantity;

            // Execute trade
            if (GameState.Instance.RemoveFromInventory(good, quantity))
            {
                GameState.Instance.AddMoney(totalEarnings);
                vendor.BuyFromPlayer(good, quantity);

                ShowMessage($"Sold {quantity} {good.goodName} for {totalEarnings} coins");
                OnTradeCompleted?.Invoke(good, quantity, true);
                return true;
            }

            ShowMessage("Sale failed - please try again");
            OnTradeCompleted?.Invoke(good, quantity, false);
            return false;
        }

        private bool ValidateTradeInputs(Vendor vendor, GoodData good, int quantity)
        {
            if (vendor == null)
            {
                ShowMessage("No vendor selected");
                return false;
            }

            if (good == null)
            {
                ShowMessage("No good selected");
                return false;
            }

            if (quantity <= 0)
            {
                ShowMessage("Invalid quantity");
                return false;
            }

            if (GameState.Instance == null)
            {
                ShowMessage("Game state not initialized");
                return false;
            }

            return true;
        }

        private void ShowMessage(string message)
        {
            if (enableLogging)
            {
                Debug.Log($"[Trade] {message}");
            }
            OnTradeMessage?.Invoke(message);
        }

        // TODO: Add reputation modifiers to pricing
        // TODO: Add bulk discount calculations
        // TODO: Add contraband detection system
    }
}