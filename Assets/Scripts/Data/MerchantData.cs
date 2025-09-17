using UnityEngine;
using System.Collections.Generic;

namespace MedievalMerchant.Data
{
    [CreateAssetMenu(fileName = "New Merchant", menuName = "Medieval Merchant/Merchant Data")]
    public class MerchantData : ScriptableObject
    {
        [Header("Merchant Info")]
        public string merchantName;
        public string profession;
        public Sprite portrait;

        [Header("Trading Preferences")]
        public List<TradeItem> preferredItems;
        public List<TradeItem> sellableItems;
        public float negotiationSkill = 0.5f;
        public int maxInventorySize = 20;

        [Header("Behavior")]
        public float trustLevel = 0.5f;
        public bool isWanderingMerchant = false;
        public Vector2 priceModifierRange = new Vector2(0.8f, 1.2f);

        public float GetPriceModifier()
        {
            return Random.Range(priceModifierRange.x, priceModifierRange.y);
        }

        public bool WantsToBuy(TradeItem item)
        {
            return preferredItems?.Contains(item) ?? false;
        }

        public bool CanSell(TradeItem item)
        {
            return sellableItems?.Contains(item) ?? false;
        }
    }
}