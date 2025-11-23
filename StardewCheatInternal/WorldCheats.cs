using System;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class WorldCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static bool _timeFrozen = false;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
        }

        public static void TimeControl()
        {
            // Time control is handled in FreezeDay
        }

        public static bool IsTimeFrozen() => _timeFrozen;
        public static void SetTimeFrozen(bool frozen)
        {
            _timeFrozen = frozen;
            if (frozen)
            {
                FreezeDay();
            }
        }

        public static void FreezeDay()
        {
            if (!_timeFrozen) return;
            
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            // Prevent time from advancing by resetting it to current value
            var timeOfDayProperty = _game1Type?.GetProperty("timeOfDay", BindingFlags.Public | BindingFlags.Static);
            if (timeOfDayProperty != null)
            {
                var currentTime = (int)timeOfDayProperty.GetValue(null);
                timeOfDayProperty.SetValue(null, currentTime);
            }
        }

        public static int GetCurrentSeason()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return 0;

            var currentSeasonProperty = _game1Type?.GetProperty("currentSeason", BindingFlags.Public | BindingFlags.Static);
            if (currentSeasonProperty != null)
            {
                var season = currentSeasonProperty.GetValue(null)?.ToString();
                return season switch
                {
                    "spring" => 0,
                    "summer" => 1,
                    "fall" => 2,
                    "winter" => 3,
                    _ => 0
                };
            }
            return 0;
        }

        public static void SetSeason(int season)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentSeasonProperty = _game1Type?.GetProperty("currentSeason", BindingFlags.Public | BindingFlags.Static);
            if (currentSeasonProperty != null)
            {
                string[] seasons = { "spring", "summer", "fall", "winter" };
                if (season >= 0 && season < seasons.Length)
                {
                    currentSeasonProperty.SetValue(null, seasons[season]);
                }
            }
        }

        public static int GetCurrentWeather()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return 0;

            var isRainingProperty = _game1Type?.GetProperty("isRaining", BindingFlags.Public | BindingFlags.Static);
            var isLightningProperty = _game1Type?.GetProperty("isLightning", BindingFlags.Public | BindingFlags.Static);
            var isSnowingProperty = _game1Type?.GetProperty("isSnowing", BindingFlags.Public | BindingFlags.Static);

            if (isLightningProperty?.GetValue(null) as bool? == true) return 2; // Stormy
            if (isRainingProperty?.GetValue(null) as bool? == true) return 1; // Rainy
            if (isSnowingProperty?.GetValue(null) as bool? == true) return 3; // Snowy
            return 0; // Sunny
        }

        public static void SetWeather(int weather)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var isRainingProperty = _game1Type?.GetProperty("isRaining", BindingFlags.Public | BindingFlags.Static);
            var isLightningProperty = _game1Type?.GetProperty("isLightning", BindingFlags.Public | BindingFlags.Static);
            var isSnowingProperty = _game1Type?.GetProperty("isSnowing", BindingFlags.Public | BindingFlags.Static);

            if (isRainingProperty != null) isRainingProperty.SetValue(null, weather == 1 || weather == 2);
            if (isLightningProperty != null) isLightningProperty.SetValue(null, weather == 2);
            if (isSnowingProperty != null) isSnowingProperty.SetValue(null, weather == 3);
        }

        public static int GetCurrentHour()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return 6;

            var timeOfDayProperty = _game1Type?.GetProperty("timeOfDay", BindingFlags.Public | BindingFlags.Static);
            if (timeOfDayProperty != null)
            {
                var time = (int)timeOfDayProperty.GetValue(null);
                return time / 100;
            }
            return 6;
        }

        public static int GetCurrentMinute()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return 0;

            var timeOfDayProperty = _game1Type?.GetProperty("timeOfDay", BindingFlags.Public | BindingFlags.Static);
            if (timeOfDayProperty != null)
            {
                var time = (int)timeOfDayProperty.GetValue(null);
                return (time % 100) / 10 * 10;
            }
            return 0;
        }

        public static void SetTime(int hour, int minute)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var timeOfDayProperty = _game1Type?.GetProperty("timeOfDay", BindingFlags.Public | BindingFlags.Static);
            if (timeOfDayProperty != null)
            {
                int time = hour * 100 + (minute / 10) * 10;
                timeOfDayProperty.SetValue(null, time);
            }
        }

        public static void RemoveDebris()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var debrisField = currentLocation.GetType().GetField("debris", BindingFlags.Public | BindingFlags.Instance);
            var debris = debrisField?.GetValue(currentLocation) as System.Collections.IList;
            if (debris != null)
            {
                debris.Clear();
            }
        }

        private static bool _monstersEnabled = true;
        private static bool _monstersToggled = false;

        public static void ToggleMonsters()
        {
            if (!_monstersToggled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            // Remove or disable monsters based on state
            var toRemove = new System.Collections.Generic.List<object>();
            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                
                var isMonsterProperty = characterType.GetProperty("IsMonster", BindingFlags.Public | BindingFlags.Instance);
                if (isMonsterProperty?.GetValue(character) as bool? == true)
                {
                    if (!_monstersEnabled)
                    {
                        toRemove.Add(character);
                    }
                }
            }

            foreach (var monster in toRemove)
            {
                characters.Remove(monster);
            }
        }

        public static bool AreMonstersEnabled() => _monstersEnabled;
        public static void SetMonstersEnabled(bool enabled)
        {
            _monstersEnabled = !enabled; // Inverted: enabled=true means disable monsters
            _monstersToggled = true;
            ToggleMonsters();
        }

        public static void SpawnMonster(string monsterName, int x, int y)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Get monster type from assembly
            var monsterType = _gameAssembly?.GetType($"StardewValley.Monsters.{monsterName}");
            if (monsterType == null)
            {
                // Try common monster names
                monsterType = _gameAssembly?.GetType("StardewValley.Monsters.Bug");
            }

            if (monsterType != null)
            {
                var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
                var vector2Constructor = vector2Type?.GetConstructor(new[] { typeof(float), typeof(float) });
                if (vector2Constructor != null)
                {
                    var position = vector2Constructor.Invoke(new object[] { x * 64f, y * 64f });
                    var monsterConstructor = monsterType.GetConstructor(new[] { vector2Type });
                    if (monsterConstructor != null)
                    {
                        var monster = monsterConstructor.Invoke(new[] { position });
                        var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
                        var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
                        characters?.Add(monster);
                    }
                }
            }
        }

        public static void SpawnForage(string forageName, int x, int y)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Get forage item ID
            var itemIdMap = ItemCheats.GetItemIdMap();
            if (itemIdMap.TryGetValue(forageName.ToLower(), out int itemId))
            {
                var objectType = _gameAssembly?.GetType("StardewValley.Object");
                if (objectType != null)
                {
                    var constructor = objectType.GetConstructor(new[] { typeof(int), typeof(int), typeof(bool) });
                    if (constructor != null)
                    {
                        var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
                        var vector2Constructor = vector2Type?.GetConstructor(new[] { typeof(float), typeof(float) });
                        if (vector2Constructor != null)
                        {
                            var tileLocation = vector2Constructor.Invoke(new object[] { (float)x, (float)y });
                            var forageItem = constructor.Invoke(new object[] { itemId, 1, false });
                            
                            var objectsField = currentLocation.GetType().GetField("objects", BindingFlags.Public | BindingFlags.Instance);
                            var objects = objectsField?.GetValue(currentLocation) as System.Collections.IDictionary;
                            if (objects != null)
                            {
                                objects[tileLocation] = forageItem;
                            }
                        }
                    }
                }
            }
        }

        public static void GreenhouseEverywhere()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            // Enable greenhouse behavior on current location
            // This makes all locations behave like greenhouse (crops grow in any season)
            var isGreenhouseProperty = currentLocation.GetType().GetProperty("IsGreenhouse", BindingFlags.Public | BindingFlags.Instance);
            if (isGreenhouseProperty != null)
            {
                isGreenhouseProperty.SetValue(currentLocation, true);
            }
        }

        public static void OverrideFestivals()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            // Disable festivals by setting festival name to null
            var currentFestivalProperty = _game1Type?.GetProperty("festivalName", BindingFlags.Public | BindingFlags.Static);
            if (currentFestivalProperty != null)
            {
                currentFestivalProperty.SetValue(null, null);
            }
        }
    }
}

