using System;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class CombatCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static bool _infiniteSpecialAttackEnabled = false;
        private static bool _infiniteDamageEnabled = false;
        private static bool _freezeEnemiesEnabled = false;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
        }

        public static void AutoKill()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            // Kill all monsters
            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                
                // Check if it's a monster
                var isMonsterProperty = characterType.GetProperty("IsMonster", BindingFlags.Public | BindingFlags.Instance);
                if (isMonsterProperty?.GetValue(character) as bool? == true)
                {
                    // Set health to 0
                    var healthProperty = characterType.GetProperty("Health", BindingFlags.Public | BindingFlags.Instance);
                    if (healthProperty != null)
                    {
                        healthProperty.SetValue(character, 0);
                    }
                }
            }
        }

        public static void InfiniteDamage()
        {
            if (!_infiniteDamageEnabled) return;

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
                // Set damage to maximum
                var minDamageProperty = toolType.GetProperty("minDamage", BindingFlags.Public | BindingFlags.Instance);
                var maxDamageProperty = toolType.GetProperty("maxDamage", BindingFlags.Public | BindingFlags.Instance);
                
                if (minDamageProperty != null) minDamageProperty.SetValue(currentTool, 999);
                if (maxDamageProperty != null) maxDamageProperty.SetValue(currentTool, 999);
            }
        }

        public static bool IsInfiniteDamageEnabled() => _infiniteDamageEnabled;
        public static void SetInfiniteDamage(bool enabled)
        {
            _infiniteDamageEnabled = enabled;
            if (enabled) InfiniteDamage();
        }

        public static void FreezeEnemies()
        {
            if (!_freezeEnemiesEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            // Freeze all monsters
            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                
                var isMonsterProperty = characterType.GetProperty("IsMonster", BindingFlags.Public | BindingFlags.Instance);
                if (isMonsterProperty?.GetValue(character) as bool? == true)
                {
                    var canMoveProperty = characterType.GetProperty("CanMove", BindingFlags.Public | BindingFlags.Instance);
                    if (canMoveProperty != null)
                    {
                        canMoveProperty.SetValue(character, false);
                    }
                }
            }
        }

        public static bool IsFreezeEnemiesEnabled() => _freezeEnemiesEnabled;
        public static void SetFreezeEnemies(bool enabled)
        {
            _freezeEnemiesEnabled = enabled;
            if (enabled) FreezeEnemies();
        }

        public static void InfiniteSpecialAttack()
        {
            if (!_infiniteSpecialAttackEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get current tool/weapon
            var currentToolProperty = player.GetType().GetProperty("CurrentTool", BindingFlags.Public | BindingFlags.Instance);
            var currentTool = currentToolProperty?.GetValue(player);
            if (currentTool == null) return;

            var toolType = currentTool.GetType();
            if (toolType.Name.Contains("MeleeWeapon") || toolType.Name.Contains("Slingshot"))
            {
                // Reset special attack cooldown
                var specialCooldownProperty = toolType.GetProperty("specialCooldown", BindingFlags.Public | BindingFlags.Instance);
                if (specialCooldownProperty != null)
                {
                    specialCooldownProperty.SetValue(currentTool, 0);
                }
            }
        }

        public static bool IsInfiniteSpecialAttackEnabled() => _infiniteSpecialAttackEnabled;
        public static void SetInfiniteSpecialAttack(bool enabled)
        {
            _infiniteSpecialAttackEnabled = enabled;
            if (enabled)
            {
                InfiniteSpecialAttack();
            }
        }
    }
}

