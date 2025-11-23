using System;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class NPCCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static Type? _farmerType;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
            _farmerType = gameAssembly.GetType("StardewValley.Farmer");
        }

        public static void MaxAllRelationships()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get friendship data
            var friendshipDataProperty = _farmerType?.GetProperty("friendshipData", BindingFlags.Public | BindingFlags.Instance);
            var friendshipData = friendshipDataProperty?.GetValue(player);
            if (friendshipData == null) return;

            // Set all friendships to max (10 hearts = 2749 points)
            var friendshipDataType = friendshipData.GetType();
            if (friendshipData is System.Collections.IDictionary friendshipDict)
            {
                foreach (var key in friendshipDict.Keys)
                {
                    var friendship = friendshipDict[key];
                    if (friendship == null) continue;

                    var pointsProperty = friendship.GetType().GetProperty("Points", BindingFlags.Public | BindingFlags.Instance);
                    if (pointsProperty != null)
                    {
                        pointsProperty.SetValue(friendship, 2749);
                    }
                }
            }
        }

        public static void FreezeAllNPCs()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            // Freeze all NPCs (non-monsters)
            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                
                var isMonsterProperty = characterType.GetProperty("IsMonster", BindingFlags.Public | BindingFlags.Instance);
                if (isMonsterProperty?.GetValue(character) as bool? != true)
                {
                    var canMoveProperty = characterType.GetProperty("CanMove", BindingFlags.Public | BindingFlags.Instance);
                    if (canMoveProperty != null)
                    {
                        canMoveProperty.SetValue(character, false);
                    }
                }
            }
        }

        public static void MaxPetHearts()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get pet friendship
            var petFriendshipProperty = _farmerType?.GetProperty("petFriendship", BindingFlags.Public | BindingFlags.Instance);
            if (petFriendshipProperty != null)
            {
                petFriendshipProperty.SetValue(player, 1000); // Max pet friendship
            }
        }

        public static void TeleportNPCToPlayer(string npcName)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            // Get player position
            var playerPositionProperty = _farmerType?.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
            var playerPosition = playerPositionProperty?.GetValue(player);
            if (playerPosition == null) return;

            // Find NPC and teleport to player
            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                
                var nameProperty = characterType.GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
                var name = nameProperty?.GetValue(character)?.ToString();
                
                if (name != null && name.Equals(npcName, StringComparison.OrdinalIgnoreCase))
                {
                    var positionProperty = characterType.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
                    if (positionProperty != null)
                    {
                        positionProperty.SetValue(character, playerPosition);
                    }
                    break;
                }
            }
        }

        public static void ForceGiftReaction(string npcName, string reaction)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get friendship data
            var friendshipDataProperty = _farmerType?.GetProperty("friendshipData", BindingFlags.Public | BindingFlags.Instance);
            var friendshipData = friendshipDataProperty?.GetValue(player);
            if (friendshipData == null) return;

            if (friendshipData is System.Collections.IDictionary friendshipDict && friendshipDict.Contains(npcName))
            {
                var friendship = friendshipDict[npcName];
                if (friendship == null) return;

                // Set gift reaction
                var giftsThisWeekProperty = friendship.GetType().GetProperty("GiftsThisWeek", BindingFlags.Public | BindingFlags.Instance);
                var giftsTodayProperty = friendship.GetType().GetProperty("GiftsToday", BindingFlags.Public | BindingFlags.Instance);
                
                if (giftsThisWeekProperty != null) giftsThisWeekProperty.SetValue(friendship, 0);
                if (giftsTodayProperty != null) giftsTodayProperty.SetValue(friendship, 0);

                // Modify points based on reaction
                var pointsProperty = friendship.GetType().GetProperty("Points", BindingFlags.Public | BindingFlags.Instance);
                if (pointsProperty != null)
                {
                    var currentPoints = (int)(pointsProperty.GetValue(friendship) ?? 0);
                    var adjustment = reaction.ToLower() switch
                    {
                        "love" => 80,
                        "like" => 45,
                        "neutral" => 20,
                        "hate" => -20,
                        _ => 0
                    };
                    pointsProperty.SetValue(friendship, Math.Max(0, currentPoints + adjustment));
                }
            }
        }

        public static void TriggerHeartEvent(string npcName, int heartLevel)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            // Heart events are typically triggered by reaching certain friendship thresholds
            // We can set the friendship to the required level
            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            var friendshipDataProperty = _farmerType?.GetProperty("friendshipData", BindingFlags.Public | BindingFlags.Instance);
            var friendshipData = friendshipDataProperty?.GetValue(player);
            if (friendshipData == null) return;

            if (friendshipData is System.Collections.IDictionary friendshipDict && friendshipDict.Contains(npcName))
            {
                var friendship = friendshipDict[npcName];
                if (friendship == null) return;

                // Set points to trigger heart event (250 points per heart)
                var pointsProperty = friendship.GetType().GetProperty("Points", BindingFlags.Public | BindingFlags.Instance);
                if (pointsProperty != null)
                {
                    pointsProperty.SetValue(friendship, heartLevel * 250);
                }
            }
        }

        public static void MarriageBypass()
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Set all marriage candidates to max hearts and available
            MaxAllRelationships();
            
            // Remove marriage restrictions
            var friendshipDataProperty = _farmerType?.GetProperty("friendshipData", BindingFlags.Public | BindingFlags.Instance);
            var friendshipData = friendshipDataProperty?.GetValue(player);
            if (friendshipData is System.Collections.IDictionary friendshipDict)
            {
                foreach (var key in friendshipDict.Keys)
                {
                    var friendship = friendshipDict[key];
                    if (friendship == null) continue;

                    // Set to max hearts (10 hearts = 2749 points)
                    var pointsProperty = friendship.GetType().GetProperty("Points", BindingFlags.Public | BindingFlags.Instance);
                    if (pointsProperty != null)
                    {
                        pointsProperty.SetValue(friendship, 2749);
                    }
                }
            }
        }

        public static void ChangePetAppearance(string appearanceType)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var charactersField = currentLocation.GetType().GetField("characters", BindingFlags.Public | BindingFlags.Instance);
            var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
            if (characters == null) return;

            // Find pet
            foreach (var character in characters)
            {
                if (character == null) continue;
                var characterType = character.GetType();
                
                if (characterType.Name.Contains("Pet") || characterType.Name.Contains("Dog") || characterType.Name.Contains("Cat"))
                {
                    // Try to change pet appearance
                    var whichBreedProperty = characterType.GetProperty("whichBreed", BindingFlags.Public | BindingFlags.Instance);
                    if (whichBreedProperty != null && int.TryParse(appearanceType, out int breed))
                    {
                        whichBreedProperty.SetValue(character, breed);
                    }
                    break;
                }
            }
        }
    }
}

