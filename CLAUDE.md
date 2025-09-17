# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**Portus** is a medieval trading game built in Unity 6.2. Players buy goods from wholesaler HAL at low prices and sell them to the Market at higher prices, managing limited money and cargo capacity.
 What We Want to Achieve

Core Goal: Create a fun, engaging merchant simulator set around AD 1200, where players rise from small-time traders to powerful merchant lords.

Player Experience: The player should feel the tension of risk vs reward, the satisfaction of striking deals, and the thrill of expanding their influence.

Progression Loop: Start with basic trading → build networks → manipulate markets → establish production → dominate trade routes.

Replayability: Different strategies (honest merchant vs cheater/manipulator, niche trader vs diversified empire, etc.) should feel distinct and viable.

🏛️ The Concept

Timeframe & Setting: Inspired by the High Middle Ages (~AD 1200). Europe, the Mediterranean, and Near East form the “core map,” with routes extending to Asia and Africa.

Core Gameplay:

Trading – Buy low, sell high, manage risks (spoilage, robbery, politics, etc.).

Relationships – Deal with wholesalers, guilds, nobles, and shady contacts.

Events & Cycles – Seasonal harvests, regional shortages, wars, fairs, and religious festivals impact demand.

Choice & Consequence – Players can cheat, bribe, or manipulate, but risk exposure and punishment.

Expansion – Eventually produce goods yourself (farms, workshops, mines), gaining independence from suppliers.

⚖️ Balance Between Fun and Realism

Not Ultra-Realistic: We want to capture the “flavor” of medieval trade, not the grind of accounting.

Gameified Systems: Inspired by real merchant practices (like fairs, bills of exchange, couriers, seasonal goods from Spufford’s Power and Profit), but simplified into accessible mechanics.

Special Elements: Fantasy-like touches (cold-keeping creatures, magical contracts, rare exotic races with unique abilities) keep it light and fun.

🛠️ What is Doable

Core Mechanics Feasible:

Dynamic pricing system with supply/demand shifts.

Seasonal and regional product variation.

Relationship system (trust, reputation, rivalries).

Wholesaler and production ownership loop.

Event-based gameplay (fairs, disasters, wars).

Stretch Goals:

Multiplayer trading competition.

Detailed land/sea route system with carriers, tolls, piracy (like historical challenges from Spufford).

More advanced production chains (raw materials → refined goods).

Key Features We Envision

Playable Races/Backgrounds – Each with perks and weaknesses (e.g., desert traders resist spoilage, mountain clans move faster through passes, etc.).

Wholesaler Relations – Access to better prices and stock depends on trust or manipulation.

Market Manipulation – Players can spread rumors, fake shortages, or mix in cheap goods.

Freshness & Spoilage – Goods lose value over time unless preserved (by salt, ice, or fantastical methods).

Fairs & Events – Big spikes of demand/supply, social networking, and high-risk deals.

Cheating & Bribery – Always tempting, but risks blacklisting or legal punishment.

Production Phase – Players can invest in their own farms, vineyards, workshops, or even mines to secure independence.

Endgame – Become a merchant-prince controlling trade routes, cities, or even financing kings.

Inspirations & Sources

Historical Grounding: Peter Spufford’s Power and Profit describes how merchants operated, fairs functioned, goods were transported, and networks formed.

Gameplay Parallels: Games like Patrician, Anno, Mount & Blade: Bannerlord (economy side), and Port Royale.

Fantasy Layer: Adds accessibility and excitement without breaking the merchant theme.

 In short: Our concept is a fun, semi-historical merchant simulator with fantasy twists, where players can rise from humble traders to masters of commerce by trading, scheming, and eventually producing their own goods.

## Development Commands

This is a Unity project without custom build scripts. Development is done through Unity Editor:

- **Open Project**: Use Unity Hub to open the `3dGameFirst.sln` solution file
- **Build**: File → Build Settings → Build (or Build and Run)
- **C# Compilation**: Unity automatically compiles scripts on save
- **Testing**: No automated test framework configured - testing is manual through Unity Editor

## Architecture

### Core Systems
- **GameState** (`Assets/Scripts/Runtime/GameState.cs`): Singleton managing player money, inventory, and cargo capacity
- **TradeController** (`Assets/Scripts/Runtime/TradeController.cs`): Handles all buy/sell transactions with validation
- **Vendor** (`Assets/Scripts/Runtime/Vendor.cs`): Kiosk behavior with stock management and automatic camera-facing Billboard component

### Data Layer (ScriptableObjects)
- **TradeItem** (`Assets/Scripts/Data/TradeItem.cs`): Item definitions with pricing, weight, and perishable flags
- **MerchantData** (`Assets/Scripts/Data/MerchantData.cs`): Merchant behavior, pricing multipliers, and stock preferences

### UI Systems
- **VendorUI** (`Assets/Scripts/UI/VendorUI.cs`): World-space Canvas interface for each kiosk
- **GameHUD** (`Assets/Scripts/UI/GameHUD.cs`): Screen-space overlay showing money/capacity/inventory
- **TradingUI** (`Assets/Scripts/UI/TradingUI.cs`): Main trading interface
- **InventoryUI** (`Assets/Scripts/UI/InventoryUI.cs`): Player inventory management

### Directory Structure
```
Assets/
├── Data/ - ScriptableObject data files
├── Scripts/
│   ├── Runtime/ - Core game logic
│   ├── Data/ - ScriptableObject definitions
│   ├── UI/ - All UI components (both UGUI and UI Toolkit variants)
│   ├── Editor/ - Editor tools and setup guides
│   ├── Trading/ - Trading system components
│   ├── Inventory/ - Inventory management
│   ├── NPCs/ - NPC/Vendor related scripts
│   └── Player/ - Player-specific functionality
└── Scenes/ - Unity scene files
```

## Technical Requirements

- **Unity Version**: 6000.2.4f1 (Unity 6.2)
- **Target Framework**: .NET Standard 2.1
- **Required Packages**: TextMeshPro (all text uses TMP components)
- **Optional**: URP (works with Built-in or URP rendering)
- **Input System**: Modern Unity Input System package

## World-Space Canvas Pattern

Important UI pattern used throughout the project:
```
Kiosk GameObject
├── Vendor Component (MerchantData assigned)
└── Canvas (Child)
    ├── Canvas Component (World Space, scale 0.01)
    ├── UI Component (VendorUI/TradingUI)
    └── UI Elements (TMP_Dropdown, Buttons, etc.)
```

Canvas automatically faces camera via Billboard component added by Vendor script.

## Economic System

- **HAL (Wholesaler)**: 0.8x price multiplier
- **Market (Retailer)**: 1.2x price multiplier
- **Example**: Base price 10 → HAL sells for 8, Market buys for 12
- **Profit Margin**: 4 coins per unit enables progression

## Editor Tools

- **Setup Guide**: Unity Editor → Portus → Setup Guide (detailed setup instructions)
- **Asset Generators**: Quick creation tools for ScriptableObject data assets
  - Right-click Assets/Data → Portus → Trade Item
  - Right-click Assets/Data → Portus → Merchant Data

## VSCode Configuration

The project includes VSCode settings (`.vscode/settings.json`) that:
- Hide Unity-generated files and folders in Explorer
- Set up proper file associations for Unity asset files
- Configure the default solution file

## Known Limitations & Extension Points

- No save/load system
- No audio integration
- Basic kiosk visuals (primitive cubes)
- Single scene support
- TODO comments throughout code indicate planned features:
  - Reputation system
  - Seasonal price multipliers
  - Perishable goods time-decay
  - Inspection events for contraband
  - Bulk purchase discounts