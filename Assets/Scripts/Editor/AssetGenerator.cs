using UnityEngine;
using UnityEditor;
using MedievalMerchant.Data;
using System.Collections.Generic;

namespace MedievalMerchant.Editor
{
    public class AssetGenerator : EditorWindow
    {
        [MenuItem("Medieval Merchant/Generate Sample Assets")]
        public static void GenerateAssets()
        {
            CreateTradeItems();
            CreateMerchantData();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Sample assets created successfully!");
        }

        private static void CreateTradeItems()
        {
            // Create Data folder if it doesn't exist
            if (!AssetDatabase.IsValidFolder("Assets/Data"))
                AssetDatabase.CreateFolder("Assets", "Data");
            if (!AssetDatabase.IsValidFolder("Assets/Data/TradeItems"))
                AssetDatabase.CreateFolder("Assets/Data", "TradeItems");

            // Sample trade items data
            var itemsData = new[]
            {
                new { name = "Iron Sword", desc = "A sturdy iron blade", price = 50, category = ItemCategory.Tools, weight = 3, perishable = false },
                new { name = "Steel Armor", desc = "Protective steel plate armor", price = 120, category = ItemCategory.Tools, weight = 8, perishable = false },
                new { name = "Wheat Bread", desc = "Fresh baked bread", price = 3, category = ItemCategory.Food, weight = 1, perishable = true },
                new { name = "Red Wine", desc = "Fine aged wine", price = 25, category = ItemCategory.Food, weight = 2, perishable = false },
                new { name = "Iron Ore", desc = "Raw iron for smithing", price = 8, category = ItemCategory.Goods, weight = 2, perishable = false },
                new { name = "Silk Cloth", desc = "Luxurious silk fabric", price = 40, category = ItemCategory.Textiles, weight = 1, perishable = false },
                new { name = "Clay Pot", desc = "Handcrafted clay pottery", price = 15, category = ItemCategory.Pottery, weight = 3, perishable = false },
                new { name = "Black Pepper", desc = "Exotic spice from distant lands", price = 60, category = ItemCategory.Spices, weight = 1, perishable = false }
            };

            foreach (var item in itemsData)
            {
                var tradeItem = ScriptableObject.CreateInstance<TradeItem>();
                tradeItem.itemName = item.name;
                tradeItem.description = item.desc;
                tradeItem.basePrice = item.price;
                tradeItem.category = item.category;
                tradeItem.weight = item.weight;
                tradeItem.isPerishable = item.perishable;
                tradeItem.maxStackSize = item.perishable ? 5 : 10;

                string path = $"Assets/Data/TradeItems/{item.name.Replace(" ", "")}.asset";
                AssetDatabase.CreateAsset(tradeItem, path);
            }
        }

        private static void CreateMerchantData()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Data/Merchants"))
                AssetDatabase.CreateFolder("Assets/Data", "Merchants");

            // Load created trade items
            var ironSword = AssetDatabase.LoadAssetAtPath<TradeItem>("Assets/Data/TradeItems/IronSword.asset");
            var steelArmor = AssetDatabase.LoadAssetAtPath<TradeItem>("Assets/Data/TradeItems/SteelArmor.asset");
            var ironOre = AssetDatabase.LoadAssetAtPath<TradeItem>("Assets/Data/TradeItems/IronOre.asset");
            var bread = AssetDatabase.LoadAssetAtPath<TradeItem>("Assets/Data/TradeItems/WheatBread.asset");
            var wine = AssetDatabase.LoadAssetAtPath<TradeItem>("Assets/Data/TradeItems/RedWine.asset");
            var silk = AssetDatabase.LoadAssetAtPath<TradeItem>("Assets/Data/TradeItems/SilkCloth.asset");
            var pot = AssetDatabase.LoadAssetAtPath<TradeItem>("Assets/Data/TradeItems/ClayPot.asset");
            var pepper = AssetDatabase.LoadAssetAtPath<TradeItem>("Assets/Data/TradeItems/BlackPepper.asset");

            // Create Blacksmith
            var blacksmith = ScriptableObject.CreateInstance<MerchantData>();
            blacksmith.merchantName = "Gareth the Blacksmith";
            blacksmith.profession = "Blacksmith";
            blacksmith.sellableItems = new List<TradeItem> { ironSword, steelArmor };
            blacksmith.preferredItems = new List<TradeItem> { ironOre };
            blacksmith.trustLevel = 0.8f;
            blacksmith.negotiationSkill = 0.6f;
            AssetDatabase.CreateAsset(blacksmith, "Assets/Data/Merchants/Blacksmith.asset");

            // Create Innkeeper
            var innkeeper = ScriptableObject.CreateInstance<MerchantData>();
            innkeeper.merchantName = "Martha the Innkeeper";
            innkeeper.profession = "Innkeeper";
            innkeeper.sellableItems = new List<TradeItem> { bread, wine };
            innkeeper.preferredItems = new List<TradeItem> { pepper, silk };
            innkeeper.trustLevel = 0.9f;
            innkeeper.negotiationSkill = 0.4f;
            AssetDatabase.CreateAsset(innkeeper, "Assets/Data/Merchants/Innkeeper.asset");

            // Create General Merchant
            var generalMerchant = ScriptableObject.CreateInstance<MerchantData>();
            generalMerchant.merchantName = "Roderick the Trader";
            generalMerchant.profession = "General Merchant";
            generalMerchant.sellableItems = new List<TradeItem> { silk, pot, pepper };
            generalMerchant.preferredItems = new List<TradeItem> { bread, wine, ironOre };
            generalMerchant.trustLevel = 0.6f;
            generalMerchant.negotiationSkill = 0.8f;
            generalMerchant.isWanderingMerchant = true;
            AssetDatabase.CreateAsset(generalMerchant, "Assets/Data/Merchants/GeneralMerchant.asset");
        }
    }
}