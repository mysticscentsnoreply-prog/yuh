using System;
using System.Collections.Generic;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class AutomationCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static Type? _cropType;
        private static Type? _farmType;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
            _cropType = gameAssembly.GetType("StardewValley.TerrainFeatures.HoeDirt");
            _farmType = gameAssembly.GetType("StardewValley.Locations.Farm");
        }

        public static void AutoHarvest()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            // Get current location
            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Get terrain features (crops)
            var terrainFeaturesField = currentLocation.GetType().GetField("terrainFeatures", BindingFlags.Public | BindingFlags.Instance);
            if (terrainFeaturesField == null) return;

            var terrainFeatures = terrainFeaturesField.GetValue(currentLocation) as System.Collections.IDictionary;
            if (terrainFeatures == null) return;

            // Harvest all ready crops
            foreach (var key in terrainFeatures.Keys)
            {
                var feature = terrainFeatures[key];
                if (feature == null) continue;

                var cropProperty = feature.GetType().GetProperty("crop", BindingFlags.Public | BindingFlags.Instance);
                var crop = cropProperty?.GetValue(feature);
                if (crop == null) continue;

                var readyToHarvestProperty = crop.GetType().GetProperty("readyToHarvest", BindingFlags.Public | BindingFlags.Instance);
                var readyToHarvest = readyToHarvestProperty?.GetValue(crop) as bool?;
                
                if (readyToHarvest == true)
                {
                    // Harvest the crop
                    var harvestMethod = feature.GetType().GetMethod("performUseAction", BindingFlags.Public | BindingFlags.Instance);
                    if (harvestMethod != null)
                    {
                        // Create a tile location
                        var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
                        var tileLocationProperty = feature.GetType().GetProperty("Tile", BindingFlags.Public | BindingFlags.Instance);
                        var tileLocation = tileLocationProperty?.GetValue(feature);
                        
                        if (tileLocation != null)
                        {
                            harvestMethod.Invoke(feature, new[] { tileLocation, currentLocation });
                        }
                    }
                }
            }
        }

        public static void AutoForage()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Get objects on the map
            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (objects == null) return;

            // Auto-pickup forage items
            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get player position
            var farmerType = _gameAssembly?.GetType("StardewValley.Farmer");
            var playerPositionProperty = farmerType?.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
            var playerPosition = playerPositionProperty?.GetValue(player);
            if (playerPosition == null) return;

            var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
            var xProperty = vector2Type?.GetProperty("X", BindingFlags.Public | BindingFlags.Instance);
            var yProperty = vector2Type?.GetProperty("Y", BindingFlags.Public | BindingFlags.Instance);
            if (xProperty == null || yProperty == null) return;

            var playerX = (float)(xProperty.GetValue(playerPosition) ?? 0f);
            var playerY = (float)(yProperty.GetValue(playerPosition) ?? 0f);

            // Iterate through objects and collect forage items within range
            var itemsToRemove = new List<object>();
            foreach (var key in objects.Keys)
            {
                var obj = objects[key];
                if (obj == null) continue;

                var objType = obj.GetType();
                var nameProperty = objType.GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
                var name = nameProperty?.GetValue(obj)?.ToString() ?? "";

                // Check if it's a forage item
                bool isForage = name.Contains("Spring Onion") || name.Contains("Salmonberry") || name.Contains("Blackberry") ||
                    name.Contains("Wild Horseradish") || name.Contains("Daffodil") || name.Contains("Leek") ||
                    name.Contains("Dandelion") || name.Contains("Coconut") || name.Contains("Cactus Fruit") ||
                    name.Contains("Spice Berry") || name.Contains("Grape") || name.Contains("Sweet Pea") ||
                    name.Contains("Common Mushroom") || name.Contains("Wild Plum") || name.Contains("Hazelnut") ||
                    name.Contains("Winter Root") || name.Contains("Crystal Fruit") || name.Contains("Snow Yam") ||
                    name.Contains("Crocus") || name.Contains("Holly") || name.Contains("Cave Carrot");

                if (isForage)
                {
                    var tileLocationProperty = objType.GetProperty("TileLocation", BindingFlags.Public | BindingFlags.Instance);
                    var tileLocation = tileLocationProperty?.GetValue(obj);
                    if (tileLocation != null)
                    {
                        var tileX = (float)(tileLocation.GetType().GetProperty("X")?.GetValue(tileLocation) ?? 0f) * 64f;
                        var tileY = (float)(tileLocation.GetType().GetProperty("Y")?.GetValue(tileLocation) ?? 0f) * 64f;

                        // Check distance (within 2 tiles = 128 pixels)
                        float distance = (float)Math.Sqrt(Math.Pow(playerX - tileX, 2) + Math.Pow(playerY - tileY, 2));
                        if (distance < 128f)
                        {
                            // Collect the item
                            var checkForActionMethod = objType.GetMethod("checkForAction", BindingFlags.Public | BindingFlags.Instance);
                            if (checkForActionMethod != null)
                            {
                                try
                                {
                                    checkForActionMethod.Invoke(obj, new[] { player, currentLocation });
                                    itemsToRemove.Add(key);
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Auto-forage error: {ex.Message}");
                                }
                            }
                        }
                    }
                }
            }

            // Remove collected items
            foreach (var key in itemsToRemove)
            {
                objects.Remove(key);
            }
        }

        public static void AutoPet()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Get characters (animals)
            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Pet all animals
            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                var name = characterType.GetProperty("Name")?.GetValue(character)?.ToString();
                
                // Check if it's a farm animal
                if (name != null && (name.Contains("Cow") || name.Contains("Chicken") || name.Contains("Pig") || name.Contains("Goat") || name.Contains("Sheep")))
                {
                    // Pet the animal
                    var petMethod = characterType.GetMethod("pet", BindingFlags.Public | BindingFlags.Instance);
                    if (petMethod != null)
                    {
                        petMethod.Invoke(character, new[] { player, false });
                    }
                }
            }
        }

        public static void AutoFillMachines()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (objects == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get player inventory
            var farmerType = _gameAssembly?.GetType("StardewValley.Farmer");
            var itemsProperty = farmerType?.GetProperty("Items", BindingFlags.Public | BindingFlags.Instance);
            var items = itemsProperty?.GetValue(player) as System.Collections.IList;
            if (items == null) return;

            // Fill machines automatically (kegs, furnaces, preserve jars, etc.)
            foreach (var key in objects.Keys)
            {
                var obj = objects[key];
                if (obj == null) continue;

                var objType = obj.GetType();
                var objName = objType.Name;

                // Check if it's a machine that can be filled
                bool isMachine = objName.Contains("Keg") || objName.Contains("Furnace") || objName.Contains("PreservesJar") ||
                    objName.Contains("CheesePress") || objName.Contains("Loom") || objName.Contains("OilMaker") ||
                    objName.Contains("MayonnaiseMachine") || objName.Contains("SeedMaker") || objName.Contains("Crystalarium") ||
                    objName.Contains("RecyclingMachine") || objName.Contains("BeeHouse");

                if (isMachine)
                {
                    // Check if machine is empty
                    var heldObjectProperty = objType.GetProperty("heldObject", BindingFlags.Public | BindingFlags.Instance);
                    var heldObject = heldObjectProperty?.GetValue(obj);
                    
                    if (heldObject == null)
                    {
                        // Try to find appropriate item from inventory to fill machine
                        foreach (var item in items)
                        {
                            if (item == null) continue;
                            
                            var itemType = item.GetType();
                            var itemNameProperty = itemType.GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
                            var itemName = itemNameProperty?.GetValue(item)?.ToString() ?? "";

                            // Check if item is appropriate for this machine
                            bool canFill = false;
                            if (objName.Contains("Keg") && (itemName.Contains("Fruit") || itemName.Contains("Vegetable") || itemName.Contains("Honey")))
                                canFill = true;
                            else if (objName.Contains("Furnace") && (itemName.Contains("Ore") || itemName.Contains("Coal")))
                                canFill = true;
                            else if (objName.Contains("PreservesJar") && (itemName.Contains("Fruit") || itemName.Contains("Vegetable")))
                                canFill = true;
                            else if (objName.Contains("CheesePress") && itemName.Contains("Milk"))
                                canFill = true;
                            else if (objName.Contains("Loom") && itemName.Contains("Cloth"))
                                canFill = true;
                            else if (objName.Contains("OilMaker") && (itemName.Contains("Seed") || itemName.Contains("Corn") || itemName.Contains("Sunflower")))
                                canFill = true;

                            if (canFill)
                            {
                                // Fill the machine
                                var performObjectDropInActionMethod = objType.GetMethod("performObjectDropInAction", BindingFlags.Public | BindingFlags.Instance);
                                if (performObjectDropInActionMethod != null)
                                {
                                    try
                                    {
                                        performObjectDropInActionMethod.Invoke(obj, new[] { item, false, player });
                                        break; // One item per machine per update
                                    }
                                    catch (Exception ex)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"Auto-fill machine error: {ex.Message}");
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public static void InstantMachineProcessing()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (objects == null) return;

            // Set machine processing time to 0
            foreach (var key in objects.Keys)
            {
                var obj = objects[key];
                if (obj == null) continue;

                var minutesUntilReadyField = obj.GetType().GetField("minutesUntilReady", BindingFlags.Public | BindingFlags.Instance);
                if (minutesUntilReadyField != null)
                {
                    minutesUntilReadyField.SetValue(obj, 0);
                }
            }
        }

        public static void AutoWater()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var terrainFeaturesField = currentLocation.GetType().GetField("terrainFeatures", BindingFlags.Public | BindingFlags.Instance);
            if (terrainFeaturesField == null) return;

            var terrainFeatures = terrainFeaturesField.GetValue(currentLocation) as System.Collections.IDictionary;
            if (terrainFeatures == null) return;

            // Water all crops
            foreach (var key in terrainFeatures.Keys)
            {
                var feature = terrainFeatures[key];
                if (feature == null) continue;

                var stateProperty = feature.GetType().GetProperty("state", BindingFlags.Public | BindingFlags.Instance);
                if (stateProperty != null)
                {
                    stateProperty.SetValue(feature, 1); // Watered state
                }
            }
        }

        public static void InfiniteWateringCan()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get current tool (watering can)
            var currentToolProperty = player.GetType().GetProperty("CurrentTool", BindingFlags.Public | BindingFlags.Instance);
            var currentTool = currentToolProperty?.GetValue(player);
            if (currentTool == null) return;

            var toolType = currentTool.GetType();
            if (toolType.Name.Contains("WateringCan"))
            {
                var waterLeftField = toolType.GetField("WaterLeft", BindingFlags.Public | BindingFlags.Instance);
                if (waterLeftField != null)
                {
                    waterLeftField.SetValue(currentTool, 100);
                }
            }
        }
    }
}

