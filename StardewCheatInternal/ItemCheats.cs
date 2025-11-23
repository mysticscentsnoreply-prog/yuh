using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class ItemCheats
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;
        private static Type? _farmerType;
        private static bool _infiniteStackEnabled = false;
        private static bool _autoPickupEnabled = false;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
            _farmerType = gameAssembly.GetType("StardewValley.Farmer");
        }

        public static void SpawnItem(string itemName)
        {
            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get player's inventory
            var itemsProperty = _farmerType?.GetProperty("Items", BindingFlags.Public | BindingFlags.Instance);
            var items = itemsProperty?.GetValue(player) as System.Collections.IList;
            if (items == null) return;

            // Create item based on name
            var item = CreateItemByName(itemName);
            if (item != null)
            {
                // Add to inventory
                var addItemMethod = items.GetType().GetMethod("Add", BindingFlags.Public | BindingFlags.Instance);
                if (addItemMethod != null)
                {
                    addItemMethod.Invoke(items, new[] { item });
                }
            }
        }

        private static object? CreateItemByName(string itemName)
        {
            if (string.IsNullOrEmpty(itemName))
                return null;

            // Try to parse as item ID first
            if (int.TryParse(itemName, out int itemId))
            {
                return CreateItemById(itemId);
            }

            // Look up item by name in common items dictionary
            var itemIdMap = GetItemIdMap();
            if (itemIdMap.TryGetValue(itemName.ToLower(), out int id))
            {
                return CreateItemById(id);
            }

            // Try fuzzy search
            foreach (var kvp in itemIdMap)
            {
                if (kvp.Key.Contains(itemName.ToLower()) || itemName.ToLower().Contains(kvp.Key))
                {
                    return CreateItemById(kvp.Value);
                }
            }

            return null;
        }

        private static object? CreateItemById(int itemId)
        {
            if (_gameAssembly == null) return null;

            // Get Object class (most items are objects)
            var objectType = _gameAssembly.GetType("StardewValley.Object");
            if (objectType == null) return null;

            // Try to create using constructor with item ID
            var constructor = objectType.GetConstructor(new[] { typeof(int), typeof(int) });
            if (constructor != null)
            {
                return constructor.Invoke(new object[] { itemId, 1 }); // itemId, stack size
            }

            // Try constructor with just item ID
            constructor = objectType.GetConstructor(new[] { typeof(int) });
            if (constructor != null)
            {
                var item = constructor.Invoke(new object[] { itemId });
                // Set stack size if possible
                var stackProperty = objectType.GetProperty("Stack", BindingFlags.Public | BindingFlags.Instance);
                if (stackProperty != null)
                {
                    stackProperty.SetValue(item, 1);
                }
                return item;
            }

            return null;
        }

        private static Dictionary<string, int>? _itemIdMapCache = null;

        public static Dictionary<string, int> GetItemIdMap()
        {
            if (_itemIdMapCache != null)
                return _itemIdMapCache;

            _itemIdMapCache = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // ========== TOOLS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "axe", 14 }, { "hoe", 15 }, { "watering can", 13 }, { "pickaxe", 17 }, { "scythe", 47 },
                { "copper axe", 14 }, { "steel axe", 14 }, { "gold axe", 14 }, { "iridium axe", 14 },
                { "copper hoe", 15 }, { "steel hoe", 15 }, { "gold hoe", 15 }, { "iridium hoe", 15 },
                { "copper watering can", 13 }, { "steel watering can", 13 }, { "gold watering can", 13 }, { "iridium watering can", 13 },
                { "copper pickaxe", 17 }, { "steel pickaxe", 17 }, { "gold pickaxe", 17 }, { "iridium pickaxe", 17 },
                { "milk pail", 16 }, { "shears", 18 }, { "pan", 12 }, { "fishing rod", 1 }, { "bamboo pole", 1 },
                { "fiberglass rod", 1 }, { "iridium rod", 1 }, { "trash can", 1 }, { "copper pan", 12 }
            });

            // ========== CROPS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "parsnip", 24 }, { "cauliflower", 190 }, { "potato", 192 }, { "kale", 262 },
                { "tomato", 256 }, { "blueberry", 258 }, { "pepper", 260 }, { "corn", 270 },
                { "eggplant", 272 }, { "artichoke", 274 }, { "pumpkin", 276 }, { "yam", 280 },
                { "cranberries", 282 }, { "beet", 284 }, { "spring onion", 399 }, { "strawberry", 400 },
                { "rhubarb", 252 }, { "green bean", 188 }, { "radish", 264 }, { "red cabbage", 266 },
                { "wheat", 262 }, { "amaranth", 300 }, { "bok choy", 278 }, { "sunflower", 421 },
                { "ancient fruit", 454 }, { "cactus fruit", 90 }, { "coffee bean", 433 }, { "garlic", 248 },
                { "ginger", 829 }, { "taro root", 831 }, { "pineapple", 832 }, { "banana", 91 },
                { "mango", 834 }, { "qi fruit", 889 }
            });

            // ========== SEEDS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "parsnip seed", 472 }, { "cauliflower seed", 474 }, { "potato seed", 475 }, { "kale seed", 477 },
                { "tomato seed", 480 }, { "blueberry seed", 481 }, { "pepper seed", 498 }, { "corn seed", 487 },
                { "eggplant seed", 488 }, { "artichoke seed", 489 }, { "pumpkin seed", 490 }, { "yam seed", 492 },
                { "cranberry seed", 493 }, { "beet seed", 494 }, { "strawberry seed", 745 }, { "rhubarb seed", 476 },
                { "green bean seed", 473 }, { "radish seed", 485 }, { "red cabbage seed", 485 }, { "wheat seed", 483 },
                { "amaranth seed", 299 }, { "bok choy seed", 491 }, { "sunflower seed", 431 }, { "ancient seed", 499 },
                { "coffee bean", 433 }, { "garlic seed", 476 }, { "ginger seed", 829 }, { "taro root seed", 831 },
                { "pineapple seed", 832 }, { "banana seed", 91 }, { "mango seed", 834 }, { "qi fruit seed", 889 },
                { "mixed seeds", 770 }, { "grass starter", 297 }, { "fiber seeds", 771 }
            });

            // ========== FORAGE ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "wild horseradish", 16 }, { "daffodil", 18 }, { "leek", 20 }, { "dandelion", 22 },
                { "spring onion", 399 }, { "salmonberry", 296 }, { "blackberry", 410 }, { "spice berry", 396 },
                { "grape", 398 }, { "sweet pea", 402 }, { "common mushroom", 404 }, { "wild plum", 406 },
                { "hazelnut", 408 }, { "winter root", 412 }, { "crystal fruit", 414 }, { "snow yam", 416 },
                { "crocus", 418 }, { "holly", 283 }, { "coconut", 88 }, { "cactus fruit", 90 },
                { "cave carrot", 78 }, { "red mushroom", 420 }, { "purple mushroom", 422 }, { "magma cap", 833 }
            });

            // ========== MINERALS & GEMS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "quartz", 80 }, { "earth crystal", 86 }, { "frozen tear", 84 }, { "fire quartz", 82 },
                { "amethyst", 66 }, { "topaz", 68 }, { "aquamarine", 62 }, { "jade", 70 },
                { "emerald", 60 }, { "ruby", 64 }, { "diamond", 72 }, { "prismatic shard", 74 },
                { "geode", 535 }, { "frozen geode", 536 }, { "magma geode", 537 }, { "omni geode", 749 },
                { "copper ore", 378 }, { "iron ore", 380 }, { "gold ore", 384 }, { "iridium ore", 386 },
                { "refined quartz", 338 }, { "coal", 382 }, { "stone", 390 }, { "clay", 330 }
            });

            // ========== RESOURCES ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "wood", 388 }, { "hardwood", 709 }, { "sap", 92 }, { "pine tar", 726 },
                { "oak resin", 725 }, { "maple syrup", 724 }, { "truffle oil", 432 }, { "slime", 766 },
                { "bat wing", 767 }, { "solar essence", 768 }, { "void essence", 769 }, { "fiber", 771 },
                { "bug meat", 684 }, { "bone fragment", 881 }, { "cinder shard", 848 }, { "radioactive ore", 909 },
                { "radioactive bar", 910 }
            });

            // ========== FOOD & COOKING ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "bread", 216 }, { "tortilla", 229 }, { "hashbrowns", 210 }, { "pancakes", 211 },
                { "salmon dinner", 212 }, { "fish taco", 213 }, { "crispy bass", 214 }, { "spice eel", 253 },
                { "sashimi", 227 }, { "maki roll", 228 }, { "fried eel", 230 }, { "spicy eel", 226 },
                { "sushi", 242 }, { "fried calamari", 225 }, { "strange bun", 203 }, { "lucky lunch", 204 },
                { "fried mushroom", 205 }, { "pizza", 206 }, { "bean hotpot", 207 }, { "glazed yams", 208 },
                { "cookies", 223 }, { "spice berry", 396 }, { "salmonberry", 296 }, { "blackberry", 410 },
                { "coconut", 88 }, { "cactus fruit", 90 }, { "cave carrot", 78 }, { "maple bar", 731 },
                { "ginger ale", 219 }, { "banana pudding", 244 }, { "mango sticky rice", 826 }, { "piña colada", 220 },
                { "tropical curry", 221 }, { "squid ink ravioli", 724 }, { "complete breakfast", 201 }, { "farmer's lunch", 240 },
                { "survival burger", 233 }, { "dish o' the sea", 242 }, { "miner's treat", 243 }, { "roots platter", 244 },
                { "triple shot espresso", 253 }, { "oil of garlic", 773 }, { "life elixir", 773 }, { "energy tonic", 349 },
                { "muscle remedy", 351 }, { "magic rock candy", 909 }
            });

            // ========== ARTISAN GOODS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "mayonnaise", 306 }, { "duck mayonnaise", 307 }, { "void mayonnaise", 308 }, { "truffle oil", 432 },
                { "cheese", 424 }, { "goat cheese", 426 }, { "cloth", 428 }, { "honey", 340 },
                { "wild honey", 340 }, { "jelly", 344 }, { "pickles", 342 }, { "wine", 348 },
                { "juice", 350 }, { "pale ale", 303 }, { "beer", 346 }, { "mead", 459 },
                { "coffee", 395 }, { "green tea", 395 }, { "oil", 247 }, { "vinegar", 419 },
                { "roe", 812 }, { "aged roe", 447 }, { "squid ink", 397 }, { "caviar", 445 }
            });

            // ========== FISH ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "bream", 132 }, { "bass", 136 }, { "carp", 142 }, { "catfish", 143 },
                { "chub", 129 }, { "dorado", 145 }, { "eel", 148 }, { "flounder", 150 },
                { "ghostfish", 156 }, { "halibut", 159 }, { "herring", 147 }, { "ice pip", 161 },
                { "largemouth bass", 136 }, { "lava eel", 162 }, { "lingcod", 163 }, { "lionfish", 837 },
                { "midnight carp", 269 }, { "octopus", 149 }, { "perch", 141 }, { "pike", 144 },
                { "pufferfish", 128 }, { "rainbow trout", 138 }, { "red mullet", 146 }, { "red snapper", 150 },
                { "salmon", 139 }, { "sandfish", 164 }, { "sardine", 131 }, { "scorpion carp", 165 },
                { "sea cucumber", 154 }, { "shad", 706 }, { "slimejack", 796 }, { "smallmouth bass", 137 },
                { "snail", 721 }, { "squid", 151 }, { "stingray", 836 }, { "stonefish", 158 },
                { "sunfish", 145 }, { "super cucumber", 155 }, { "tiger trout", 699 }, { "tilapia", 701 },
                { "tuna", 130 }, { "void salmon", 795 }, { "walleye", 140 }, { "white algae", 157 },
                { "albacore", 705 }, { "anchovy", 129 }, { "angler", 160 }, { "blobfish", 800 },
                { "blue discus", 838 }, { "bomb fish", 799 }, { "crimsonfish", 159 }, { "glacierfish", 775 },
                { "legend", 163 }, { "mutant carp", 682 }, { "radioactive bass", 909 }
            });

            // ========== WEAPONS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "rusty sword", 1 }, { "steel smallsword", 2 }, { "cutlass", 3 }, { "iron edge", 4 },
                { "bone sword", 5 }, { "steel falchion", 6 }, { "pirates sword", 7 }, { "cutlass", 8 },
                { "iron edge", 9 }, { "tempered broadsword", 10 }, { "claymore", 11 }, { "obsidian edge", 12 },
                { "lava katana", 13 }, { "galaxy sword", 4 }, { "galaxy hammer", 14 }, { "galaxy dagger", 4 },
                { "dragontooth cutlass", 4 }, { "dragontooth club", 4 }, { "dragontooth shiv", 4 },
                { "insect head", 4 }, { "neptunes glaive", 4 }, { "forest sword", 4 }, { "elf blade", 4 },
                { "dark sword", 4 }, { "holy blade", 4 }, { "slammer", 4 }, { "lead rod", 4 },
                { "wood club", 4 }, { "wood mallet", 4 }, { "slingshot", 32 }, { "master slingshot", 33 },
                { "galaxy slingshot", 34 }
            });

            // ========== RINGS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "small glow ring", 516 }, { "glow ring", 517 }, { "small magnet ring", 518 }, { "magnet ring", 519 },
                { "soul glow ring", 520 }, { "iridium band", 521 }, { "warrior ring", 522 }, { "vampire ring", 523 },
                { "savage ring", 524 }, { "protection ring", 525 }, { "ring of yoba", 526 }, { "sturdy ring", 527 },
                { "thorns ring", 528 }, { "burglar's ring", 529 }, { "lucky ring", 859 }, { "jade ring", 529 },
                { "topaz ring", 529 }, { "aquamarine ring", 529 }, { "ruby ring", 529 }, { "amethyst ring", 529 },
                { "emerald ring", 529 }, { "diamond ring", 529 }
            });

            // ========== BOOTS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "leather boots", 504 }, { "rubber boots", 505 }, { "work boots", 506 }, { "combat boots", 507 },
                { "tundra boots", 508 }, { "thermal boots", 509 }, { "dark boots", 510 }, { "firewalker boots", 511 },
                { "genie shoes", 512 }, { "space boots", 513 }, { "cowboy boots", 514 }, { "explorer's hat", 515 },
                { "cinderclown shoes", 850 }, { "mermaid boots", 851 }, { "dragonscale boots", 852 }, { "crystal shoes", 853 }
            });

            // ========== HATS ==========
            // Note: Hats use negative IDs in Stardew Valley, but for spawning we use Object constructor
            // Most hats cannot be spawned as Objects - they require special handling
            // Including common ones that might work:
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "bowler hat", -20 }, { "cowboy hat", -21 }, { "top hat", -22 }, { "sombrero", -23 },
                { "straw hat", -24 }, { "official cap", -25 }, { "blue bonnet", -26 }, { "plum chapeau", -27 },
                { "sailor's cap", -28 }, { "good ol' cap", -29 }, { "fedora", -30 }, { "cool cap", -31 },
                { "lucky bow", -32 }, { "polka bow", -33 }, { "gnome's cap", -34 }, { "eye patch", -35 },
                { "sailor hat", -36 }, { "deluxe pirate hat", -37 }, { "archer's cap", -38 }, { "tropiclip", -39 },
                { "butterfly bow", -40 }, { "hunter's cap", -41 }, { "trucker hat", -42 }, { "deluxe cowboy hat", -43 },
                { "polymorphic hat", -44 }, { "totem mask", -45 }, { "living hat", -46 }, { "emilys magic hat", -47 },
                { "mushroom cap", -48 }, { "dinosaur hat", -49 }, { "qi mask", -50 }, { "crown", -51 },
                { "bridal veil", -52 }, { "beanie", -53 }, { "cat ears", -54 }, { "mouse ears", -55 },
                { "raccoon hat", -56 }, { "tiger hat", -57 }, { "blue cowboy hat", -58 }, { "red cowboy hat", -59 },
                { "cone hat", -60 }, { "magic cowboy hat", -61 }, { "pirate hat", -62 }, { "flat-topped hat", -63 },
                { "elegant turban", -64 }, { "white turban", -65 }, { "garbage hat", -66 }
            });

            // ========== ARTIFACTS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "ancient seed", 499 }, { "ancient doll", 103 }, { "elvish jewelry", 104 }, { "chicken statue", 105 },
                { "prehistoric tool", 106 }, { "dried starfish", 107 }, { "anchor", 108 }, { "glass shards", 109 },
                { "bone flute", 110 }, { "prehistoric handaxe", 111 }, { "dwarvish helm", 112 }, { "dwarf gadget", 113 },
                { "ancient drum", 114 }, { "golden mask", 115 }, { "golden relic", 116 }, { "strange doll", 126 },
                { "strange doll", 127 }, { "prehistoric scapula", 117 }, { "prehistoric tibia", 118 }, { "prehistoric skull", 119 },
                { "skeletal hand", 120 }, { "prehistoric rib", 121 }, { "prehistoric vertebrae", 122 }, { "skeletal tail", 123 },
                { "nautilus fossil", 124 }, { "amphibian fossil", 125 }, { "palm fossil", 826 }, { "trilobite", 827 }
            });

            // ========== SPECIAL ITEMS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "strange bun", 203 }, { "magic rock candy", 909 }, { "stardrop", 434 }, { "legend", 163 },
                { "crimsonfish", 159 }, { "angler", 160 }, { "legend ii", 163 }, { "mutant carp", 682 },
                { "glacierfish", 775 }, { "son of crimsonfish", 159 }, { "ms. angler", 160 }, { "legend ii", 163 },
                { "radioactive carp", 682 }, { "glacierfish jr.", 775 }, { "qi bean", 890 }, { "radioactive bar", 910 },
                { "qi fruit", 889 }, { "golden walnut", 73 }, { "golden coconut", 791 }, { "cinder shard", 848 },
                { "dragon tooth", 848 }, { "cinder shard", 848 }, { "radioactive ore", 909 }, { "radioactive bar", 910 },
                { "magic bait", 908 }, { "deluxe bait", 909 }, { "wild bait", 774 }, { "bait", 685 },
                { "spinner", 686 }, { "dressed spinner", 687 }, { "trap bobber", 694 }, { "cork bobber", 695 },
                { "lead bobber", 691 }, { "treasure hunter", 693 }, { "barbed hook", 691 }, { "curiosity lure", 687 }
            });

            // ========== FERTILIZER ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "basic fertilizer", 368 }, { "quality fertilizer", 369 }, { "basic retaining soil", 370 },
                { "quality retaining soil", 371 }, { "speed-gro", 465 }, { "deluxe speed-gro", 466 },
                { "hyper speed-gro", 918 }, { "tree fertilizer", 805 }, { "deluxe fertilizer", 919 },
                { "deluxe retaining soil", 920 }
            });

            // ========== MACHINES ==========
            // Note: Machines are placed objects, not inventory items
            // These IDs may require special handling for placement
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "keg", 12 }, { "preserves jar", 13 }, { "cheese press", 16 }, { "loom", 17 },
                { "oil maker", 19 }, { "recycling machine", 20 }, { "furnace", 13 }, { "crystalarium", 21 },
                { "mayonnaise machine", 24 }, { "seed maker", 25 }, { "lightning rod", 9 }, { "worm bin", 25 },
                { "bee house", 10 }, { "solar panel", 989 }, { "heavy tapper", 264 }, { "wood chipper", 271 },
                { "charcoal kiln", 114 }, { "slime egg-press", 158 }, { "tapper", 105 }, { "heater", 15 },
                { "incubator", 101 }, { "hay hopper", 178 }, { "auto-grabber", 165 }, { "auto-petter", 165 },
                { "hopper", 256 }, { "geode crusher", 182 }, { "coffee maker", 15 }, { "deconstructor", 19 },
                { "bone mill", 90 }, { "fairy dust", 872 }, { "mini-obelisk", 238 }, { "mini shipping bin", 238 },
                { "scarecrow", 8 }, { "deluxe scarecrow", 8 }
            });

            // ========== FURNITURE ==========
            // Note: Furniture uses negative IDs and requires special handling
            // Most furniture cannot be spawned as Objects - they require Furniture class
            // Including some common furniture items (may require special handling):
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "chair", -1000 }, { "bench", -1001 }, { "couch", -1002 }, { "armchair", -1003 },
                { "dining chair", -1004 }, { "country chair", -1005 }, { "breakfast nook", -1006 }, { "divan", -1007 },
                { "wooden chair", -1008 }, { "stool", -1009 }, { "log section", -1010 }, { "log bench", -1011 },
                { "rustic plank", -1012 }, { "leather sofa", -1013 }, { "mahogany table", -1014 }, { "modern table", -1015 },
                { "dining table", -1016 }, { "mahogany dining table", -1017 }, { "breakfast table", -1018 }, { "modern dining table", -1019 },
                { "mahogany end table", -1020 }, { "end table", -1021 }, { "coffee table", -1022 }, { "modern end table", -1023 },
                { "wooden end table", -1024 }, { "tea table", -1025 }, { "winter end table", -1026 }, { "country table", -1027 }
            });

            // ========== ANIMAL PRODUCTS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "egg", 176 }, { "large egg", 174 }, { "brown egg", 180 }, { "large brown egg", 182 },
                { "duck egg", 442 }, { "void egg", 305 }, { "golden egg", 928 }, { "dinosaur egg", 107 },
                { "milk", 184 }, { "large milk", 186 }, { "goat milk", 436 }, { "large goat milk", 438 },
                { "wool", 440 }, { "duck feather", 444 }, { "rabbit's foot", 446 }, { "truffle", 430 }
            });

            // ========== QUEST & SPECIAL ITEMS ==========
            AddItems(_itemIdMapCache, new Dictionary<string, int>
            {
                { "rare seed", 499 }, { "sweet gem berry", 417 }, { "stardrop", 434 }, { "golden walnut", 73 },
                { "golden coconut", 791 }, { "qi bean", 890 }, { "qi fruit", 889 }, { "magic rock candy", 909 },
                { "return scepter", 2 }, { "golden scythe", 47 }, { "key to the town", 1 }
            });

            return _itemIdMapCache;
        }

        private static void AddItems(Dictionary<string, int> target, Dictionary<string, int> source)
        {
            foreach (var kvp in source)
            {
                if (!target.ContainsKey(kvp.Key))
                {
                    target[kvp.Key] = kvp.Value;
                }
            }
        }

        public static List<string> GetItemList(string? filter = null)
        {
            var itemMap = GetItemIdMap();
            var items = itemMap.Keys.ToList();
            
            if (!string.IsNullOrEmpty(filter))
            {
                items = items.Where(i => i.Contains(filter.ToLower())).ToList();
            }
            
            return items.OrderBy(i => i).ToList();
        }

        public static bool IsInfiniteStackEnabled()
        {
            return _infiniteStackEnabled;
        }

        public static void SetInfiniteStack(bool enabled)
        {
            _infiniteStackEnabled = enabled;
            
            if (enabled)
            {
                var gameInstance = HookManager.GetGameInstance();
                if (gameInstance == null) return;

                var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
                var player = playerProperty?.GetValue(gameInstance);
                if (player == null) return;

                var itemsProperty = _farmerType?.GetProperty("Items", BindingFlags.Public | BindingFlags.Instance);
                var items = itemsProperty?.GetValue(player) as System.Collections.IList;
                if (items == null) return;

                // Set all items to max stack
                foreach (var item in items)
                {
                    if (item == null) continue;
                    var stackProperty = item.GetType().GetProperty("Stack", BindingFlags.Public | BindingFlags.Instance);
                    var maxStackProperty = item.GetType().GetProperty("maximumStackSize", BindingFlags.Public | BindingFlags.Instance);
                    
                    if (stackProperty != null && maxStackProperty != null)
                    {
                        var maxStack = maxStackProperty.GetValue(item);
                        stackProperty.SetValue(item, maxStack);
                    }
                }
            }
        }

        public static bool IsAutoPickupEnabled()
        {
            return _autoPickupEnabled;
        }

        public static void SetAutoPickup(bool enabled)
        {
            _autoPickupEnabled = enabled;
        }

        public static void OnUpdate()
        {
            if (!_autoPickupEnabled) return;

            var gameInstance = HookManager.GetGameInstance();
            if (gameInstance == null) return;

            var currentLocationProperty = _game1Type?.GetProperty("currentLocation", BindingFlags.Public | BindingFlags.Instance);
            var currentLocation = currentLocationProperty?.GetValue(gameInstance);
            if (currentLocation == null) return;

            var playerProperty = _game1Type?.GetProperty("player", BindingFlags.Public | BindingFlags.Instance);
            var player = playerProperty?.GetValue(gameInstance);
            if (player == null) return;

            // Get debris/items on the ground
            var debrisField = currentLocation.GetType().GetField("debris", BindingFlags.Public | BindingFlags.Instance);
            var debris = debrisField?.GetValue(currentLocation) as System.Collections.IList;
            if (debris == null) return;

            // Get player position
            var playerPositionProperty = _farmerType?.GetProperty("Position", BindingFlags.Public | BindingFlags.Instance);
            var playerPosition = playerPositionProperty?.GetValue(player);
            if (playerPosition == null) return;

            // Auto-pickup items within range
            var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
            var xProperty = vector2Type?.GetProperty("X", BindingFlags.Public | BindingFlags.Instance);
            var yProperty = vector2Type?.GetProperty("Y", BindingFlags.Public | BindingFlags.Instance);
            
            if (xProperty == null || yProperty == null) return;

            var playerX = (float)(xProperty.GetValue(playerPosition) ?? 0f);
            var playerY = (float)(yProperty.GetValue(playerPosition) ?? 0f);

            var itemsToRemove = new List<object>();
            foreach (var debrisItem in debris)
            {
                if (debrisItem == null) continue;
                
                var debrisType = debrisItem.GetType();
                var debrisPositionProperty = debrisType.GetProperty("chunks", BindingFlags.Public | BindingFlags.Instance);
                if (debrisPositionProperty == null) continue;

                // Check distance and auto-pickup
                var pickupMethod = debrisType.GetMethod("collect", BindingFlags.Public | BindingFlags.Instance);
                if (pickupMethod != null)
                {
                    try
                    {
                        pickupMethod.Invoke(debrisItem, new[] { player, currentLocation });
                        itemsToRemove.Add(debrisItem);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Auto-pickup error: {ex.Message}");
                    }
                }
            }

            // Remove collected items
            foreach (var item in itemsToRemove)
            {
                debris.Remove(item);
            }
        }
    }
}

