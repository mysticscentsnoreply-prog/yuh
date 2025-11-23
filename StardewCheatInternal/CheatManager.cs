using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class CheatManager
    {
        private static Assembly? _gameAssembly;
        private static List<CheatEntry> _cheats = new List<CheatEntry>();
        private static bool _initialized = false;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            RegisterAllCheats();
            _initialized = true;
        }

        public static void Start()
        {
            // Initialize all cheat systems
        }

        public static void OnUpdate()
        {
            if (!_initialized)
                return;

            foreach (var cheat in _cheats.Where(c => c.Enabled))
            {
                try
                {
                    cheat.OnUpdate?.Invoke();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Cheat update error: {ex.Message}");
                }
            }

            // Update item cheats (auto-pickup)
            try
            {
                ItemCheats.OnUpdate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ItemCheats update error: {ex.Message}");
            }

            // Update freeze damage (needs to run every frame when enabled)
            try
            {
                if (PlayerCheats.IsFreezeDamageEnabled())
                {
                    PlayerCheats.FreezeDamage();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FreezeDamage update error: {ex.Message}");
            }

            // Update infinite special attack (needs to run every frame when enabled)
            try
            {
                if (CombatCheats.IsInfiniteSpecialAttackEnabled())
                {
                    CombatCheats.InfiniteSpecialAttack();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"InfiniteSpecialAttack update error: {ex.Message}");
            }

            // Update no clip (needs to run every frame when enabled)
            try
            {
                if (PlayerCheats.IsNoClipEnabled())
                {
                    PlayerCheats.NoClip();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"NoClip update error: {ex.Message}");
            }

            // Update fly mode (needs to run every frame when enabled)
            try
            {
                if (PlayerCheats.IsFlyModeEnabled())
                {
                    PlayerCheats.FlyMode();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FlyMode update error: {ex.Message}");
            }

            // Update one-hit kill (needs to run every frame when enabled)
            try
            {
                if (PlayerCheats.IsOneHitKillEnabled())
                {
                    PlayerCheats.OneHitKill();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"OneHitKill update error: {ex.Message}");
            }

            // Update speed boost (needs to run every frame when enabled)
            try
            {
                var speedCheat = GetCheat("speed_boost");
                if (speedCheat != null && speedCheat.Enabled)
                {
                    MovementCheats.SpeedBoost();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SpeedBoost update error: {ex.Message}");
            }

            // Update freeze day (needs to run every frame when enabled)
            try
            {
                var freezeDayCheat = GetCheat("freeze_day");
                if (freezeDayCheat != null && freezeDayCheat.Enabled)
                {
                    WorldCheats.SetTimeFrozen(true);
                    WorldCheats.FreezeDay();
                }
                else
                {
                    WorldCheats.SetTimeFrozen(false);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FreezeDay update error: {ex.Message}");
            }

            // Update toggle monsters (needs to run every frame when enabled)
            try
            {
                var toggleMonstersCheat = GetCheat("toggle_monsters");
                if (toggleMonstersCheat != null && toggleMonstersCheat.Enabled)
                {
                    WorldCheats.SetMonstersEnabled(true); // Enable toggle = disable monsters
                    WorldCheats.ToggleMonsters();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ToggleMonsters update error: {ex.Message}");
            }

            // Update dash boost (needs to run every frame when enabled)
            try
            {
                var dashBoostCheat = GetCheat("dash_boost");
                if (dashBoostCheat != null && dashBoostCheat.Enabled)
                {
                    MovementCheats.DashBoost();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DashBoost update error: {ex.Message}");
            }

            // Update infinite damage (needs to run every frame when enabled)
            try
            {
                var infiniteDamageCheat = GetCheat("infinite_damage");
                if (infiniteDamageCheat != null && infiniteDamageCheat.Enabled)
                {
                    CombatCheats.InfiniteDamage();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"InfiniteDamage update error: {ex.Message}");
            }

            // Update freeze enemies (needs to run every frame when enabled)
            try
            {
                var freezeEnemiesCheat = GetCheat("freeze_enemies");
                if (freezeEnemiesCheat != null && freezeEnemiesCheat.Enabled)
                {
                    CombatCheats.FreezeEnemies();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FreezeEnemies update error: {ex.Message}");
            }

            // Update unlimited sprinkler range (needs to run every frame when enabled)
            try
            {
                var unlimitedSprinklerCheat = GetCheat("unlimited_sprinkler");
                if (unlimitedSprinklerCheat != null && unlimitedSprinklerCheat.Enabled)
                {
                    BuildingCheats.UnlimitedSprinklerRange();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UnlimitedSprinklerRange update error: {ex.Message}");
            }

            // Update place anywhere (needs to run every frame when enabled)
            try
            {
                var placeAnywhereCheat = GetCheat("place_anywhere");
                if (placeAnywhereCheat != null && placeAnywhereCheat.Enabled)
                {
                    BuildingCheats.PlaceAnywhere();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PlaceAnywhere update error: {ex.Message}");
            }
        }

        private static void RegisterAllCheats()
        {
            // Player cheats
            RegisterCheat("unlimited_money", "Unlimited Money", CheatCategory.Player, () => PlayerCheats.UnlimitedMoney());
            RegisterCheat("infinite_energy", "Infinite Energy", CheatCategory.Player, () => PlayerCheats.InfiniteEnergy());
            RegisterCheat("infinite_health", "Infinite Health", CheatCategory.Player, () => PlayerCheats.InfiniteHealth());
            RegisterCheat("max_skills", "Max Skills", CheatCategory.Player, () => PlayerCheats.MaxSkills());
            RegisterCheat("max_luck", "Max Luck", CheatCategory.Player, () => PlayerCheats.MaxLuck());
            RegisterCheat("no_clip", "No Clip", CheatCategory.Player, () => { if (PlayerCheats.IsNoClipEnabled()) PlayerCheats.NoClip(); });
            RegisterCheat("fly_mode", "Fly Mode", CheatCategory.Player, () => { if (PlayerCheats.IsFlyModeEnabled()) PlayerCheats.FlyMode(); });
            RegisterCheat("fast_tool_charge", "Fast Tool Charge", CheatCategory.Player, () => PlayerCheats.FastToolCharge());
            RegisterCheat("god_mode", "God Mode", CheatCategory.Player, () => PlayerCheats.GodMode());
            RegisterCheat("one_hit_kill", "One-Hit Kill", CheatCategory.Player, () => { if (PlayerCheats.IsOneHitKillEnabled()) PlayerCheats.OneHitKill(); });

            // Automation cheats
            RegisterCheat("auto_harvest", "Auto-Harvest Crops", CheatCategory.Automation, () => AutomationCheats.AutoHarvest());
            RegisterCheat("auto_forage", "Auto-Forage Pickup", CheatCategory.Automation, () => AutomationCheats.AutoForage());
            RegisterCheat("auto_pet", "Auto-Pet Animals", CheatCategory.Automation, () => AutomationCheats.AutoPet());
            RegisterCheat("auto_fill_machines", "Auto-Fill Machines", CheatCategory.Automation, () => AutomationCheats.AutoFillMachines());
            RegisterCheat("instant_machine", "Instant Machine Processing", CheatCategory.Automation, () => AutomationCheats.InstantMachineProcessing());
            RegisterCheat("auto_water", "Auto-Water Crops", CheatCategory.Automation, () => AutomationCheats.AutoWater());
            RegisterCheat("infinite_watering", "Infinite Watering Can", CheatCategory.Automation, () => AutomationCheats.InfiniteWateringCan());

            // World cheats
            RegisterCheat("time_control", "Time Control", CheatCategory.World, () => WorldCheats.TimeControl());
            RegisterCheat("freeze_day", "Freeze Day", CheatCategory.World, () => { WorldCheats.SetTimeFrozen(true); WorldCheats.FreezeDay(); });
            RegisterCheat("remove_debris", "Remove Debris", CheatCategory.World, () => WorldCheats.RemoveDebris());
            RegisterCheat("toggle_monsters", "Toggle Monsters", CheatCategory.World, () => { WorldCheats.SetMonstersEnabled(true); WorldCheats.ToggleMonsters(); });

            // Movement cheats
            RegisterCheat("speed_boost", "Speed Boost", CheatCategory.Movement, () => MovementCheats.SpeedBoost());
            RegisterCheat("dash_boost", "Dash Boost", CheatCategory.Movement, () => { if (MovementCheats.IsDashBoostEnabled()) MovementCheats.DashBoost(); });

            // Combat cheats
            RegisterCheat("auto_kill", "Auto-Kill Nearby Enemies", CheatCategory.Combat, () => CombatCheats.AutoKill());
            RegisterCheat("infinite_damage", "Infinite Weapon Damage", CheatCategory.Combat, () => { if (CombatCheats.IsInfiniteDamageEnabled()) CombatCheats.InfiniteDamage(); });
            RegisterCheat("freeze_enemies", "Freeze Enemies", CheatCategory.Combat, () => { if (CombatCheats.IsFreezeEnemiesEnabled()) CombatCheats.FreezeEnemies(); });

            // Building cheats
            RegisterCheat("instant_building", "Instant Building", CheatCategory.Settings, () => { if (BuildingCheats.IsInstantBuildingEnabled()) BuildingCheats.InstantBuilding(); });
            RegisterCheat("place_anywhere", "Place Anywhere Mode", CheatCategory.Settings, () => { if (BuildingCheats.IsPlaceAnywhereEnabled()) BuildingCheats.PlaceAnywhere(); });
            RegisterCheat("no_collision", "No Collision on Objects", CheatCategory.Settings, () => { if (BuildingCheats.IsNoCollisionEnabled()) BuildingCheats.NoCollision(); });
            RegisterCheat("unlimited_sprinkler", "Unlimited Sprinkler Range", CheatCategory.Settings, () => { if (BuildingCheats.IsUnlimitedSprinklerEnabled()) BuildingCheats.UnlimitedSprinklerRange(); });

            // Movement - click to teleport
            RegisterCheat("click_to_teleport", "Click-to-Teleport", CheatCategory.Movement, () => MovementCheats.OnUpdate());
        }

        private static void RegisterCheat(string id, string name, CheatCategory category, Action? onUpdate = null)
        {
            _cheats.Add(new CheatEntry
            {
                Id = id,
                Name = name,
                Category = category,
                Enabled = false,
                OnUpdate = onUpdate
            });
        }

        public static List<CheatEntry> GetCheatsByCategory(CheatCategory category)
        {
            return _cheats.Where(c => c.Category == category).ToList();
        }

        public static CheatEntry? GetCheat(string id)
        {
            return _cheats.FirstOrDefault(c => c.Id == id);
        }

        public static void ToggleCheat(string id)
        {
            var cheat = GetCheat(id);
            if (cheat != null)
                cheat.Enabled = !cheat.Enabled;
        }
    }

    public enum CheatCategory
    {
        Player,
        World,
        NPC,
        Movement,
        Combat,
        Items,
        Visual,
        Automation,
        Settings
    }
}

