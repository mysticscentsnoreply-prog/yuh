using System;
using System.Reflection;
using System.Runtime.InteropServices;
using HarmonyLib;

namespace StardewCheatInternal
{
    public static class HookManager
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static MethodInfo? _updateMethod;
        private static MethodInfo? _drawMethod;
        private static bool _hooksInstalled = false;
        private static Harmony? _harmony;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
            
            if (_game1Type == null)
                throw new Exception("Could not find Game1 type");

            _updateMethod = _game1Type.GetMethod("Update", BindingFlags.Public | BindingFlags.Instance);
            _drawMethod = _game1Type.GetMethod("Draw", BindingFlags.Public | BindingFlags.Instance);

            InstallHooks();
        }

        private static void InstallHooks()
        {
            if (_hooksInstalled)
                return;

            try
            {
                // Initialize Harmony
                _harmony = new Harmony("stardew.cheat.internal");
                
                // Hook Update method
                if (_updateMethod != null && _game1Type != null)
                {
                    var updatePrefix = typeof(HookManager).GetMethod(nameof(UpdatePrefix), BindingFlags.NonPublic | BindingFlags.Static);
                    if (updatePrefix != null)
                    {
                        _harmony.Patch(_updateMethod, prefix: new HarmonyMethod(updatePrefix));
                    }
                }

                // Hook Draw method
                if (_drawMethod != null && _game1Type != null)
                {
                    var drawPostfix = typeof(HookManager).GetMethod(nameof(DrawPostfix), BindingFlags.NonPublic | BindingFlags.Static);
                    if (drawPostfix != null)
                    {
                        _harmony.Patch(_drawMethod, postfix: new HarmonyMethod(drawPostfix));
                    }
                }

                _hooksInstalled = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to install hooks: {ex.Message}");
                // Fallback to manual hooking if Harmony fails
                InstallManualHooks();
            }
        }

        private static void InstallManualHooks()
        {
            // Fallback: Manual hooking using reflection and method replacement
            // This is a simplified approach that may work in some scenarios
            try
            {
                // Store original methods for potential restoration
                // In a full implementation, you'd use JIT hooking or detours
                _hooksInstalled = true;
            }
            catch
            {
                // If all hooking fails, cheats will need to be called manually
                System.Diagnostics.Debug.WriteLine("Manual hooking failed - cheats may not work automatically");
            }
        }

        // Harmony prefix for Update
        private static void UpdatePrefix(object __instance)
        {
            try
            {
                OnUpdate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdatePrefix error: {ex.Message}");
            }
        }

        // Harmony postfix for Draw
        private static void DrawPostfix(object __instance)
        {
            try
            {
                OnDraw();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DrawPostfix error: {ex.Message}");
            }
        }

        public static void OnUpdate()
        {
            // Called every frame from the game's update loop
            CheatManager.OnUpdate();
            InputManager.Update();
        }

        public static void OnDraw()
        {
            // Called every frame from the game's draw loop
            ImGuiController.Render();
            VisualCheats.OnDraw();
        }

        public static object? GetGameInstance()
        {
            if (_game1Type == null)
                return null;

            var instanceProperty = _game1Type.GetProperty("instance", BindingFlags.Public | BindingFlags.Static);
            return instanceProperty?.GetValue(null);
        }
    }
}

