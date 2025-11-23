using System;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class MovementCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static Type? _farmerType;
        private static float _speedMultiplier = 1.0f;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
            _farmerType = gameAssembly.GetType("StardewValley.Farmer");
        }

        public static void SpeedBoost()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Modify movement speed
            var speedProperty = _farmerType?.GetProperty("Speed", BindingFlags.Public | BindingFlags.Instance);
            if (speedProperty != null)
            {
                speedProperty.SetValue(player, 5.0f * _speedMultiplier);
            }
        }

        public static void SetSpeedMultiplier(float multiplier)
        {
            _speedMultiplier = multiplier;
            SpeedBoost();
        }

        private static bool _dashBoostEnabled = false;

        public static void DashBoost()
        {
            if (!_dashBoostEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Enable dash/run boost by increasing speed temporarily when running
            var speedProperty = _farmerType?.GetProperty("Speed", BindingFlags.Public | BindingFlags.Instance);
            if (speedProperty != null)
            {
                var currentSpeed = (float)(speedProperty.GetValue(player) ?? 0f);
                // Boost speed by 50% when moving
                if (currentSpeed > 0)
                {
                    speedProperty.SetValue(player, currentSpeed * 1.5f);
                }
            }

            // Also ensure CanMove is true
            var canMoveProperty = _farmerType?.GetProperty("CanMove", BindingFlags.Public | BindingFlags.Instance);
            if (canMoveProperty != null)
            {
                canMoveProperty.SetValue(player, true);
            }
        }

        public static bool IsDashBoostEnabled() => _dashBoostEnabled;
        public static void SetDashBoost(bool enabled)
        {
            _dashBoostEnabled = enabled;
            if (enabled) DashBoost();
        }

        public static void TeleportToLocation(string locationName)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get location coordinates based on name
            var locationData = GetLocationData(locationName);
            if (locationData == null) return;

            // Teleport player
            var positionProperty = _farmerType?.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
            if (positionProperty != null)
            {
                // Create Vector2 for position
                var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
                var vector2Constructor = vector2Type?.GetConstructor(new[] { typeof(float), typeof(float) });
                if (vector2Constructor != null)
                {
                    var position = vector2Constructor.Invoke(new object[] { locationData.X, locationData.Y });
                    positionProperty.SetValue(player, position);
                }
            }

            // Change location if needed
            var warpMethod = _game1Type?.GetMethod("warpFarmer", BindingFlags.Public | BindingFlags.Static);
            if (warpMethod != null)
            {
                warpMethod.Invoke(null, new object[] { locationData.MapName, locationData.X, locationData.Y, false });
            }
        }

        private static LocationData? GetLocationData(string locationName)
        {
            return locationName switch
            {
                "Farmhouse" => new LocationData { MapName = "FarmHouse", X = 3, Y = 11 },
                "Town" => new LocationData { MapName = "Town", X = 64, Y = 96 },
                "Blacksmith" => new LocationData { MapName = "Town", X = 28, Y = 102 },
                "Beach" => new LocationData { MapName = "Beach", X = 20, Y = 4 },
                "Mines Level 1" => new LocationData { MapName = "Mine", X = 3, Y = 4 },
                "Skull Cavern" => new LocationData { MapName = "SkullCave", X = 3, Y = 4 },
                "Ginger Island" => new LocationData { MapName = "IslandSouth", X = 11, Y = 11 },
                "Desert" => new LocationData { MapName = "Desert", X = 35, Y = 43 },
                "Forest" => new LocationData { MapName = "Forest", X = 64, Y = 15 },
                "Wizard Tower" => new LocationData { MapName = "Forest", X = 5, Y = 20 },
                "Bus Stop" => new LocationData { MapName = "BusStop", X = 10, Y = 9 },
                _ => null
            };
        }

        private static bool _clickToTeleportEnabled = false;
        private static System.Numerics.Vector2? _teleportTarget = null;

        public static void SetClickToTeleport(bool enabled)
        {
            _clickToTeleportEnabled = enabled;
        }

        public static bool IsClickToTeleportEnabled()
        {
            return _clickToTeleportEnabled;
        }

        public static void OnUpdate()
        {
            // Click-to-teleport is handled by InputManager.Update()
            // This method is called from CheatManager but the actual functionality
            // is in InputManager which detects mouse clicks and calls TeleportToMousePosition
            // No action needed here as InputManager handles it
        }

        public static void TeleportToMousePosition(float screenX, float screenY)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Convert screen coordinates to world coordinates
            var viewportProperty = _game1Type?.GetProperty("viewport", BindingFlags.Public | BindingFlags.Static);
            var viewport = viewportProperty?.GetValue(null);
            if (viewport == null) return;

            var viewportType = viewport.GetType();
            var viewportXProperty = viewportType.GetProperty("X", BindingFlags.Public | BindingFlags.Instance);
            var viewportYProperty = viewportType.GetProperty("Y", BindingFlags.Public | BindingFlags.Instance);

            if (viewportXProperty == null || viewportYProperty == null) return;

            var viewportX = (int)(viewportXProperty.GetValue(viewport) ?? 0);
            var viewportY = (int)(viewportYProperty.GetValue(viewport) ?? 0);

            float worldX = screenX + viewportX;
            float worldY = screenY + viewportY;

            // Teleport player
            var positionProperty = _farmerType?.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
            if (positionProperty != null)
            {
                var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
                var vector2Constructor = vector2Type?.GetConstructor(new[] { typeof(float), typeof(float) });
                if (vector2Constructor != null)
                {
                    var position = vector2Constructor.Invoke(new object[] { worldX, worldY });
                    positionProperty.SetValue(player, position);
                }
            }
        }

        private class LocationData
        {
            public string MapName { get; set; } = string.Empty;
            public int X { get; set; }
            public int Y { get; set; }
        }
    }
}

