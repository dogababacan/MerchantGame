using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Portus.Data;

namespace Portus.Runtime
{
    public class Vendor : MonoBehaviour
    {
        [Header("Vendor Setup")]
        [SerializeField] private VendorProfile profile;
        [SerializeField] private Canvas worldCanvas;

        private Dictionary<GoodData, int> currentStock = new Dictionary<GoodData, int>();

        public VendorProfile Profile => profile;
        public string VendorName => profile?.vendorName ?? "Unknown Vendor";

        public System.Action OnStockChanged;

        private void Start()
        {
            InitializeStock();
            SetupWorldCanvas();
        }

        private void InitializeStock()
        {
            if (profile?.availableGoods == null) return;

            currentStock.Clear();
            foreach (var good in profile.availableGoods)
            {
                int stock = Random.Range(5, profile.maxStock / profile.availableGoods.Count + 1);
                currentStock[good] = stock;
            }

            OnStockChanged?.Invoke();
        }

        private void SetupWorldCanvas()
        {
            if (worldCanvas == null) return;

            // Make canvas face camera
            worldCanvas.renderMode = RenderMode.WorldSpace;
            worldCanvas.worldCamera = Camera.main;

            // Add billboard behavior
            var billboard = worldCanvas.GetComponent<Billboard>();
            if (billboard == null)
            {
                billboard = worldCanvas.gameObject.AddComponent<Billboard>();
            }
        }

        public List<GoodData> GetAvailableGoods()
        {
            if (profile?.availableGoods == null) return new List<GoodData>();

            return profile.availableGoods.Where(good => GetStock(good) > 0).ToList();
        }

        public List<GoodData> GetAcceptedGoods()
        {
            return profile?.acceptedGoods ?? new List<GoodData>();
        }

        public int GetStock(GoodData good)
        {
            return currentStock.GetValueOrDefault(good, 0);
        }

        public int GetPrice(GoodData good, bool isPlayerSelling)
        {
            if (profile == null) return 0;
            return profile.GetPrice(good, !isPlayerSelling); // Vendor's perspective is opposite
        }

        public bool CanSell(GoodData good, int quantity = 1)
        {
            return profile != null &&
                   profile.CanSell(good) &&
                   GetStock(good) >= quantity;
        }

        public bool WillBuy(GoodData good)
        {
            return profile != null && profile.WillBuy(good);
        }

        public bool SellToPlayer(GoodData good, int quantity)
        {
            if (!CanSell(good, quantity)) return false;

            currentStock[good] -= quantity;
            OnStockChanged?.Invoke();
            return true;
        }

        public void BuyFromPlayer(GoodData good, int quantity)
        {
            // Vendor receives goods (could add to stock or just dispose)
            if (currentStock.ContainsKey(good))
            {
                currentStock[good] += quantity;
            }
            else
            {
                currentStock[good] = quantity;
            }

            OnStockChanged?.Invoke();
        }

        // TODO: Add reputation checks before trading
        // TODO: Add random inspection events
        // TODO: Add restocking over time

        private void OnValidate()
        {
            if (worldCanvas == null)
            {
                worldCanvas = GetComponentInChildren<Canvas>();
            }
        }
    }

    // Simple billboard component for world-space canvas
    public class Billboard : MonoBehaviour
    {
        private Camera targetCamera;

        private void Start()
        {
            targetCamera = Camera.main;
        }

        private void LateUpdate()
        {
            if (targetCamera != null)
            {
                transform.LookAt(targetCamera.transform.position, Vector3.up);
                transform.Rotate(0, 180, 0); // Face camera properly
            }
        }
    }
}