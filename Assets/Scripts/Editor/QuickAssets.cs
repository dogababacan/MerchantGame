using UnityEngine;
using UnityEditor;
using MedievalMerchant.Data;

public class QuickAssets
{
    [MenuItem("Assets/Create/Quick Blacksmith Setup")]
    public static void CreateBlacksmithAssets()
    {
        // Create a simple trade item
        var sword = ScriptableObject.CreateInstance<TradeItem>();
        sword.itemName = "Iron Sword";
        sword.description = "A basic iron sword";
        sword.basePrice = 50;
        sword.category = ItemCategory.Tools;
        sword.weight = 3;

        AssetDatabase.CreateAsset(sword, "Assets/IronSword.asset");

        // Create blacksmith data
        var blacksmith = ScriptableObject.CreateInstance<MerchantData>();
        blacksmith.merchantName = "Village Blacksmith";
        blacksmith.profession = "Blacksmith";

        AssetDatabase.CreateAsset(blacksmith, "Assets/Blacksmith.asset");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Blacksmith assets created! Check Assets folder.");
    }
}