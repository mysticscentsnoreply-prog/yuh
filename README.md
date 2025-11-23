# Stardew Valley Internal Cheat System

A complete internal cheat system for Stardew Valley with an ASCII loader and ImGui-based in-game menu.

## Project Structure

- **StardewCheatLoader** - Console EXE launcher that injects the DLL into the game
- **StardewCheatInternal** - DLL that gets injected into the game process

## Features

### Player Cheats
- Unlimited Money
- Infinite Energy
- Infinite Health
- Max Skills (all 10)
- Max Luck
- No Clip
- Fly Mode
- Fast Tool Charge
- God Mode
- One-Hit Kill

### Automation Cheats
- Auto-Harvest crops
- Auto-Forage pickup
- Auto-Pet animals
- Auto-Fill machines
- Instant machine processing
- Auto-Water crops
- Infinite watering can

### Item System
- Item Spawner (searchable dropdown)
- Infinite stack toggle
- Auto-pickup items

### NPC Control
- Max relationships (all hearts)
- Freeze NPC movement
- Teleport NPC to player
- Max pet hearts

### World / Environment
- Time control (freeze, slow, fast)
- Season editor
- Weather editor
- Freeze day
- Remove debris
- Toggle monsters

### Movement
- Speed slider
- Dash boost
- NoClip
- Fly mode
- Warp Anywhere (teleport to locations)

### Combat
- Auto-kill nearby enemies
- Infinite weapon damage
- Freeze enemies

### Visual / ESP
- NPC ESP (name, heart level)
- Monster ESP
- Forage ESP
- Chest ESP
- Item ESP
- Tile grid overlay
- Farm productivity overlay

### Building & Farm Tools
- Instant building
- Place-anywhere mode
- No collision on objects
- Unlimited sprinkler range

## Building

1. Open `StardewCheat.sln` in Visual Studio or use `dotnet build`
2. Build both projects
3. The loader EXE will be in `StardewCheatLoader/bin/Debug/net6.0/`
4. The DLL will be in `StardewCheatInternal/bin/Debug/net6.0/`

## Usage

1. Run `StardewCheatLoader.exe`
2. Choose option [1] to inject into running game, or [2] to auto-launch and inject
3. Once injected, press [INSERT] in-game to toggle the cheat menu
4. Use the tabs to navigate different cheat categories

## Requirements

- .NET 6.0 SDK
- Stardew Valley installed
- Windows OS (for process injection)

## Notes

- This project uses reflection to access game classes, so it should work with different game versions
- The Mono injector is a simplified implementation - a production version would need more robust Mono API calls
- Some features may require additional game-specific knowledge to fully implement

## Disclaimer

This is for educational purposes. Use at your own risk.

