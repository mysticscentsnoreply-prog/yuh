using System;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class PlayerCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _farmerType;
        private static Type? _game1Type;
        private static bool _noClipEnabled = false;
        private static bool _flyModeEnabled = false;
        private static bool _freezeDamageEnabled = false;
        private static float _speedMultiplier = 1.0f;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _farmerType = gameAssembly.GetType("StardewValley.Farmer");
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
        }

        public static void UnlimitedMoney()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            var moneyField = _farmerType?.GetField("money", BindingFlags.Public | BindingFlags.Instance);
            if (moneyField != null)
            {
                moneyField.SetValue(player, 999999);
            }
        }

        public static void InfiniteEnergy()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            var staminaProperty = _farmerType?.GetProperty("Stamina", BindingFlags.Public | BindingFlags.Instance);
            var maxStaminaProperty = _farmerType?.GetProperty("MaxStamina", BindingFlags.Public | BindingFlags.Instance);
            
            if (staminaProperty != null && maxStaminaProperty != null)
            {
                var maxStamina = maxStaminaProperty.GetValue(player);
                staminaProperty.SetValue(player, maxStamina);
            }
        }

        public static void InfiniteHealth()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            var healthProperty = _farmerType?.GetProperty("Health", BindingFlags.Public | BindingFlags.Instance);
            var maxHealthProperty = _farmerType?.GetProperty("MaxHealth", BindingFlags.Public | BindingFlags.Instance);
            
            if (healthProperty != null && maxHealthProperty != null)
            {
                var maxHealth = maxHealthProperty.GetValue(player);
                healthProperty.SetValue(player, maxHealth);
            }
        }

        public static void MaxSkills()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            string[] skillNames = { "Farming", "Mining", "Foraging", "Fishing", "Combat" };
            foreach (var skillName in skillNames)
            {
                var skillField = _farmerType?.GetField($"experience{skillName}", BindingFlags.Public | BindingFlags.Instance);
                if (skillField != null)
                {
                    // Set to max experience (15000 for level 10)
                    skillField.SetValue(player, 15000);
                }
            }
        }

        public static void MaxLuck()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            var dailyLuckProperty = _farmerType?.GetProperty("DailyLuck", BindingFlags.Public | BindingFlags.Instance);
            if (dailyLuckProperty != null)
            {
                dailyLuckProperty.SetValue(player, 1.0);
            }
        }

        public static void NoClip()
        {
            if (!_noClipEnabled) return;
            
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Disable collision by setting CanMove and bypassing collision checks
            var canMoveProperty = _farmerType?.GetProperty("CanMove", BindingFlags.Public | BindingFlags.Instance);
            if (canMoveProperty != null)
            {
                canMoveProperty.SetValue(player, true);
            }

            // Disable collision detection by setting position directly
            var positionProperty = _farmerType?.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
            if (positionProperty != null)
            {
                // Ensure player can move through objects
                var isCollidingProperty = _farmerType?.GetProperty("IsColliding", BindingFlags.Public | BindingFlags.Instance);
                if (isCollidingProperty != null)
                {
                    isCollidingProperty.SetValue(player, false);
                }
            }
        }

        public static void FlyMode()
        {
            if (!_flyModeEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get current position
            var positionProperty = _farmerType?.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
            var position = positionProperty?.GetValue(player);
            if (position == null) return;

            var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
            var xProperty = vector2Type?.GetProperty("X", BindingFlags.Public | BindingFlags.Instance);
            var yProperty = vector2Type?.GetProperty("Y", BindingFlags.Public | BindingFlags.Instance);
            if (xProperty == null || yProperty == null) return;

            float currentY = (float)(yProperty.GetValue(position) ?? 0f);

            // Check for space (up) and control (down) keys for vertical movement
            var inputManagerType = typeof(InputManager);
            var getKeyStateMethod = typeof(System.Windows.Forms.Keys).Assembly.GetType("System.Windows.Forms.Control")?
                .GetMethod("IsKeyPressed", BindingFlags.Public | BindingFlags.Static);
            
            // Use direct key check via InputManager pattern
            // Space = ascend, Control = descend
            bool spacePressed = (System.Runtime.InteropServices.Marshal.GetAsyncKeyState(0x20) & 0x8000) != 0;
            bool ctrlPressed = (System.Runtime.InteropServices.Marshal.GetAsyncKeyState(0x11) & 0x8000) != 0;

            float flySpeed = 5.0f;
            if (spacePressed)
            {
                currentY -= flySpeed;
            }
            if (ctrlPressed)
            {
                currentY += flySpeed;
            }

            // Update position
            yProperty.SetValue(position, currentY);
            positionProperty.SetValue(player, position);
        }

        public static bool IsNoClipEnabled() => _noClipEnabled;
        public static void SetNoClip(bool enabled)
        {
            _noClipEnabled = enabled;
            if (enabled) NoClip();
        }

        public static bool IsFlyModeEnabled() => _flyModeEnabled;
        public static void SetFlyMode(bool enabled)
        {
            _flyModeEnabled = enabled;
            if (enabled) FlyMode();
        }

        public static void FastToolCharge()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Set tool charge speed
            var toolChargeField = _farmerType?.GetField("toolCharge", BindingFlags.Public | BindingFlags.Instance);
            if (toolChargeField != null)
            {
                toolChargeField.SetValue(player, 1.0f);
            }
        }

        public static void GodMode()
        {
            InfiniteHealth();
            InfiniteEnergy();
            // Additional god mode protections
        }

        private static bool _oneHitKillEnabled = false;

        public static void OneHitKill()
        {
            if (!_oneHitKillEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get current weapon
            var currentToolProperty = player.GetType().GetProperty("CurrentTool", BindingFlags.Public | BindingFlags.Instance);
            var currentTool = currentToolProperty?.GetValue(player);
            if (currentTool == null) return;

            var toolType = currentTool.GetType();
            if (toolType.Name.Contains("MeleeWeapon") || toolType.Name.Contains("Slingshot"))
            {
                // Set damage to maximum to ensure one-hit kill
                var minDamageProperty = toolType.GetProperty("minDamage", BindingFlags.Public | BindingFlags.Instance);
                var maxDamageProperty = toolType.GetProperty("maxDamage", BindingFlags.Public | BindingFlags.Instance);
                
                if (minDamageProperty != null) minDamageProperty.SetValue(currentTool, 9999);
                if (maxDamageProperty != null) maxDamageProperty.SetValue(currentTool, 9999);
            }
        }

        public static bool IsOneHitKillEnabled() => _oneHitKillEnabled;
        public static void SetOneHitKill(bool enabled)
        {
            _oneHitKillEnabled = enabled;
            if (enabled) OneHitKill();
        }

        public static void FreezeDamage()
        {
            if (!_freezeDamageEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Keep health at max (prevent damage)
            InfiniteHealth();
        }

        public static bool IsFreezeDamageEnabled() => _freezeDamageEnabled;
        public static void SetFreezeDamage(bool enabled)
        {
            _freezeDamageEnabled = enabled;
            if (enabled)
            {
                FreezeDamage();
            }
        }
    }
}

