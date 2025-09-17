# Portus - Medieval Trading Game

A simple 3D trading game built for Unity 6.2, featuring medieval merchants, kiosks, and economic gameplay.

## Core Concept
- **HAL Kiosk**: Wholesaler selling goods at lower prices
- **Market Kiosk**: Retailer buying goods at higher prices
- **Player Goal**: Buy low from HAL, sell high at Market
- **Constraints**: Limited money and cargo capacity

## Architecture

### Data Layer (ScriptableObjects)
- **GoodData**: Item definitions with pricing, weight, perishable flags
- **VendorProfile**: Merchant behavior, pricing multipliers, stock preferences

### Runtime Systems
- **GameState**: Singleton managing player money, inventory, capacity
- **Vendor**: Kiosk behavior with stock management and Billboard auto-facing
- **TradeController**: Handles all buy/sell transactions with validation

### UI Systems
- **VendorUI**: World-space Canvas interface for each kiosk
- **GameHUD**: Screen-space overlay showing money/capacity/inventory

## Quick Start

1. **Open Unity Editor → Portus → Setup Guide** for detailed instructions
2. **Create Data Assets**:
   - Right-click Assets/Data → Portus → Good Data (Wheat, Spices, etc.)
   - Right-click Assets/Data → Portus → Vendor Profile (HAL, Market)
3. **Setup Scene**:
   - Place two kiosk objects
   - Add Vendor components with VendorProfile assets
   - Create world-space Canvas children with VendorUI
4. **Add GameManager** with GameState and TradeController
5. **Create HUD Canvas** with GameHUD component

## World-Space Canvas Setup

```
Kiosk GameObject
├── Vendor Component (VendorProfile assigned)
└── Canvas (Child)
    ├── Canvas Component (World Space, scale 0.01)
    ├── VendorUI Component
    └── UI Elements (TMP_Dropdown, Buttons, etc.)
```

**Important**: Canvas automatically faces camera via Billboard component added by Vendor script.

## Economic Balance

- **HAL (Wholesaler)**: 0.8x price multiplier
- **Market (Retailer)**: 1.2x price multiplier
- **Example**: Wheat base price 10 → HAL sells for 8, Market buys for 12
- **Profit Margin**: 4 coins per unit allows progression

## Extension Points (TODO Comments)

- **Reputation System**: Unlock rare goods, better prices
- **Seasonal Multipliers**: Dynamic pricing based on time
- **Perishable Goods**: Time-decay for food items
- **Inspection Events**: Risk/reward for contraband
- **Bulk Discounts**: Volume-based pricing

## Technical Notes

- **Unity 6.2 Compatible**: No obsolete API calls
- **TextMeshPro Required**: All text uses TMP components
- **Input System**: Modern input handling (if adding player movement)
- **URP Optional**: Works with Built-in or URP rendering

## File Structure

```
Assets/
├── Data/
│   ├── GoodData.cs & .asset files
│   └── VendorProfile.cs & .asset files
├── Scripts/
│   ├── Runtime/
│   │   ├── GameState.cs
│   │   ├── Vendor.cs (includes Billboard)
│   │   └── TradeController.cs
│   ├── UI/
│   │   ├── VendorUI.cs
│   │   └── GameHUD.cs
│   └── Editor/
│       └── PortusSetupGuide.cs
└── Scenes/
    └── Portus.unity
```

## Known Limitations

- No save/load system
- No audio integration
- Basic kiosk visuals (use primitive cubes)
- Single scene support
- No multiplayer considerations

## Future Enhancements

1. **Visual Polish**: 3D kiosk models, particle effects
2. **Audio**: Trading sounds, ambient medieval music
3. **Persistence**: Save player progress between sessions
4. **Content**: More goods, vendor types, special events
5. **Gameplay**: Quests, contracts, transportation challenges