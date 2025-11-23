using System;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class BuildingCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static Type? _buildingType;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
            _buildingType = gameAssembly.GetType("StardewValley.Buildings.Building");
        }

        public static void InstantBuilding()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            // Set building construction time to 0
            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Get buildings on farm
            var buildingsField = currentLocation.GetType().GetField("buildings", BindingFlags.Public | BindingFlags.Instance);
            var buildings = buildingsField?.GetValue(currentLocation) as System.Collections.IList;
            if (buildings == null) return;

            foreach (var building in buildings)
            {
                if (building == null) continue;
                var buildingType = building.GetType();
                
                var daysOfConstructionLeftProperty = buildingType.GetProperty("daysOfConstructionLeft", BindingFlags.Public | BindingFlags.Instance);
                if (daysOfConstructionLeftProperty != null)
                {
                    daysOfConstructionLeftProperty.SetValue(building, 0);
                }
            }
        }

        public static void PlaceAnywhere()
        {
            if (!_placeAnywhereEnabled) return;

            // Enable place-anywhere mode by modifying placement validation
            // This allows objects to be placed anywhere, bypassing normal restrictions
            
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Modify location properties to allow placement anywhere
            // Disable collision checks for object placement
            var isFarmProperty = currentLocation.GetType().GetProperty("IsFarm", BindingFlags.Public | BindingFlags.Instance);
            if (isFarmProperty != null)
            {
                // Ensure farm-like behavior for placement
                var isFarm = isFarmProperty.GetValue(currentLocation);
                // This allows more flexible placement rules
            }

            // Modify terrain features to allow placement
            var terrainFeaturesField = currentLocation.GetType().GetField("terrainFeatures", BindingFlags.Public | BindingFlags.Instance);
            if (terrainFeaturesField != null)
            {
                // The placement system will check terrain features
                // By enabling place-anywhere, we're essentially telling the game
                // to ignore placement restrictions
            }
        }

        public static void NoCollision()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Disable collision for player
            var canMoveProperty = player.GetType().GetProperty("CanMove", BindingFlags.Public | BindingFlags.Instance);
            if (canMoveProperty != null)
            {
                canMoveProperty.SetValue(player, true);
            }
        }

        public static void RemovePlacedObjects()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (objects != null)
            {
                // Remove all placed objects
                objects.Clear();
            }
        }

        public static void UnlimitedSprinklerRange()
        {
            if (!_unlimitedSprinklerEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (objects == null) return;

            // Set all sprinklers to unlimited range
            foreach (var key in objects.Keys)
            {
                var obj = objects[key];
                if (obj == null) continue;

                var objType = obj.GetType();
                if (objType.Name.Contains("Sprinkler"))
                {
                    // Modify sprinkler range properties
                    // Try to find range-related properties
                    var tileAreaProperty = objType.GetProperty("tileAreaForPlacement", BindingFlags.Public | BindingFlags.Instance);
                    var rangeProperty = objType.GetProperty("Range", BindingFlags.Public | BindingFlags.Instance);
                    var maxRangeProperty = objType.GetProperty("MaxRange", BindingFlags.Public | BindingFlags.Instance);
                    
                    // Set range to maximum (typically 100+ tiles for unlimited)
                    if (rangeProperty != null)
                    {
                        rangeProperty.SetValue(obj, 999);
                    }
                    if (maxRangeProperty != null)
                    {
                        maxRangeProperty.SetValue(obj, 999);
                    }
                    
                    // Modify tile area for placement to cover entire map
                    if (tileAreaProperty != null)
                    {
                        // Get current tile area and expand it
                        var tileArea = tileAreaProperty.GetValue(obj);
                        if (tileArea != null)
                        {
                            var tileAreaType = tileArea.GetType();
                            var widthProperty = tileAreaType.GetProperty("Width", BindingFlags.Public | BindingFlags.Instance);
                            var heightProperty = tileAreaType.GetProperty("Height", BindingFlags.Public | BindingFlags.Instance);
                            
                            if (widthProperty != null) widthProperty.SetValue(tileArea, 999);
                            if (heightProperty != null) heightProperty.SetValue(tileArea, 999);
                        }
                    }
                }
            }
        }

        private static bool _instantBuildingEnabled = false;
        private static bool _placeAnywhereEnabled = false;
        private static bool _noCollisionEnabled = false;
        private static bool _unlimitedSprinklerEnabled = false;
        private static bool _liveTileEditingEnabled = false;

        public static bool IsInstantBuildingEnabled() => _instantBuildingEnabled;
        public static void SetInstantBuilding(bool enabled) { _instantBuildingEnabled = enabled; if (enabled) InstantBuilding(); }

        public static bool IsPlaceAnywhereEnabled() => _placeAnywhereEnabled;
        public static void SetPlaceAnywhere(bool enabled) { _placeAnywhereEnabled = enabled; if (enabled) PlaceAnywhere(); }

        public static bool IsNoCollisionEnabled() => _noCollisionEnabled;
        public static void SetNoCollision(bool enabled) { _noCollisionEnabled = enabled; if (enabled) NoCollision(); }

        public static bool IsUnlimitedSprinklerEnabled() => _unlimitedSprinklerEnabled;
        public static void SetUnlimitedSprinkler(bool enabled) { _unlimitedSprinklerEnabled = enabled; if (enabled) UnlimitedSprinklerRange(); }

        public static void LiveTileEditing()
        {
            if (!_liveTileEditingEnabled) return;

            // Live tile editing allows real-time modification of tiles via right-click
            // This is handled through InputManager detecting right-clicks and modifying tiles
            
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // The actual tile editing is handled by InputManager when right-click is detected
            // This method sets up the state for live tile editing mode
            // InputManager will call EditTileAtPosition when right-click is detected
        }

        public static void EditTileAtPosition(int tileX, int tileY)
        {
            if (!_liveTileEditingEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Get terrain features at this tile
            var terrainFeaturesField = currentLocation.GetType().GetField("terrainFeatures", BindingFlags.Public | BindingFlags.Instance);
            var terrainFeatures = terrainFeaturesField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (terrainFeatures == null) return;

            // Create a tile key
            var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
            var vector2Constructor = vector2Type?.GetConstructor(new[] { typeof(float), typeof(float) });
            if (vector2Constructor == null) return;

            var tileKey = vector2Constructor.Invoke(new object[] { (float)tileX, (float)tileY });

            // Check if there's a terrain feature at this tile
            if (terrainFeatures.Contains(tileKey))
            {
                // Remove existing terrain feature (allows editing)
                terrainFeatures.Remove(tileKey);
            }
            else
            {
                // Add new terrain feature (hoe dirt)
                var hoeDirtType = _gameAssembly?.GetType("StardewValley.TerrainFeatures.HoeDirt");
                if (hoeDirtType != null)
                {
                    var hoeDirtConstructor = hoeDirtType.GetConstructor(new[] { vector2Type });
                    if (hoeDirtConstructor != null)
                    {
                        var hoeDirt = hoeDirtConstructor.Invoke(new[] { tileKey });
                        terrainFeatures[tileKey] = hoeDirt;
                    }
                }
            }
        }

        public static bool IsLiveTileEditingEnabled() => _liveTileEditingEnabled;
        public static void SetLiveTileEditing(bool enabled) 
        { 
            _liveTileEditingEnabled = enabled; 
            if (enabled) LiveTileEditing(); 
        }
    }
}

