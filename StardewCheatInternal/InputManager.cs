using System;
using System.Runtime.InteropServices;

namespace StardewCheatInternal
{
    public static class InputManager
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        private const int VK_INSERT = 0x2D;
        private const int VK_LBUTTON = 0x01;
        private const int VK_RBUTTON = 0x02;
        private static bool _lastInsertState = false;
        private static bool _lastMouseState = false;
        private static bool _lastRightMouseState = false;

        public static void Update()
        {
            bool insertPressed = (GetAsyncKeyState(VK_INSERT) & 0x8000) != 0;
            
            if (insertPressed && !_lastInsertState)
            {
                ImGuiController.ToggleMenu();
            }
            
            _lastInsertState = insertPressed;

            // Handle click-to-teleport
            if (MovementCheats.IsClickToTeleportEnabled())
            {
                bool mousePressed = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;
                
                if (mousePressed && !_lastMouseState)
                {
                    // Get mouse position
                    if (GetCursorPos(out POINT point))
                    {
                        MovementCheats.TeleportToMousePosition(point.X, point.Y);
                    }
                }
                
                _lastMouseState = mousePressed;
            }

            // Handle live tile editing (right-click to edit tiles)
            if (BuildingCheats.IsLiveTileEditingEnabled())
            {
                bool rightMousePressed = (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0;
                
                if (rightMousePressed && !_lastRightMouseState)
                {
                    // Get mouse position and convert to tile coordinates
                    if (GetCursorPos(out POINT point))
                    {
                        // Convert screen coordinates to tile coordinates
                        // This requires getting the viewport and converting
                        var gameInstance = HookManager.GetGameInstance();
                        if (gameInstance != null)
                        {
                            var game1Type = System.Reflection.Assembly.Load("Stardew Valley")?.GetType("StardewValley.Game1");
                            var viewportProperty = game1Type?.GetProperty("viewport", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                            var viewport = viewportProperty?.GetValue(null);
                            
                            if (viewport != null)
                            {
                                var viewportType = viewport.GetType();
                                var viewportXProperty = viewportType.GetProperty("X", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                                var viewportYProperty = viewportType.GetProperty("Y", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                                
                                if (viewportXProperty != null && viewportYProperty != null)
                                {
                                    var viewportX = (int)(viewportXProperty.GetValue(viewport) ?? 0);
                                    var viewportY = (int)(viewportYProperty.GetValue(viewport) ?? 0);
                                    
                                    // Convert screen to world coordinates, then to tile coordinates
                                    int worldX = point.X + viewportX;
                                    int worldY = point.Y + viewportY;
                                    int tileX = worldX / 64;
                                    int tileY = worldY / 64;
                                    
                                    BuildingCheats.EditTileAtPosition(tileX, tileY);
                                }
                            }
                        }
                    }
                }
                
                _lastRightMouseState = rightMousePressed;
            }
        }
    }
}

