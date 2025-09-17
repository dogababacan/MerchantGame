using UnityEngine;

namespace Portus.Data
{
    [CreateAssetMenu(fileName = "New Good", menuName = "Portus/Good Data")]
    public class GoodData : ScriptableObject
    {
        [Header("Basic Info")]
        public string goodName;
        [TextArea(2, 4)]
        public string description;
        public Sprite icon;

        [Header("Economics")]
        public int basePrice = 10;
        [Range(0f, 1f)]
        public float priceVariance = 0.1f;
        public int weight = 1;

        [Header("Properties")]
        public bool isPerishable = false;
        [Tooltip("Days until spoilage (if perishable)")]
        public int shelfLife = 7;
        public GoodCategory category = GoodCategory.General;

        // TODO: Add seasonal demand multipliers
        // TODO: Add reputation requirements for rare goods

        public int GetRandomPrice()
        {
            float variance = Random.Range(-priceVariance, priceVariance);
            return Mathf.Max(1, Mathf.RoundToInt(basePrice * (1f + variance)));
        }

        public override string ToString()
        {
            return goodName;
        }
    }

    public enum GoodCategory
    {
        Food,
        Spices,
        Textiles,
        Tools,
        Pottery,
        General
    }
}