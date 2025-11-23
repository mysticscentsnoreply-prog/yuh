using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class VisualCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static bool _npcESP = false;
        private static bool _monsterESP = false;
        private static bool _forageESP = false;
        private static bool _chestESP = false;
        private static bool _itemESP = false;
        private static bool _tileGrid = false;
        private static bool _farmOverlay = false;
        private static bool _secretNoteESP = false;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
            CoordinateHelper.Initialize(gameAssembly);
        }

        public static void OnDraw()
        {
            if (_npcESP) DrawNPCESP();
            if (_monsterESP) DrawMonsterESP();
            if (_forageESP) DrawForageESP();
            if (_chestESP) DrawChestESP();
            if (_itemESP) DrawItemESP();
            if (_secretNoteESP) DrawSecretNoteESP();
            if (_tileGrid) DrawTileGrid();
            if (_farmOverlay) DrawFarmOverlay();
        }

        private static void DrawNPCESP()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                
                var isMonsterProperty = characterType.GetProperty("IsMonster", BindingFlags.Public | BindingFlags.Instance);
                if (isMonsterProperty?.GetValue(character) as bool? != true)
                {
                    var nameProperty = characterType.GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
                    var name = nameProperty?.GetValue(character)?.ToString() ?? "Unknown";
                    
                    var positionProperty = characterType.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
                    var position = positionProperty?.GetValue(character);
                    
                    if (position != null)
                    {
                        var screenPos = CoordinateHelper.WorldToScreen(position, gameInstance);
                        if (screenPos.X >= 0 && screenPos.Y >= 0 && screenPos.X < 1920 && screenPos.Y < 1080)
                        {
                            // Get friendship level
                            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
                            var player = playerProperty?.GetValue(gameInstance);
                            string heartText = "";
                            
                            if (player != null)
                            {
                                var farmerType = _gameAssembly?.GetType("StardewValley.Farmer");
                                var friendshipDataProperty = farmerType?.GetProperty("friendshipData", BindingFlags.Public | BindingFlags.Instance);
                                var friendshipData = friendshipDataProperty?.GetValue(player);
                                
                                if (friendshipData is System.Collections.IDictionary friendshipDict && friendshipDict.Contains(name))
                                {
                                    var friendship = friendshipDict[name];
                                    var pointsProperty = friendship?.GetType().GetProperty("Points", BindingFlags.Public | BindingFlags.Instance);
                                    if (pointsProperty != null)
                                    {
                                        var points = (int)(pointsProperty.GetValue(friendship) ?? 0);
                                        var hearts = points / 250;
                                        heartText = $" ({hearts}❤)";
                                    }
                                }
                            }
                            
                            Renderer.DrawText(screenPos, name + heartText, new Vector4(1, 1, 1, 1));
                            Renderer.DrawCircle(screenPos, 20, new Vector4(0, 1, 0, 1), 16, 2);
                        }
                    }
                }
            }
        }

        private static void DrawMonsterESP()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                
                var isMonsterProperty = characterType.GetProperty("IsMonster", BindingFlags.Public | BindingFlags.Instance);
                if (isMonsterProperty?.GetValue(character) as bool? == true)
                {
                    var nameProperty = characterType.GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
                    var name = nameProperty?.GetValue(character)?.ToString() ?? "Monster";
                    
                    var positionProperty = characterType.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
                    var position = positionProperty?.GetValue(character);
                    
                    if (position != null)
                    {
                        var screenPos = CoordinateHelper.WorldToScreen(position, gameInstance);
                        if (screenPos.X >= 0 && screenPos.Y >= 0 && screenPos.X < 1920 && screenPos.Y < 1080)
                        {
                            // Get health
                            var healthProperty = characterType.GetProperty("Health", BindingFlags.Public | BindingFlags.Instance);
                            var maxHealthProperty = characterType.GetProperty("MaxHealth", BindingFlags.Public | BindingFlags.Instance);
                            string healthText = "";
                            
                            if (healthProperty != null && maxHealthProperty != null)
                            {
                                var health = (int)(healthProperty.GetValue(character) ?? 0);
                                var maxHealth = (int)(maxHealthProperty.GetValue(character) ?? 0);
                                healthText = $" [{health}/{maxHealth}]";
                            }
                            
                            Renderer.DrawText(screenPos, name + healthText, new Vector4(1, 0, 0, 1));
                            Renderer.DrawCircle(screenPos, 25, new Vector4(1, 0, 0, 1), 16, 2);
                        }
                    }
                }
            }
        }

        private static void DrawForageESP()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (objects == null) return;

            foreach (var key in objects.Keys)
            {
                var obj = objects[key];
                if (obj == null) continue;

                var objType = obj.GetType();
                var nameProperty = objType.GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
                var name = nameProperty?.GetValue(obj)?.ToString() ?? "";
                
                // Check if it's forage (spring onion, salmonberry, etc.)
                if (name.Contains("Spring Onion") || name.Contains("Salmonberry") || name.Contains("Blackberry") || 
                    name.Contains("Wild Horseradish") || name.Contains("Daffodil") || name.Contains("Leek") || 
                    name.Contains("Dandelion") || name.Contains("Coconut") || name.Contains("Cactus Fruit"))
                {
                    var tileLocationProperty = objType.GetProperty("TileLocation", BindingFlags.Public | BindingFlags.Instance);
                    var tileLocation = tileLocationProperty?.GetValue(obj);
                    
                    if (tileLocation != null)
                    {
                        var worldPos = CoordinateHelper.GetTilePosition(
                            (int)(tileLocation.GetType().GetProperty("X")?.GetValue(tileLocation) ?? 0),
                            (int)(tileLocation.GetType().GetProperty("Y")?.GetValue(tileLocation) ?? 0)
                        );
                        var screenPos = CoordinateHelper.WorldToScreen(worldPos, gameInstance);
                        
                        if (screenPos.X >= 0 && screenPos.Y >= 0 && screenPos.X < 1920 && screenPos.Y < 1080)
                        {
                            Renderer.DrawText(screenPos, name, new Vector4(0, 1, 0, 1));
                            Renderer.DrawCircle(screenPos, 15, new Vector4(0, 1, 0, 1), 8, 1.5f);
                        }
                    }
                }
            }
        }

        private static void DrawChestESP()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (objects == null) return;

            foreach (var key in objects.Keys)
            {
                var obj = objects[key];
                if (obj == null) continue;

                var objType = obj.GetType();
                if (objType.Name.Contains("Chest"))
                {
                    var tileLocationProperty = objType.GetProperty("TileLocation", BindingFlags.Public | BindingFlags.Instance);
                    var tileLocation = tileLocationProperty?.GetValue(obj);
                    
                    if (tileLocation != null)
                    {
                        var tileX = (int)(tileLocation.GetType().GetProperty("X")?.GetValue(tileLocation) ?? 0);
                        var tileY = (int)(tileLocation.GetType().GetProperty("Y")?.GetValue(tileLocation) ?? 0);
                        var worldPos = CoordinateHelper.CreateXnaVector2(tileX * 64f, tileY * 64f);
                        var screenPos = CoordinateHelper.WorldToScreen(worldPos, gameInstance);
                        
                        if (screenPos.X >= 0 && screenPos.Y >= 0 && screenPos.X < 1920 && screenPos.Y < 1080)
                        {
                            Renderer.DrawText(screenPos, "Chest", new Vector4(1, 1, 0, 1));
                            Renderer.DrawRect(
                                new Vector2(screenPos.X - 32, screenPos.Y - 32),
                                new Vector2(screenPos.X + 32, screenPos.Y + 32),
                                new Vector4(1, 1, 0, 1),
                                2
                            );
                        }
                    }
                }
            }
        }

        private static void DrawItemESP()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var debrisField = currentLocation.GetType().GetField("debris", BindingFlags.Public | BindingFlags.Instance);
            var debris = debrisField?.GetValue(currentLocation) as System.Collections.IList;
            if (debris == null) return;

            foreach (var debrisItem in debris)
            {
                if (debrisItem == null) continue;
                
                var debrisType = debrisItem.GetType();
                var chunksProperty = debrisType.GetProperty("chunks", BindingFlags.Public | BindingFlags.Instance);
                var chunks = chunksProperty?.GetValue(debrisItem) as System.Collections.IList;
                
                if (chunks != null && chunks.Count > 0)
                {
                    var firstChunk = chunks[0];
                    if (firstChunk != null)
                    {
                        var chunkType = firstChunk.GetType();
                        var positionProperty = chunkType.GetProperty("position", BindingFlags.Public | BindingFlags.Instance);
                        var position = positionProperty?.GetValue(firstChunk);
                        
                        if (position != null)
                        {
                            var screenPos = CoordinateHelper.WorldToScreen(position, gameInstance);
                            if (screenPos.X >= 0 && screenPos.Y >= 0 && screenPos.X < 1920 && screenPos.Y < 1080)
                            {
                                var itemProperty = debrisType.GetProperty("item", BindingFlags.Public | BindingFlags.Instance);
                                var item = itemProperty?.GetValue(debrisItem);
                                var itemName = item?.GetType().GetProperty("Name")?.GetValue(item)?.ToString() ?? "Item";
                                
                                Renderer.DrawText(screenPos, itemName, new Vector4(0, 0.5f, 1, 1));
                                Renderer.DrawCircle(screenPos, 10, new Vector4(0, 0.5f, 1, 1), 8, 1);
                            }
                        }
                    }
                }
            }
        }

        private static void DrawTileGrid()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Draw tile grid
            const int tileSize = 64;
            var viewportProperty = _game1Type?.GetProperty("viewport", BindingFlags.Public | BindingFlags.Static);
            var viewport = viewportProperty?.GetValue(null);
            
            if (viewport != null)
            {
                var viewportType = viewport.GetType();
                var widthProperty = viewportType.GetProperty("Width", BindingFlags.Public | BindingFlags.Instance);
                var heightProperty = viewportType.GetProperty("Height", BindingFlags.Public | BindingFlags.Instance);
                var xProperty = viewportType.GetProperty("X", BindingFlags.Public | BindingFlags.Instance);
                var yProperty = viewportType.GetProperty("Y", BindingFlags.Public | BindingFlags.Instance);
                
                if (widthProperty != null && heightProperty != null && xProperty != null && yProperty != null)
                {
                    var width = (int)(widthProperty.GetValue(viewport) ?? 0);
                    var height = (int)(heightProperty.GetValue(viewport) ?? 0);
                    var viewportX = (int)(xProperty.GetValue(viewport) ?? 0);
                    var viewportY = (int)(yProperty.GetValue(viewport) ?? 0);
                    
                    int startTileX = viewportX / tileSize;
                    int startTileY = viewportY / tileSize;
                    int endTileX = (viewportX + width) / tileSize + 1;
                    int endTileY = (viewportY + height) / tileSize + 1;
                    
                    for (int x = startTileX; x <= endTileX; x++)
                    {
                        var worldPos = CoordinateHelper.CreateXnaVector2(x * 64f, startTileY * 64f);
                        var screenStart = CoordinateHelper.WorldToScreen(worldPos, gameInstance);
                        var worldEndPos = CoordinateHelper.CreateXnaVector2(x * 64f, endTileY * 64f);
                        var screenEnd = CoordinateHelper.WorldToScreen(worldEndPos, gameInstance);
                        Renderer.DrawLine(screenStart, screenEnd, new Vector4(1, 1, 1, 0.3f), 1);
                    }
                    
                    for (int y = startTileY; y <= endTileY; y++)
                    {
                        var worldPos = CoordinateHelper.CreateXnaVector2(startTileX * 64f, y * 64f);
                        var screenStart = CoordinateHelper.WorldToScreen(worldPos, gameInstance);
                        var worldEndPos = CoordinateHelper.CreateXnaVector2(endTileX * 64f, y * 64f);
                        var screenEnd = CoordinateHelper.WorldToScreen(worldEndPos, gameInstance);
                        Renderer.DrawLine(screenStart, screenEnd, new Vector4(1, 1, 1, 0.3f), 1);
                    }
                }
            }
        }

        private static void DrawFarmOverlay()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Only draw on farm
            var locationNameProperty = currentLocation.GetType().GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
            var locationName = locationNameProperty?.GetValue(currentLocation)?.ToString() ?? "";
            if (!locationName.Contains("Farm")) return;

            var terrainFeaturesField = currentLocation.GetType().GetField("terrainFeatures", BindingFlags.Public | BindingFlags.Instance);
            var terrainFeatures = terrainFeaturesField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (terrainFeatures == null) return;

            foreach (var key in terrainFeatures.Keys)
            {
                var feature = terrainFeatures[key];
                if (feature == null) continue;

                var featureType = feature.GetType();
                if (featureType.Name.Contains("HoeDirt"))
                {
                    var tileLocationProperty = featureType.GetProperty("Tile", BindingFlags.Public | BindingFlags.Instance);
                    var tileLocation = tileLocationProperty?.GetValue(feature);
                    
                    if (tileLocation != null)
                    {
                        var tileX = (int)(tileLocation.GetType().GetProperty("X")?.GetValue(tileLocation) ?? 0);
                        var tileY = (int)(tileLocation.GetType().GetProperty("Y")?.GetValue(tileLocation) ?? 0);
                        var worldPos = CoordinateHelper.CreateXnaVector2(tileX * 64f, tileY * 64f);
                        var screenPos = CoordinateHelper.WorldToScreen(worldPos, gameInstance);
                        
                        if (screenPos.X >= 0 && screenPos.Y >= 0 && screenPos.X < 1920 && screenPos.Y < 1080)
                        {
                            // Check if watered
                            var stateProperty = featureType.GetProperty("state", BindingFlags.Public | BindingFlags.Instance);
                            var state = (int)(stateProperty?.GetValue(feature) ?? 0);
                            
                            if (state == 1) // Watered
                            {
                                Renderer.DrawFilledRect(
                                    new Vector2(screenPos.X - 32, screenPos.Y - 32),
                                    new Vector2(screenPos.X + 32, screenPos.Y + 32),
                                    new Vector4(0, 0, 1, 0.3f)
                                );
                            }
                            
                            // Check crop
                            var cropProperty = featureType.GetProperty("crop", BindingFlags.Public | BindingFlags.Instance);
                            var crop = cropProperty?.GetValue(feature);
                            
                            if (crop != null)
                            {
                                var cropType = crop.GetType();
                                var readyToHarvestProperty = cropType.GetProperty("readyToHarvest", BindingFlags.Public | BindingFlags.Instance);
                                var readyToHarvest = (bool)(readyToHarvestProperty?.GetValue(crop) ?? false);
                                
                                if (readyToHarvest)
                                {
                                    Renderer.DrawRect(
                                        new Vector2(screenPos.X - 32, screenPos.Y - 32),
                                        new Vector2(screenPos.X + 32, screenPos.Y + 32),
                                        new Vector4(0, 1, 0, 1),
                                        3
                                    );
                                }
                            }
                        }
                    }
                }
            }
        }

        public static bool IsNPCESPEnabled() => _npcESP;
        public static void SetNPCESP(bool enabled) => _npcESP = enabled;

        public static bool IsMonsterESPEnabled() => _monsterESP;
        public static void SetMonsterESP(bool enabled) => _monsterESP = enabled;

        public static bool IsForageESPEnabled() => _forageESP;
        public static void SetForageESP(bool enabled) => _forageESP = enabled;

        public static bool IsChestESPEnabled() => _chestESP;
        public static void SetChestESP(bool enabled) => _chestESP = enabled;

        public static bool IsItemESPEnabled() => _itemESP;
        public static void SetItemESP(bool enabled) => _itemESP = enabled;

        public static bool IsTileGridEnabled() => _tileGrid;
        public static void SetTileGrid(bool enabled) => _tileGrid = enabled;

        public static bool IsFarmOverlayEnabled() => _farmOverlay;
        public static void SetFarmOverlay(bool enabled) => _farmOverlay = enabled;

        public static bool IsSecretNoteESPEnabled() => _secretNoteESP;
        public static void SetSecretNoteESP(bool enabled) => _secretNoteESP = enabled;

        private static void DrawSecretNoteESP()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
            if (objects == null) return;

            foreach (var key in objects.Keys)
            {
                var obj = objects[key];
                if (obj == null) continue;

                var objType = obj.GetType();
                var nameProperty = objType.GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
                var name = nameProperty?.GetValue(obj)?.ToString() ?? "";
                
                // Check if it's a secret note (item ID 79 or name contains "Secret Note")
                var parentSheetIndexProperty = objType.GetProperty("ParentSheetIndex", BindingFlags.Public | BindingFlags.Instance);
                var itemId = parentSheetIndexProperty?.GetValue(obj);
                
                if ((itemId != null && itemId.ToString() == "79") || name.Contains("Secret Note"))
                {
                    var tileLocationProperty = objType.GetProperty("TileLocation", BindingFlags.Public | BindingFlags.Instance);
                    var tileLocation = tileLocationProperty?.GetValue(obj);
                    
                    if (tileLocation != null)
                    {
                        var tileX = (int)(tileLocation.GetType().GetProperty("X")?.GetValue(tileLocation) ?? 0);
                        var tileY = (int)(tileLocation.GetType().GetProperty("Y")?.GetValue(tileLocation) ?? 0);
                        var worldPos = CoordinateHelper.CreateXnaVector2(tileX * 64f, tileY * 64f);
                        var screenPos = CoordinateHelper.WorldToScreen(worldPos, gameInstance);
                        
                        if (screenPos.X >= 0 && screenPos.Y >= 0 && screenPos.X < 1920 && screenPos.Y < 1080)
                        {
                            Renderer.DrawText(screenPos, "Secret Note", new Vector4(1, 0.5f, 0, 1));
                            Renderer.DrawCircle(screenPos, 20, new Vector4(1, 0.5f, 0, 1), 16, 2);
                        }
                    }
                }
            }
        }
    }
}

