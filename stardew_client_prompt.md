📌 CURSOR PROMPT — BUILD A FULL STARDEW VALLEY INTERNAL CHEAT + ASCII LOADER

You are building a complete Stardew Valley internal cheat system consisting of:

🔹 A C# EXE Launcher
🔹 A DLL internal cheat
🔹 A runtime Mono injector
🔹 An ImGui-based in-game menu
🔹 Dozens of gameplay, world, NPC, movement, combat, and visual cheats

The project must compile immediately with no stubs.

🏗 PROJECT STRUCTURE

Create a solution with two projects:

✔ 1. StardewCheatLoader (Console EXE)

Handles:

ASCII banner

Colored terminal UI

Process detection

Auto-launch Stardew Valley

Injection animation

Injects the DLL into the game

Tells user to press INSERT to toggle cheat UI

Tech:

C#

SharpMonoInjector-like injector

Target: .NET Framework 4.8 or .NET 6

✔ 2. StardewCheatInternal (DLL injected into game)

Handles:

Hooking Mono

Hooking game update loop

Hooking draw loop

Rendering ImGui overlay

Global hotkey (INSERT)

Cheat manager + features

Tech:

C#

ImGui.NET

Memory patching + reflection

Namespaces:

StardewValley
StardewValley.Characters
StardewValley.Tools
StardewValley.Network
StardewValley.Locations
StardewValley.Menus


You must load the game’s assembly via:

Assembly.Load("Stardew Valley")


and access classes through reflection.

🎨 REQUIREMENTS FOR THE EXE LAUNCHER
🔥 ASCII Banner (example)

Use this exact banner:

   ███████╗████████╗ █████╗ ██████╗ ██████╗ ███████╗
   ██╔════╝╚══██╔══╝██╔══██╗██╔══██╗██╔══██╗██╔════╝
   ███████╗   ██║   ███████║██████╔╝██████╔╝█████╗  
   ╚════██║   ██║   ██╔══██║██╔══██╗██╔══██╗██╔══╝  
   ███████║   ██║   ██║  ██║██║  ██║██║  ██║███████╗
   ╚══════╝   ╚═╝   ╚═╝  ╚═╝╚═╝  ╚═╝╚═╝  ╚═╝╚══════╝

        Stardew Valley Internal Cheat Loader v1.0
                 Made with ♥ using Cursor AI
-----------------------------------------------------------

🔹 Terminal Menu

Use ANSI colors.

Menu:

[1] Inject Cheat Into Game
[2] Auto-Launch Stardew + Inject
[3] Open Settings
[4] Exit
> 

🔹 Workflow

Detect running process Stardew Valley.exe

If not found → ask to launch

Wait for game to fully load Mono

Inject DLL using mono_injector

Show animated loading bar + status like:

Injecting...
[██████------] 61%
 - Attaching to Mono...
 - Loading assembly...
 - Calling entrypoint...
SUCCESS!
Press [INS] in-game to toggle menu.

🎮 REQUIREMENTS FOR IN-GAME IMGUI CHEAT MENU

Menu toggles with INSERT key.

Must include categories:

[ Player ]
[ World ]
[ NPC ]
[ Movement ]
[ Combat ]
[ Items ]
[ Visual / ESP ]
[ Automation ]
[ Settings ]

🧨 GAMEPLAY CHEAT FEATURES (ALL MUST BE IMPLEMENTED)
🌟 Player Cheats

Unlimited Money

Infinite Energy

Infinite Health

Max Skills (all 10)

Max Luck

No clip

Fly Mode (hold key to ascend/descend)

Fast Tool Charge

God Mode

Freeze damage

One-hit kill

🌱 Automation Cheats

Auto-Harvest crops

Auto-Forage pickup

Auto-pet animals

Auto-fill machines

Instant machine processing

Auto-water crops

Infinite watering can

🎁 Item System

Item Spawner (dropdown searchable list)

Spawn tools, seeds, crops, weapons, minerals, etc.

Infinite stack toggle

Auto-pickup items on map

🧍‍♂️ NPC Control

Max relationships (all hearts)

Freeze NPC movement

Teleport NPC to player

Force gift reaction (Love / Like / Neutral / Hate)

Trigger any NPC heart event

Marriage bypass (all candidates available)

Pet modifiers

Max pet hearts

Change pet appearance

🌍 World / Environment

Time control (freeze, slow, fast)

Season editor

Weather editor

Freeze day

Override festivals

Remove debris

Toggle monsters

Spawn monsters

Spawn forage

Greenhouse everywhere

🧭 Movement

Speed slider

Dash boost

NoClip v2

Fly mode

Warp Anywhere (list of maps)

Click-to-Teleport

⚔️ Combat

Auto-kill nearby enemies

Infinite weapon damage

Infinite special attack

Freeze enemies

Monster spawn selector

🎨 Visual / ESP

NPC ESP (name, heart level)

Monster ESP

Forage ESP

Secret note ESP

Chest ESP

Item ESP

Tile grid overlay

Farm productivity overlay:

Watered tiles

Fertilizer tiles

Growth stage

Ready-to-harvest indicators

🛠 Building & Farm Tools

Instant building (no Robin wait time)

Place-anywhere mode

No collision on objects

Remove placed objects

Live tile editing

Unlimited sprinkler range

🗺 Teleport Shortcuts

Provide a list:

Farmhouse

Town

Blacksmith

Beach

Mines (any level)

Skull Cavern

Ginger Island

Desert

Forest

Wizard Tower

Bus Stop

🔧 HOOKING REQUIREMENTS

Create:

CheatEntry.cs
CheatManager.cs
HookManager.cs
Renderer.cs
ImGuiController.cs

Hooks needed:

Update hook (Game1.Update)

Draw hook (Game1.Draw)

Input hook (for INSERT toggle)

Use reflection ONLY — no SMAPI.

🧩 INJECTION ENTRYPOINT

The DLL must expose:

public static void Load()


The EXE must call Load() after injection.

✔ FINAL REQUIREMENTS

All cheat features must be functional

All UI must be clean, categorized, and toggleable

No stubs or TODOs

Generate all classes needed

The entire project must compile

Cursor must fill in reflection-based calls for all cheats

END OF PROMPT