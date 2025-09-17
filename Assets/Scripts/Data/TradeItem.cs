using UnityEngine;

namespace MedievalMerchant.Data
{
    [CreateAssetMenu(fileName = "New Trade Item", menuName = "Medieval Merchant/Trade Item")]
    public class TradeItem : ScriptableObject
    {
        [Header("Basic Info")]
        public string itemName;
        public string description;
        public Sprite icon;
        public GameObject prefab;

        [Header("Trading")]
        public int basePrice = 10;
        public float priceVariance = 0.2f;
        public int maxStackSize = 10;

        [Header("Properties")]
        public bool isPerishable = false;
        public float spoilageRate = 0.1f;
        public ItemCategory category = ItemCategory.Goods;
        public int weight = 1;

        public int GetRandomPrice()
        {
            float variance = Random.Range(-priceVariance, priceVariance);
            return Mathf.Max(1, Mathf.RoundToInt(basePrice * (1f + variance)));
        }
    }

    public enum ItemCategory
    {
        Food,
        Spices,
        Textiles,
        Tools,
        Pottery,
        Livestock,
        Goods
    }
}