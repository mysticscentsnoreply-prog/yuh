using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using ImGuiNET;

namespace StardewCheatInternal
{
    public static class ImGuiController
    {
        private static bool _menuVisible = false;
        private static bool _initialized = false;
        private static Assembly? _gameAssembly;
        private static object? _graphicsDevice;
        private static Vector2 _windowPosition = new Vector2(50, 50);
        private static bool _firstTimeOpen = true;
        
        // NPC tab state
        private static string _npcNameInput = "";
        private static int _selectedNPCIndex = 0;
        private static List<string> _npcList = new List<string>();
        private static int _selectedGiftReaction = 0;
        private static int _heartEventLevel = 0;
        private static string _petAppearanceInput = "";
        
        // Combat tab state
        private static string _monsterSpawnName = "Bug";
        private static int _monsterSpawnX = 10;
        private static int _monsterSpawnY = 10;
        private static bool _infiniteSpecialAttack = false;

        public static void Initialize()
        {
            try
            {
                // Get game assembly for graphics device access
                _gameAssembly = System.Reflection.Assembly.Load("Stardew Valley");
                
                // Try to get GraphicsDevice from Game1
                var game1Type = _gameAssembly?.GetType("StardewValley.Game1");
                if (game1Type != null)
                {
                    var graphicsProperty = game1Type.GetProperty("graphics", 
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    _graphicsDevice = graphicsProperty?.GetValue(null);
                    
                    if (_graphicsDevice != null)
                    {
                        var graphicsDeviceProperty = _graphicsDevice.GetType().GetProperty("GraphicsDevice");
                        _graphicsDevice = graphicsDeviceProperty?.GetValue(_graphicsDevice);
                    }
                }

                // Initialize ImGui context
                ImGui.CreateContext();
                var io = ImGui.GetIO();
                io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;
                io.ConfigFlags |= ImGuiConfigFlags.NavEnableGamepad;

                // Apply glassmorphic theme
                ApplyGlassmorphicTheme();

                _initialized = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ImGui initialization error: {ex.Message}");
                // Continue with basic initialization
                _initialized = true;
            }
        }

        public static void ToggleMenu()
        {
            _menuVisible = !_menuVisible;
        }

        public static void Render()
        {
            if (!_initialized || !_menuVisible)
                return;

            try
            {
                // Glassmorphic window styling
                ImGui.SetNextWindowSizeConstraints(new Vector2(600, 400), new Vector2(1200, 800));
                ImGui.SetNextWindowBgAlpha(0.85f); // Semi-transparent background
                
                // Set window position on first open
                if (_firstTimeOpen)
                {
                    ImGui.SetNextWindowPos(_windowPosition, ImGuiCond.FirstUseEver);
                    _firstTimeOpen = false;
                }
                else
                {
                    // Set position if it was changed by dragging
                    ImGui.SetNextWindowPos(_windowPosition, ImGuiCond.Once);
                }
                
                var windowFlags = ImGuiWindowFlags.AlwaysAutoResize | 
                                ImGuiWindowFlags.NoCollapse |
                                ImGuiWindowFlags.NoScrollbar |
                                ImGuiWindowFlags.NoTitleBar; // We'll draw custom title
                
                if (ImGui.Begin("##CheatMenu", windowFlags))
                {
                    // Custom title bar with glassmorphic effect
                    DrawTitleBar();
                    
                    // Spacing for title bar
                    ImGui.SetCursorPosY(55);
                
                // Tab bar with glassmorphic styling
                ImGui.PushStyleColor(ImGuiCol.Tab, new Vector4(0.2f, 0.3f, 0.5f, 0.6f));
                ImGui.PushStyleColor(ImGuiCol.TabHovered, new Vector4(0.3f, 0.4f, 0.7f, 0.8f));
                ImGui.PushStyleColor(ImGuiCol.TabActive, new Vector4(0.4f, 0.5f, 0.9f, 0.9f));
                
                if (ImGui.BeginTabBar("CheatTabs", ImGuiTabBarFlags.Reusable))
                {
                    RenderPlayerTab();
                    RenderWorldTab();
                    RenderNPCTab();
                    RenderMovementTab();
                    RenderCombatTab();
                    RenderItemsTab();
                    RenderVisualTab();
                    RenderAutomationTab();
                    RenderSettingsTab();
                    
                    ImGui.EndTabBar();
                }
                
                ImGui.PopStyleColor(3);
                
                    // Footer with info
                    ImGui.Separator();
                    ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 10);
                    ImGui.TextColored(new Vector4(0.7f, 0.7f, 0.7f, 0.8f), "Press [INSERT] to toggle menu");
                    
                    ImGui.End();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ImGui render error: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private static void DrawTitleBar()
        {
            try
            {
                var windowPos = ImGui.GetWindowPos();
                var windowSize = ImGui.GetWindowSize();
                var drawList = ImGui.GetWindowDrawList();
                
                // Title bar gradient background - optimized to use gradient rectangle
                var titleBarHeight = 50;
                var titleColor1 = new Vector4(0.2f, 0.4f, 0.8f, 0.9f); // Blue
                var titleColor2 = new Vector4(0.4f, 0.2f, 0.8f, 0.9f); // Purple
                
                // Draw gradient using optimized approach (fewer draw calls)
                // Draw in 5 segments instead of 50 for better performance
                var segmentHeight = titleBarHeight / 5;
                for (int i = 0; i < 5; i++)
                {
                    float t = i / 4.0f;
                    var color = new Vector4(
                        titleColor1.X + (titleColor2.X - titleColor1.X) * t,
                        titleColor1.Y + (titleColor2.Y - titleColor1.Y) * t,
                        titleColor1.Z + (titleColor2.Z - titleColor1.Z) * t,
                        titleColor1.W
                    );
                    var yStart = windowPos.Y + i * segmentHeight;
                    var yEnd = windowPos.Y + (i + 1) * segmentHeight;
                    drawList.AddRectFilled(
                        new Vector2(windowPos.X, yStart),
                        new Vector2(windowPos.X + windowSize.X, yEnd),
                        ImGui.ColorConvertFloat4ToU32(color)
                    );
                }
                
                // Title text with shadow
                var titleText = "🌟 Stardew Valley Cheat Menu";
                var titlePos = new Vector2(windowPos.X + 15, windowPos.Y + 15);
                drawList.AddText(titlePos + new Vector2(1, 1), ImGui.ColorConvertFloat4ToU32(new Vector4(0, 0, 0, 0.5f)), titleText);
                drawList.AddText(titlePos, ImGui.ColorConvertFloat4ToU32(new Vector4(1, 1, 1, 1)), titleText);
                
                // Make title bar draggable
                var titleBarRect = new Vector2(windowPos.X, windowPos.Y);
                var titleBarRectEnd = new Vector2(windowPos.X + windowSize.X, windowPos.Y + titleBarHeight);
                ImGui.SetCursorScreenPos(titleBarRect);
                ImGui.InvisibleButton("##TitleBar", new Vector2(windowSize.X, titleBarHeight));
                if (ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left))
                {
                    var delta = ImGui.GetMouseDragDelta(ImGuiMouseButton.Left);
                    _windowPosition = new Vector2(windowPos.X + delta.X, windowPos.Y + delta.Y);
                    ImGui.ResetMouseDragDelta(ImGuiMouseButton.Left);
                }
                
                // Close button
                var closeButtonPos = new Vector2(windowPos.X + windowSize.X - 35, windowPos.Y + 10);
                var closeButtonSize = new Vector2(30, 30);
                ImGui.SetCursorScreenPos(closeButtonPos);
                if (ImGui.InvisibleButton("##Close", closeButtonSize))
                {
                    _menuVisible = false;
                }
                drawList.AddCircleFilled(
                    closeButtonPos + closeButtonSize / 2,
                    15,
                    ImGui.ColorConvertFloat4ToU32(new Vector4(1, 0.3f, 0.3f, 0.8f))
                );
                drawList.AddText(closeButtonPos + new Vector2(10, 7), ImGui.ColorConvertFloat4ToU32(new Vector4(1, 1, 1, 1)), "×");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Title bar draw error: {ex.Message}");
            }
        }

        private static void ApplyGlassmorphicTheme()
        {
            var style = ImGui.GetStyle();
            var colors = ImGui.GetStyle().Colors;
            
            // Window styling - glassmorphic
            style.WindowRounding = 12.0f;
            style.WindowBorderSize = 1.5f;
            style.WindowPadding = new Vector2(15, 15);
            style.WindowTitleAlign = new Vector2(0.0f, 0.5f);
            
            // Frame styling
            style.FrameRounding = 8.0f;
            style.FramePadding = new Vector2(8, 4);
            style.FrameBorderSize = 1.0f;
            
            // Button styling
            style.ButtonTextAlign = new Vector2(0.5f, 0.5f);
            style.ButtonRounding = 6.0f;
            
            // Item spacing
            style.ItemSpacing = new Vector2(8, 6);
            style.ItemInnerSpacing = new Vector2(6, 4);
            
            // Scrollbar
            style.ScrollbarRounding = 9.0f;
            style.ScrollbarSize = 14.0f;
            
            // Grab/Resize
            style.GrabRounding = 5.0f;
            style.GrabMinSize = 10.0f;
            
            // Tab styling
            style.TabRounding = 8.0f;
            style.TabBorderSize = 1.0f;
            
            // Child window
            style.ChildRounding = 8.0f;
            style.ChildBorderSize = 1.0f;
            
            // Popup
            style.PopupRounding = 8.0f;
            style.PopupBorderSize = 1.0f;
            
            // === Glassmorphic Color Palette ===
            
            // Window background - semi-transparent with blur effect simulation
            colors[(int)ImGuiCol.WindowBg] = new Vector4(0.1f, 0.1f, 0.15f, 0.85f); // Dark blue-gray with transparency
            
            // Title bar
            colors[(int)ImGuiCol.TitleBg] = new Vector4(0.15f, 0.2f, 0.3f, 0.9f);
            colors[(int)ImGuiCol.TitleBgActive] = new Vector4(0.2f, 0.3f, 0.5f, 0.95f);
            colors[(int)ImGuiCol.TitleBgCollapsed] = new Vector4(0.1f, 0.15f, 0.25f, 0.8f);
            
            // Borders - subtle light borders
            colors[(int)ImGuiCol.Border] = new Vector4(0.4f, 0.5f, 0.7f, 0.5f);
            colors[(int)ImGuiCol.BorderShadow] = new Vector4(0.0f, 0.0f, 0.0f, 0.3f);
            
            // Frame background
            colors[(int)ImGuiCol.FrameBg] = new Vector4(0.15f, 0.2f, 0.3f, 0.6f);
            colors[(int)ImGuiCol.FrameBgHovered] = new Vector4(0.2f, 0.3f, 0.4f, 0.7f);
            colors[(int)ImGuiCol.FrameBgActive] = new Vector4(0.25f, 0.35f, 0.5f, 0.8f);
            
            // Buttons - glassmorphic with hover effects
            colors[(int)ImGuiCol.Button] = new Vector4(0.2f, 0.3f, 0.5f, 0.7f);
            colors[(int)ImGuiCol.ButtonHovered] = new Vector4(0.3f, 0.4f, 0.6f, 0.85f);
            colors[(int)ImGuiCol.ButtonActive] = new Vector4(0.4f, 0.5f, 0.7f, 0.9f);
            
            // Header (for collapsible sections)
            colors[(int)ImGuiCol.Header] = new Vector4(0.25f, 0.35f, 0.5f, 0.7f);
            colors[(int)ImGuiCol.HeaderHovered] = new Vector4(0.3f, 0.4f, 0.6f, 0.8f);
            colors[(int)ImGuiCol.HeaderActive] = new Vector4(0.35f, 0.45f, 0.65f, 0.9f);
            
            // Checkbox
            colors[(int)ImGuiCol.CheckMark] = new Vector4(0.4f, 0.7f, 1.0f, 1.0f); // Bright blue checkmark
            
            // Slider
            colors[(int)ImGuiCol.SliderGrab] = new Vector4(0.4f, 0.6f, 0.9f, 1.0f);
            colors[(int)ImGuiCol.SliderGrabActive] = new Vector4(0.5f, 0.7f, 1.0f, 1.0f);
            
            // Text colors
            colors[(int)ImGuiCol.Text] = new Vector4(0.95f, 0.95f, 1.0f, 1.0f); // Almost white
            colors[(int)ImGuiCol.TextDisabled] = new Vector4(0.5f, 0.5f, 0.6f, 1.0f);
            
            // Tab colors
            colors[(int)ImGuiCol.Tab] = new Vector4(0.2f, 0.3f, 0.5f, 0.6f);
            colors[(int)ImGuiCol.TabHovered] = new Vector4(0.3f, 0.4f, 0.7f, 0.8f);
            colors[(int)ImGuiCol.TabActive] = new Vector4(0.4f, 0.5f, 0.9f, 0.9f);
            colors[(int)ImGuiCol.TabUnfocused] = new Vector4(0.15f, 0.2f, 0.4f, 0.5f);
            colors[(int)ImGuiCol.TabUnfocusedActive] = new Vector4(0.25f, 0.35f, 0.6f, 0.7f);
            
            // Scrollbar
            colors[(int)ImGuiCol.ScrollbarBg] = new Vector4(0.1f, 0.1f, 0.15f, 0.5f);
            colors[(int)ImGuiCol.ScrollbarGrab] = new Vector4(0.3f, 0.4f, 0.6f, 0.7f);
            colors[(int)ImGuiCol.ScrollbarGrabHovered] = new Vector4(0.4f, 0.5f, 0.7f, 0.8f);
            colors[(int)ImGuiCol.ScrollbarGrabActive] = new Vector4(0.5f, 0.6f, 0.8f, 0.9f);
            
            // Separator
            colors[(int)ImGuiCol.Separator] = new Vector4(0.4f, 0.5f, 0.7f, 0.4f);
            colors[(int)ImGuiCol.SeparatorHovered] = new Vector4(0.5f, 0.6f, 0.8f, 0.6f);
            colors[(int)ImGuiCol.SeparatorActive] = new Vector4(0.6f, 0.7f, 0.9f, 0.8f);
            
            // Plot lines (for graphs if needed)
            colors[(int)ImGuiCol.PlotLines] = new Vector4(0.4f, 0.7f, 1.0f, 1.0f);
            colors[(int)ImGuiCol.PlotLinesHovered] = new Vector4(0.5f, 0.8f, 1.0f, 1.0f);
            
            // Resize grip
            colors[(int)ImGuiCol.ResizeGrip] = new Vector4(0.3f, 0.4f, 0.6f, 0.5f);
            colors[(int)ImGuiCol.ResizeGripHovered] = new Vector4(0.4f, 0.5f, 0.7f, 0.7f);
            colors[(int)ImGuiCol.ResizeGripActive] = new Vector4(0.5f, 0.6f, 0.8f, 0.9f);
        }

        private static void RenderPlayerTab()
        {
            if (ImGui.BeginTabItem("👤 Player"))
            {
                ImGui.Spacing();
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "Player Modifications");
                ImGui.Separator();
                ImGui.Spacing();
                
                // Group cheats in a child window for better scrolling
                ImGui.BeginChild("PlayerCheats", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                var cheats = CheatManager.GetCheatsByCategory(CheatCategory.Player);
                foreach (var cheat in cheats)
                {
                    bool enabled = cheat.Enabled;
                    var icon = GetCheatIcon(cheat.Id);
                    if (ImGui.Checkbox($"{icon} {cheat.Name}", ref enabled))
                    {
                        cheat.Enabled = enabled;
                        // Handle special cases
                        if (cheat.Id == "no_clip")
                        {
                            PlayerCheats.SetNoClip(enabled);
                        }
                        else if (cheat.Id == "fly_mode")
                        {
                            PlayerCheats.SetFlyMode(enabled);
                        }
                        else if (cheat.Id == "one_hit_kill")
                        {
                            PlayerCheats.SetOneHitKill(enabled);
                        }
                    }
                    if (enabled)
                    {
                        ImGui.SameLine();
                        ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    }
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Freeze damage (not in cheat manager, add directly)
                bool freezeDamage = PlayerCheats.IsFreezeDamageEnabled();
                if (ImGui.Checkbox("❄️ Freeze Damage", ref freezeDamage))
                {
                    PlayerCheats.SetFreezeDamage(freezeDamage);
                }
                if (freezeDamage)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Speed slider with better styling
                var speedCheat = CheatManager.GetCheat("speed_boost");
                if (speedCheat != null)
                {
                    ImGui.TextColored(new Vector4(0.8f, 0.8f, 1.0f, 1.0f), "⚡ Speed Multiplier");
                    float speed = speedCheat.Value != null ? (float)speedCheat.Value : 1.0f;
                    ImGui.PushStyleColor(ImGuiCol.FrameBg, new Vector4(0.2f, 0.3f, 0.5f, 0.6f));
                    ImGui.PushStyleColor(ImGuiCol.FrameBgHovered, new Vector4(0.3f, 0.4f, 0.6f, 0.7f));
                    if (ImGui.SliderFloat("##Speed", ref speed, 0.1f, 10.0f, "%.1fx"))
                    {
                        speedCheat.Value = speed;
                        MovementCheats.SetSpeedMultiplier(speed);
                    }
                    ImGui.PopStyleColor(2);
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.6f, 0.6f, 0.8f, 0.8f), $"({speed:F1}x)");
                }

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static string GetCheatIcon(string cheatId)
        {
            return cheatId switch
            {
                "unlimited_money" => "💰",
                "infinite_energy" => "⚡",
                "infinite_health" => "❤️",
                "max_skills" => "⭐",
                "max_luck" => "🍀",
                "no_clip" => "👻",
                "fly_mode" => "🕊️",
                "fast_tool_charge" => "🔨",
                "god_mode" => "🛡️",
                "one_hit_kill" => "⚔️",
                "auto_harvest" => "🌾",
                "auto_forage" => "🍄",
                "auto_pet" => "🐾",
                "auto_fill_machines" => "⚙️",
                "instant_machine" => "⏱️",
                "auto_water" => "💧",
                "infinite_watering" => "🚰",
                "time_control" => "⏰",
                "freeze_day" => "❄️",
                "remove_debris" => "🧹",
                "toggle_monsters" => "👹",
                "speed_boost" => "🏃",
                "dash_boost" => "💨",
                "auto_kill" => "💀",
                "infinite_damage" => "🗡️",
                "freeze_enemies" => "🧊",
                _ => "•"
            };
        }

        private static void RenderWorldTab()
        {
            if (ImGui.BeginTabItem("🌍 World"))
            {
                ImGui.Spacing();
                ImGui.BeginChild("WorldCheats", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                // World Control Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "🌍 World Control");
                ImGui.Separator();
                ImGui.Spacing();
                
                var cheats = CheatManager.GetCheatsByCategory(CheatCategory.World);
                foreach (var cheat in cheats)
                {
                    bool enabled = cheat.Enabled;
                    var icon = GetCheatIcon(cheat.Id);
                    if (ImGui.Checkbox($"{icon} {cheat.Name}", ref enabled))
                    {
                        cheat.Enabled = enabled;
                    }
                    if (enabled)
                    {
                        ImGui.SameLine();
                        ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    }
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Environment Control Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "🌤️ Environment");
                ImGui.Separator();
                ImGui.Spacing();

                // Season selector with icons
                string[] seasons = { "🌸 Spring", "☀️ Summer", "🍂 Fall", "❄️ Winter" };
                int currentSeason = WorldCheats.GetCurrentSeason();
                ImGui.PushItemWidth(200);
                if (ImGui.Combo("Season", ref currentSeason, seasons, seasons.Length))
                {
                    WorldCheats.SetSeason(currentSeason);
                }
                ImGui.PopItemWidth();

                // Weather selector with icons
                string[] weathers = { "☀️ Sunny", "🌧️ Rainy", "⛈️ Stormy", "❄️ Snowy" };
                int currentWeather = WorldCheats.GetCurrentWeather();
                ImGui.PushItemWidth(200);
                if (ImGui.Combo("Weather", ref currentWeather, weathers, weathers.Length))
                {
                    WorldCheats.SetWeather(currentWeather);
                }
                ImGui.PopItemWidth();

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Time Control Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "⏰ Time Control");
                ImGui.Separator();
                ImGui.Spacing();

                int hour = WorldCheats.GetCurrentHour();
                int minute = WorldCheats.GetCurrentMinute();
                ImGui.PushItemWidth(100);
                if (ImGui.InputInt("Hour", ref hour))
                {
                    hour = Math.Clamp(hour, 0, 23);
                    WorldCheats.SetTime(hour, minute);
                }
                ImGui.SameLine();
                if (ImGui.InputInt("Minute", ref minute))
                {
                    minute = Math.Clamp(minute, 0, 59);
                    WorldCheats.SetTime(hour, minute);
                }
                ImGui.PopItemWidth();

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Spawn Features Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "🎲 Spawn Features");
                ImGui.Separator();
                ImGui.Spacing();

                // Spawn monster
                ImGui.TextColored(new Vector4(0.9f, 0.6f, 0.6f, 1.0f), "👹 Spawn Monster");
                string monsterName = "Bug";
                ImGui.PushItemWidth(200);
                ImGui.InputText("Monster Name", ref monsterName, 256);
                ImGui.PopItemWidth();
                int monsterX = 10, monsterY = 10;
                ImGui.PushItemWidth(100);
                ImGui.InputInt("X", ref monsterX);
                ImGui.SameLine();
                ImGui.InputInt("Y", ref monsterY);
                ImGui.PopItemWidth();
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.3f, 0.3f, 0.8f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.9f, 0.4f, 0.4f, 0.9f));
                if (ImGui.Button("Spawn Monster"))
                {
                    WorldCheats.SpawnMonster(monsterName, monsterX, monsterY);
                }
                ImGui.PopStyleColor(2);

                ImGui.Spacing();

                // Spawn forage
                ImGui.TextColored(new Vector4(0.6f, 0.9f, 0.6f, 1.0f), "🍄 Spawn Forage");
                string forageName = "Wild Horseradish";
                ImGui.PushItemWidth(200);
                ImGui.InputText("Forage Name##Forage", ref forageName, 256);
                ImGui.PopItemWidth();
                int forageX = 10, forageY = 10;
                ImGui.PushItemWidth(100);
                ImGui.InputInt("X##Forage", ref forageX);
                ImGui.SameLine();
                ImGui.InputInt("Y##Forage", ref forageY);
                ImGui.PopItemWidth();
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.3f, 0.8f, 0.3f, 0.8f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.4f, 0.9f, 0.4f, 0.9f));
                if (ImGui.Button("Spawn Forage"))
                {
                    WorldCheats.SpawnForage(forageName, forageX, forageY);
                }
                ImGui.PopStyleColor(2);

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Special Actions
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "✨ Special Actions");
                ImGui.Separator();
                ImGui.Spacing();

                if (ImGui.Button("🌱 Greenhouse Everywhere"))
                {
                    WorldCheats.GreenhouseEverywhere();
                }

                if (ImGui.Button("🎉 Override Festivals"))
                {
                    WorldCheats.OverrideFestivals();
                }

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static void RenderNPCTab()
        {
            if (ImGui.BeginTabItem("👥 NPC"))
            {
                ImGui.Spacing();
                ImGui.BeginChild("NPCCheats", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                // Quick Actions Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "⚡ Quick Actions");
                ImGui.Separator();
                ImGui.Spacing();
                
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.3f, 0.6f, 0.9f, 0.8f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.4f, 0.7f, 1.0f, 0.9f));
                if (ImGui.Button("💝 Max All Relationships"))
                {
                    NPCCheats.MaxAllRelationships();
                }

                if (ImGui.Button("🧊 Freeze All NPCs"))
                {
                    NPCCheats.FreezeAllNPCs();
                }

                if (ImGui.Button("🐾 Max Pet Hearts"))
                {
                    NPCCheats.MaxPetHearts();
                }
                ImGui.PopStyleColor(2);

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Advanced NPC Controls Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "🎯 Advanced NPC Controls");
                ImGui.Separator();
                ImGui.Spacing();

                // Get NPC list from current location
                UpdateNPCList();

                // Teleport NPC to Player
                ImGui.TextColored(new Vector4(0.8f, 0.8f, 1.0f, 1.0f), "📍 Teleport NPC to Player");
                if (_npcList.Count > 0)
                {
                    string[] npcArray = _npcList.ToArray();
                    if (ImGui.Combo("Select NPC", ref _selectedNPCIndex, npcArray, npcArray.Length))
                    {
                        // NPC selected
                    }
                    if (ImGui.Button("Teleport NPC to Player"))
                    {
                        if (_selectedNPCIndex >= 0 && _selectedNPCIndex < _npcList.Count)
                        {
                            NPCCheats.TeleportNPCToPlayer(_npcList[_selectedNPCIndex]);
                        }
                    }
                }
                else
                {
                    ImGui.InputText("NPC Name", ref _npcNameInput, 256);
                    if (ImGui.Button("Teleport NPC to Player"))
                    {
                        if (!string.IsNullOrEmpty(_npcNameInput))
                        {
                            NPCCheats.TeleportNPCToPlayer(_npcNameInput);
                        }
                    }
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Force Gift Reaction
                ImGui.TextColored(new Vector4(0.8f, 0.8f, 1.0f, 1.0f), "🎁 Force Gift Reaction");
                if (_npcList.Count > 0)
                {
                    string[] npcArray = _npcList.ToArray();
                    int npcIndex = _selectedNPCIndex;
                    if (ImGui.Combo("NPC", ref npcIndex, npcArray, npcArray.Length))
                    {
                        _selectedNPCIndex = npcIndex;
                    }
                }
                else
                {
                    ImGui.InputText("NPC Name##Gift", ref _npcNameInput, 256);
                }

                string[] reactions = { "Love", "Like", "Neutral", "Hate" };
                if (ImGui.Combo("Reaction", ref _selectedGiftReaction, reactions, reactions.Length))
                {
                    // Reaction selected
                }
                if (ImGui.Button("Apply Gift Reaction"))
                {
                    string npcName = _npcList.Count > 0 && _selectedNPCIndex < _npcList.Count 
                        ? _npcList[_selectedNPCIndex] 
                        : _npcNameInput;
                    if (!string.IsNullOrEmpty(npcName) && _selectedGiftReaction < reactions.Length)
                    {
                        NPCCheats.ForceGiftReaction(npcName, reactions[_selectedGiftReaction]);
                    }
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Trigger Heart Event
                ImGui.TextColored(new Vector4(0.8f, 0.8f, 1.0f, 1.0f), "❤️ Trigger Heart Event");
                if (_npcList.Count > 0)
                {
                    string[] npcArray = _npcList.ToArray();
                    int npcIndex = _selectedNPCIndex;
                    if (ImGui.Combo("NPC##Heart", ref npcIndex, npcArray, npcArray.Length))
                    {
                        _selectedNPCIndex = npcIndex;
                    }
                }
                else
                {
                    ImGui.InputText("NPC Name##Heart", ref _npcNameInput, 256);
                }
                if (ImGui.SliderInt("Heart Level", ref _heartEventLevel, 0, 10))
                {
                    // Heart level selected
                }
                if (ImGui.Button("Trigger Heart Event"))
                {
                    string npcName = _npcList.Count > 0 && _selectedNPCIndex < _npcList.Count 
                        ? _npcList[_selectedNPCIndex] 
                        : _npcNameInput;
                    if (!string.IsNullOrEmpty(npcName))
                    {
                        NPCCheats.TriggerHeartEvent(npcName, _heartEventLevel);
                    }
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Marriage Bypass
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.4f, 0.8f, 0.8f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.9f, 0.5f, 0.9f, 0.9f));
                if (ImGui.Button("💒 Marriage Bypass (Max All + Remove Restrictions)"))
                {
                    NPCCheats.MarriageBypass();
                }
                ImGui.PopStyleColor(2);

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Change Pet Appearance
                ImGui.TextColored(new Vector4(0.8f, 0.8f, 1.0f, 1.0f), "🐾 Change Pet Appearance");
                ImGui.InputText("Breed ID (0-3)", ref _petAppearanceInput, 256);
                if (ImGui.Button("Change Pet Appearance"))
                {
                    if (!string.IsNullOrEmpty(_petAppearanceInput))
                    {
                        NPCCheats.ChangePetAppearance(_petAppearanceInput);
                    }
                }
                ImGui.TextWrapped("Breed IDs: 0=Cat, 1=Dog, 2=Cat2, 3=Dog2 (varies by game version)");

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static void RenderMovementTab()
        {
            if (ImGui.BeginTabItem("🏃 Movement"))
            {
                ImGui.Spacing();
                ImGui.BeginChild("MovementCheats", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                // Movement Modifications
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "🏃 Movement Modifications");
                ImGui.Separator();
                ImGui.Spacing();
                
                var cheats = CheatManager.GetCheatsByCategory(CheatCategory.Movement);
                foreach (var cheat in cheats)
                {
                    bool enabled = cheat.Enabled;
                    var icon = GetCheatIcon(cheat.Id);
                    if (ImGui.Checkbox($"{icon} {cheat.Name}", ref enabled))
                    {
                        cheat.Enabled = enabled;
                        // Handle special cases
                        if (cheat.Id == "dash_boost")
                        {
                            MovementCheats.SetDashBoost(enabled);
                        }
                    }
                    if (enabled)
                    {
                        ImGui.SameLine();
                        ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    }
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Click-to-Teleport
                bool clickToTeleport = MovementCheats.IsClickToTeleportEnabled();
                if (ImGui.Checkbox("🖱️ Click-to-Teleport", ref clickToTeleport))
                {
                    MovementCheats.SetClickToTeleport(clickToTeleport);
                }
                if (clickToTeleport)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    ImGui.TextColored(new Vector4(0.7f, 0.7f, 0.9f, 0.9f), "   Left-click anywhere to teleport");
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Teleport locations with icons
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "📍 Teleport Locations");
                ImGui.Separator();
                ImGui.Spacing();
                
                string[] locations = {
                    "🏠 Farmhouse", "🏘️ Town", "🔨 Blacksmith", "🏖️ Beach", "⛏️ Mines Level 1",
                    "💀 Skull Cavern", "🏝️ Ginger Island", "🏜️ Desert", "🌲 Forest", "🧙 Wizard Tower", "🚌 Bus Stop"
                };
                string[] locationIds = {
                    "Farmhouse", "Town", "Blacksmith", "Beach", "Mines Level 1",
                    "Skull Cavern", "Ginger Island", "Desert", "Forest", "Wizard Tower", "Bus Stop"
                };
                
                // Two columns for teleport buttons
                float buttonWidth = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2.0f;
                for (int i = 0; i < locations.Length; i++)
                {
                    if (i % 2 == 0 && i > 0)
                        ImGui.NewLine();
                    
                    ImGui.PushID($"Teleport{i}");
                    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.3f, 0.5f, 0.8f, 0.7f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.4f, 0.6f, 0.9f, 0.85f));
                    ImGui.PushItemWidth(buttonWidth);
                    if (ImGui.Button(locations[i]))
                    {
                        MovementCheats.TeleportToLocation(locationIds[i]);
                    }
                    ImGui.PopItemWidth();
                    ImGui.PopStyleColor(2);
                    ImGui.PopID();
                    
                    if (i % 2 == 0)
                        ImGui.SameLine();
                }

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static void RenderCombatTab()
        {
            if (ImGui.BeginTabItem("⚔️ Combat"))
            {
                ImGui.Spacing();
                ImGui.BeginChild("CombatCheats", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                // Combat Modifications
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "⚔️ Combat Modifications");
                ImGui.Separator();
                ImGui.Spacing();
                
                var cheats = CheatManager.GetCheatsByCategory(CheatCategory.Combat);
                foreach (var cheat in cheats)
                {
                    bool enabled = cheat.Enabled;
                    var icon = GetCheatIcon(cheat.Id);
                    if (ImGui.Checkbox($"{icon} {cheat.Name}", ref enabled))
                    {
                        cheat.Enabled = enabled;
                        // Handle special cases
                        if (cheat.Id == "infinite_damage")
                        {
                            CombatCheats.SetInfiniteDamage(enabled);
                        }
                        else if (cheat.Id == "freeze_enemies")
                        {
                            CombatCheats.SetFreezeEnemies(enabled);
                        }
                    }
                    if (enabled)
                    {
                        ImGui.SameLine();
                        ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    }
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Infinite Special Attack
                if (ImGui.Checkbox("✨ Infinite Special Attack", ref _infiniteSpecialAttack))
                {
                    CombatCheats.SetInfiniteSpecialAttack(_infiniteSpecialAttack);
                }
                if (_infiniteSpecialAttack)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Monster Spawner Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "👹 Monster Spawner");
                ImGui.Separator();
                ImGui.Spacing();

                // Monster spawn selector
                string[] commonMonsters = { "Bug", "Grub", "Fly", "Slime", "Green Slime", "Red Slime", "Purple Slime", 
                    "Yellow Slime", "Shadow Brute", "Shadow Shaman", "Skeleton", "Skeleton Mage", "Duggy", "Dust Sprite",
                    "Rock Crab", "Lava Crab", "Iridium Crab", "Mummy", "Serpent", "Bat", "Frost Bat", "Lava Bat",
                    "Iridium Bat", "Squid Kid", "Spider", "Cave Fly", "Mutant Grub", "Mutant Fly" };
                
                int selectedMonsterIndex = 0;
                for (int i = 0; i < commonMonsters.Length; i++)
                {
                    if (commonMonsters[i] == _monsterSpawnName)
                    {
                        selectedMonsterIndex = i;
                        break;
                    }
                }
                
                ImGui.PushItemWidth(250);
                if (ImGui.Combo("Monster Type", ref selectedMonsterIndex, commonMonsters, commonMonsters.Length))
                {
                    _monsterSpawnName = commonMonsters[selectedMonsterIndex];
                }
                ImGui.PopItemWidth();
                
                ImGui.PushItemWidth(100);
                ImGui.InputInt("Spawn X", ref _monsterSpawnX);
                ImGui.SameLine();
                ImGui.InputInt("Spawn Y", ref _monsterSpawnY);
                ImGui.PopItemWidth();
                
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.3f, 0.3f, 0.8f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.9f, 0.4f, 0.4f, 0.9f));
                if (ImGui.Button("👹 Spawn Monster"))
                {
                    WorldCheats.SpawnMonster(_monsterSpawnName, _monsterSpawnX, _monsterSpawnY);
                }
                ImGui.PopStyleColor(2);

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static string _itemSearchText = "";
        private static int _selectedItemIndex = 0;
        private static List<string> _filteredItems = new List<string>();

        private static void RenderItemsTab()
        {
            if (ImGui.BeginTabItem("📦 Items"))
            {
                ImGui.Spacing();
                ImGui.BeginChild("ItemsCheats", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                // Item Spawner Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "📦 Item Spawner");
                ImGui.Separator();
                ImGui.Spacing();
                
                // Search box with icon
                ImGui.TextColored(new Vector4(0.8f, 0.8f, 1.0f, 1.0f), "🔍 Search Item");
                ImGui.PushItemWidth(-1);
                if (ImGui.InputText("##SearchItem", ref _itemSearchText, 256))
                {
                    _filteredItems = ItemCheats.GetItemList(_itemSearchText);
                    if (_selectedItemIndex >= _filteredItems.Count)
                        _selectedItemIndex = 0;
                }
                ImGui.PopItemWidth();

                // Initialize filtered items if empty
                if (_filteredItems.Count == 0)
                {
                    _filteredItems = ItemCheats.GetItemList();
                }

                ImGui.Spacing();

                // Item list with better styling
                if (_filteredItems.Count > 0)
                {
                    ImGui.PushStyleColor(ImGuiCol.FrameBg, new Vector4(0.15f, 0.2f, 0.3f, 0.6f));
                    string[] itemArray = _filteredItems.ToArray();
                    if (ImGui.ListBox("##Items", ref _selectedItemIndex, itemArray, itemArray.Length, 12))
                    {
                        // Item selected
                    }
                    ImGui.PopStyleColor();

                    ImGui.Spacing();

                    // Spawn buttons with better styling
                    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.3f, 0.6f, 0.9f, 0.8f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.4f, 0.7f, 1.0f, 0.9f));
                    if (ImGui.Button("✨ Spawn Selected Item", new Vector2(-1, 0)))
                    {
                        if (_selectedItemIndex >= 0 && _selectedItemIndex < _filteredItems.Count)
                        {
                            ItemCheats.SpawnItem(_filteredItems[_selectedItemIndex]);
                        }
                    }
                    ImGui.PopStyleColor(2);

                    ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.4f, 0.5f, 0.8f, 0.7f));
                    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.5f, 0.6f, 0.9f, 0.8f));
                    if (ImGui.Button("🔍 Spawn by Name/ID", new Vector2(-1, 0)))
                    {
                        if (!string.IsNullOrEmpty(_itemSearchText))
                        {
                            ItemCheats.SpawnItem(_itemSearchText);
                        }
                    }
                    ImGui.PopStyleColor(2);
                }
                else
                {
                    ImGui.TextColored(new Vector4(0.8f, 0.5f, 0.5f, 1.0f), "❌ No items found. Try a different search.");
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();
                
                // Item Modifications
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "⚙️ Item Modifications");
                ImGui.Separator();
                ImGui.Spacing();
                
                // Infinite stack toggle
                bool infiniteStack = ItemCheats.IsInfiniteStackEnabled();
                if (ImGui.Checkbox("∞ Infinite Stack", ref infiniteStack))
                {
                    ItemCheats.SetInfiniteStack(infiniteStack);
                }
                if (infiniteStack)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                // Auto-pickup toggle
                bool autoPickup = ItemCheats.IsAutoPickupEnabled();
                if (ImGui.Checkbox("🤖 Auto-Pickup Items", ref autoPickup))
                {
                    ItemCheats.SetAutoPickup(autoPickup);
                }
                if (autoPickup)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static void RenderVisualTab()
        {
            if (ImGui.BeginTabItem("👁️ Visual / ESP"))
            {
                ImGui.Spacing();
                ImGui.BeginChild("VisualCheats", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                // ESP Features Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "👁️ ESP Features");
                ImGui.Separator();
                ImGui.Spacing();
                
                bool npcESP = VisualCheats.IsNPCESPEnabled();
                if (ImGui.Checkbox("👥 NPC ESP", ref npcESP))
                {
                    VisualCheats.SetNPCESP(npcESP);
                }
                if (npcESP)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.6f, 0.6f, 0.8f, 0.8f), "(Shows names & hearts)");
                }

                bool monsterESP = VisualCheats.IsMonsterESPEnabled();
                if (ImGui.Checkbox("👹 Monster ESP", ref monsterESP))
                {
                    VisualCheats.SetMonsterESP(monsterESP);
                }
                if (monsterESP)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.6f, 0.6f, 0.8f, 0.8f), "(Shows health)");
                }

                bool forageESP = VisualCheats.IsForageESPEnabled();
                if (ImGui.Checkbox("🍄 Forage ESP", ref forageESP))
                {
                    VisualCheats.SetForageESP(forageESP);
                }
                if (forageESP)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                bool chestESP = VisualCheats.IsChestESPEnabled();
                if (ImGui.Checkbox("📦 Chest ESP", ref chestESP))
                {
                    VisualCheats.SetChestESP(chestESP);
                }
                if (chestESP)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                bool itemESP = VisualCheats.IsItemESPEnabled();
                if (ImGui.Checkbox("💎 Item ESP", ref itemESP))
                {
                    VisualCheats.SetItemESP(itemESP);
                }
                if (itemESP)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                bool secretNoteESP = VisualCheats.IsSecretNoteESPEnabled();
                if (ImGui.Checkbox("📜 Secret Note ESP", ref secretNoteESP))
                {
                    VisualCheats.SetSecretNoteESP(secretNoteESP);
                }
                if (secretNoteESP)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                // Overlay Features Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "📊 Overlay Features");
                ImGui.Separator();
                ImGui.Spacing();

                bool tileGrid = VisualCheats.IsTileGridEnabled();
                if (ImGui.Checkbox("🔲 Tile Grid Overlay", ref tileGrid))
                {
                    VisualCheats.SetTileGrid(tileGrid);
                }
                if (tileGrid)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }

                bool farmOverlay = VisualCheats.IsFarmOverlayEnabled();
                if (ImGui.Checkbox("🌾 Farm Productivity Overlay", ref farmOverlay))
                {
                    VisualCheats.SetFarmOverlay(farmOverlay);
                }
                if (farmOverlay)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.6f, 0.6f, 0.8f, 0.8f), "(Watered/Ready)");
                }

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static void RenderAutomationTab()
        {
            if (ImGui.BeginTabItem("🤖 Automation"))
            {
                ImGui.Spacing();
                ImGui.BeginChild("AutomationCheats", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                // Automation Features
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "🤖 Automation Features");
                ImGui.Separator();
                ImGui.Spacing();
                
                var cheats = CheatManager.GetCheatsByCategory(CheatCategory.Automation);
                foreach (var cheat in cheats)
                {
                    bool enabled = cheat.Enabled;
                    var icon = GetCheatIcon(cheat.Id);
                    if (ImGui.Checkbox($"{icon} {cheat.Name}", ref enabled))
                    {
                        cheat.Enabled = enabled;
                    }
                    if (enabled)
                    {
                        ImGui.SameLine();
                        ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    }
                }

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static void RenderSettingsTab()
        {
            if (ImGui.BeginTabItem("⚙️ Settings"))
            {
                ImGui.Spacing();
                ImGui.BeginChild("SettingsContent", new Vector2(0, 0), false, ImGuiWindowFlags.AlwaysVerticalScrollbar);
                
                // Menu Info Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "ℹ️ Menu Information");
                ImGui.Separator();
                ImGui.Spacing();
                
                ImGui.TextColored(new Vector4(0.8f, 0.8f, 1.0f, 1.0f), "Press [INSERT] to toggle menu");
                ImGui.TextColored(new Vector4(0.7f, 0.7f, 0.9f, 0.9f), "Version: 1.0");
                
                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();
                
                // Building & Farm Tools Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "🏗️ Building & Farm Tools");
                ImGui.Separator();
                ImGui.Spacing();
                
                bool instantBuilding = BuildingCheats.IsInstantBuildingEnabled();
                if (ImGui.Checkbox("⚡ Instant Building", ref instantBuilding))
                {
                    BuildingCheats.SetInstantBuilding(instantBuilding);
                }
                if (instantBuilding)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }
                
                bool placeAnywhere = BuildingCheats.IsPlaceAnywhereEnabled();
                if (ImGui.Checkbox("📍 Place Anywhere Mode", ref placeAnywhere))
                {
                    BuildingCheats.SetPlaceAnywhere(placeAnywhere);
                }
                if (placeAnywhere)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }
                
                bool noCollision = BuildingCheats.IsNoCollisionEnabled();
                if (ImGui.Checkbox("👻 No Collision on Objects", ref noCollision))
                {
                    BuildingCheats.SetNoCollision(noCollision);
                }
                if (noCollision)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }
                
                bool unlimitedSprinkler = BuildingCheats.IsUnlimitedSprinklerEnabled();
                if (ImGui.Checkbox("💧 Unlimited Sprinkler Range", ref unlimitedSprinkler))
                {
                    BuildingCheats.SetUnlimitedSprinkler(unlimitedSprinkler);
                }
                if (unlimitedSprinkler)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                }
                
                ImGui.Spacing();
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.4f, 0.4f, 0.8f));
                ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.9f, 0.5f, 0.5f, 0.9f));
                if (ImGui.Button("🗑️ Remove All Placed Objects", new Vector2(-1, 0)))
                {
                    BuildingCheats.RemovePlacedObjects();
                }
                ImGui.PopStyleColor(2);

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();
                
                // Live Tile Editing Section
                ImGui.TextColored(new Vector4(0.6f, 0.8f, 1.0f, 1.0f), "✏️ Live Tile Editing");
                ImGui.Separator();
                ImGui.Spacing();
                
                bool liveTileEditing = BuildingCheats.IsLiveTileEditingEnabled();
                if (ImGui.Checkbox("🖱️ Live Tile Editing", ref liveTileEditing))
                {
                    BuildingCheats.SetLiveTileEditing(liveTileEditing);
                }
                if (liveTileEditing)
                {
                    ImGui.SameLine();
                    ImGui.TextColored(new Vector4(0.4f, 0.9f, 0.4f, 1.0f), "●");
                    ImGui.Spacing();
                    ImGui.TextColored(new Vector4(0.7f, 0.8f, 1.0f, 0.9f), "   Right-click tiles to edit them in real-time");
                    ImGui.TextColored(new Vector4(0.7f, 0.8f, 1.0f, 0.9f), "   Right-click on a tile to toggle hoe dirt");
                }
                
                ImGui.EndChild();
                ImGui.EndTabItem();
            }
        }

        private static void UpdateNPCList()
        {
            try
            {
                var gameInstance = HookManager.GetGameInstance();
                if (gameInstance == null)
                {
                    _npcList.Clear();
                    return;
                }

                var game1Type = _gameAssembly?.GetType("StardewValley.Game1");
                if (game1Type == null) return;

                var currentLocationProperty = game1Type.GetProperty("currentLocation", 
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                var currentLocation = currentLocationProperty?.GetValue(gameInstance);
                if (currentLocation == null)
                {
                    _npcList.Clear();
                    return;
                }

                var charactersField = currentLocation.GetType().GetField("characters", 
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                var characters = charactersField?.GetValue(currentLocation) as System.Collections.IList;
                if (characters == null)
                {
                    _npcList.Clear();
                    return;
                }

                _npcList.Clear();
                foreach (var character in characters)
                {
                    if (character == null) continue;
                    var characterType = character.GetType();
                    
                    var isMonsterProperty = characterType.GetProperty("IsMonster", 
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                    if (isMonsterProperty?.GetValue(character) as bool? != true)
                    {
                        var nameProperty = characterType.GetProperty("Name", 
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                        var name = nameProperty?.GetValue(character)?.ToString();
                        if (!string.IsNullOrEmpty(name) && !_npcList.Contains(name))
                        {
                            _npcList.Add(name);
                        }
                    }
                }

                // Also try to get NPCs from friendship data
                var playerProperty = game1Type.GetProperty("player", 
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                var player = playerProperty?.GetValue(gameInstance);
                if (player != null)
                {
                    var farmerType = _gameAssembly?.GetType("StardewValley.Farmer");
                    var friendshipDataProperty = farmerType?.GetProperty("friendshipData", 
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                    var friendshipData = friendshipDataProperty?.GetValue(player);
                    
                    if (friendshipData is System.Collections.IDictionary friendshipDict)
                    {
                        foreach (var key in friendshipDict.Keys)
                        {
                            var npcName = key?.ToString();
                            if (!string.IsNullOrEmpty(npcName) && !_npcList.Contains(npcName))
                            {
                                _npcList.Add(npcName);
                            }
                        }
                    }
                }

                _npcList.Sort();
            }
            catch
            {
                // If update fails, keep existing list or clear it
                if (_npcList.Count == 0)
                {
                    // Add common NPCs as fallback
                    _npcList = new List<string> { "Abigail", "Alex", "Caroline", "Clint", "Demetrius", 
                        "Elliott", "Emily", "Evelyn", "George", "Gus", "Haley", "Harvey", "Jas", 
                        "Jodi", "Kent", "Leah", "Lewis", "Linus", "Marnie", "Maru", "Pam", "Penny", 
                        "Pierre", "Robin", "Sam", "Sebastian", "Shane", "Vincent", "Willy", "Wizard" };
                }
            }
        }
    }
}

