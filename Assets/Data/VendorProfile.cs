using UnityEngine;
using System.Collections.Generic;

namespace Portus.Data
{
    [CreateAssetMenu(fileName = "New Vendor", menuName = "Portus/Vendor Profile")]
    public class VendorProfile : ScriptableObject
    {
        [Header("Vendor Info")]
        public string vendorName;
        public string businessType;
        [TextArea(2, 3)]
        public string description;

        [Header("Trading Behavior")]
        public VendorType type = VendorType.Retailer;
        [Range(0.5f, 2f)]
        public float priceMultiplier = 1f;
        public List<GoodData> availableGoods = new List<GoodData>();
        public List<GoodData> acceptedGoods = new List<GoodData>();

        [Header("Constraints")]
        public int maxStock = 50;
        public int restockRate = 5; // goods per day

        // TODO: Add reputation requirements
        // TODO: Add seasonal availability
        // TODO: Add inspection probability for contraband

        public bool CanSell(GoodData good)
        {
            return availableGoods?.Contains(good) ?? false;
        }

        public bool WillBuy(GoodData good)
        {
            return acceptedGoods?.Contains(good) ?? false;
        }

        public int GetPrice(GoodData good, bool isSelling)
        {
            if (good == null) return 0;

            int basePrice = good.GetRandomPrice();
            float multiplier = priceMultiplier;

            if (type == VendorType.Wholesaler)
            {
                // Wholesaler: sells cheaper, buys cheaper
                multiplier *= isSelling ? 0.8f : 0.6f;
            }
            else
            {
                // Retailer: sells higher, buys lower
                multiplier *= isSelling ? 1.2f : 0.7f;
            }

            return Mathf.RoundToInt(basePrice * multiplier);
        }
    }

    public enum VendorType
    {
        Wholesaler,
        Retailer,
        Specialist
    }
}