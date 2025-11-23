using System;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class Loader
    {
        public static void Load()
        {
            try
            {
                // Load the game's assembly
                var gameAssembly = Assembly.Load("Stardew Valley");
                if (gameAssembly == null)
                {
                    throw new Exception("Failed to load Stardew Valley assembly");
                }

                // Initialize all cheat systems with game assembly
                PlayerCheats.Initialize(gameAssembly);
                AutomationCheats.Initialize(gameAssembly);
                WorldCheats.Initialize(gameAssembly);
                MovementCheats.Initialize(gameAssembly);
                CombatCheats.Initialize(gameAssembly);
                ItemCheats.Initialize(gameAssembly);
                NPCCheats.Initialize(gameAssembly);
                VisualCheats.Initialize(gameAssembly);
                BuildingCheats.Initialize(gameAssembly);

                // Initialize the cheat system
                CheatManager.Initialize(gameAssembly);
                HookManager.Initialize(gameAssembly);
                ImGuiController.Initialize();

                // Start the cheat system
                CheatManager.Start();
            }
            catch (Exception ex)
            {
                // Log error (in production, you'd want proper logging)
                System.Diagnostics.Debug.WriteLine($"Loader error: {ex.Message}");
            }
        }
    }
}

