using UnityEngine;
using UnityEditor;

namespace Portus.Editor
{
    public class PortusSetupGuide : EditorWindow
    {
        private Vector2 scrollPosition;

        [MenuItem("Portus/Setup Guide")]
        public static void ShowWindow()
        {
            GetWindow<PortusSetupGuide>("Portus Setup Guide");
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            GUILayout.Label("Portus Medieval Trading Game - Setup Guide", EditorStyles.largeLabel);
            EditorGUILayout.Space(10);

            DrawSection("1. Scene Setup", @"
• Create scene: Scenes/Portus.unity
• Add Directional Light and Camera
• Create terrain or ground plane
• Place two kiosk objects (cubes work for testing)
• Position kiosks ~10 units apart");

            DrawSection("2. GameState Setup", @"
• Create empty GameObject: 'GameManager'
• Add GameState component
• Set starting money (default: 100)
• Set max capacity (default: 20)");

            DrawSection("3. TradeController Setup", @"
• Add TradeController to GameManager
• Enable logging for debugging
• This manages all buy/sell transactions");

            DrawSection("4. Creating Vendor Data", @"
• Right-click in Assets/Data folder
• Create -> Portus -> Vendor Profile
• HAL (Wholesaler): Set type to Wholesaler, price multiplier 0.8
• Market (Retailer): Set type to Retailer, price multiplier 1.2
• Configure available goods and accepted goods lists");

            DrawSection("5. Creating Good Data", @"
• Right-click in Assets/Data folder
• Create -> Portus -> Good Data
• Create items like: Wheat, Spices, Cloth, Tools
• Set base price, weight, and category
• Enable 'isPerishable' for food items");

            DrawSection("6. Kiosk Setup (HAL Wholesaler)", @"
• Add Vendor component to HAL kiosk
• Assign HAL VendorProfile
• Create child GameObject for Canvas
• Add Canvas component (World Space)
• Add VendorUI component to Canvas
• Wire up UI references (see UI Setup below)");

            DrawSection("7. Kiosk Setup (Market Retailer)", @"
• Add Vendor component to Market kiosk
• Assign Market VendorProfile
• Create child GameObject for Canvas
• Add Canvas component (World Space)
• Add VendorUI component to Canvas
• Wire up UI references (see UI Setup below)");

            DrawSection("8. World-Space Canvas Setup", @"
• Canvas Render Mode: World Space
• Canvas Scaler: Constant Pixel Size
• Graphic Raycaster: Enable
• Scale: 0.01, 0.01, 0.01 (adjust as needed)
• Position canvas in front of kiosk
• Billboard component auto-added by Vendor script");

            DrawSection("9. VendorUI Wiring", @"
Required UI elements on world canvas:
• TMP_Text: vendorNameText
• TMP_Dropdown: goodsDropdown
• TMP_InputField: quantityInput
• TMP_Text: priceText, stockText, messageText
• Button: buyButton, sellButton

Layout suggestion:
[Vendor Name]
[Goods Dropdown] [Quantity Input]
[Price: X coins] [Stock: Y]
[Buy Button] [Sell Button]
[Message Text]");

            DrawSection("10. Screen HUD Setup", @"
• Create UI Canvas (Screen Space - Overlay)
• Add GameHUD component
• Create UI elements:
  - TMP_Text for money display
  - TMP_Text for capacity display
  - Slider for capacity bar
  - TMP_Text for inventory count
• Wire references in GameHUD component");

            DrawSection("11. Player Setup (Optional)", @"
• Add player controller for movement
• Use CharacterController + Input System
• Position player between kiosks
• Add interaction range detection");

            DrawSection("12. Testing the Economy", @"
• HAL should sell cheaper than Market buys
• Buy wheat from HAL for ~8 coins
• Sell wheat to Market for ~12 coins
• Profit margin allows gameplay progression
• Check capacity limits and money constraints");

            EditorGUILayout.Space(10);

            if (GUILayout.Button("Create Sample Data Assets"))
            {
                CreateSampleAssets();
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawSection(string title, string content)
        {
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            EditorGUILayout.TextArea(content.Trim(), EditorStyles.wordWrappedLabel);
            EditorGUILayout.Space(10);
        }

        private void CreateSampleAssets()
        {
            // This would create sample VendorProfile and GoodData assets
            Debug.Log("Sample asset creation not implemented - create manually using right-click menu");
            EditorUtility.DisplayDialog("Info",
                "Use the right-click context menu in Assets/Data to create:\n" +
                "• Portus -> Good Data\n" +
                "• Portus -> Vendor Profile", "OK");
        }
    }
}