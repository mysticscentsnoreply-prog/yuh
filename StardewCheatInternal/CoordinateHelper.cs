using System;
using System.Numerics;
using System.Reflection;

namespace StardewCheatInternal
{
    public static class CoordinateHelper
    {
        private static Assembly? _gameAssembly;
        private static Type? _game1Type;

        public static void Initialize(Assembly gameAssembly)
        {
            _gameAssembly = gameAssembly;
            _game1Type = gameAssembly.GetType("StardewValley.Game1");
        }

        public static Vector2 WorldToScreen(object? worldPosition, object? gameInstance = null)
        {
            if (worldPosition == null || _game1Type == null)
                return Vector2.Zero;

            gameInstance ??= HookManager.GetGameInstance();
            if (gameInstance == null)
                return Vector2.Zero;

            try
            {
                // Get camera/viewport
                var viewportProperty = _game1Type.GetProperty("viewport", BindingFlags.Public | BindingFlags.Static);
                var viewport = viewportProperty?.GetValue(null);
                if (viewport == null)
                    return Vector2.Zero;

                var viewportType = viewport.GetType();
                var xProperty = viewportType.GetProperty("X", BindingFlags.Public | BindingFlags.Instance);
                var yProperty = viewportType.GetProperty("Y", BindingFlags.Public | BindingFlags.Instance);

                if (xProperty == null || yProperty == null)
                    return Vector2.Zero;

                var viewportX = (int)(xProperty.GetValue(viewport) ?? 0);
                var viewportY = (int)(yProperty.GetValue(viewport) ?? 0);

                // Get world position
                var vector2Type = _gameAssembly?.GetType("Microsoft.Xna.Framework.Vector2");
                if (vector2Type == null)
                    return Vector2.Zero;

                var worldXProperty = vector2Type.GetProperty("X", BindingFlags.Public | BindingFlags.Instance);
                var worldYProperty = vector2Type.GetProperty("Y", BindingFlags.Public | BindingFlags.Instance);

                if (worldXProperty == null || worldYProperty == null)
                    return Vector2.Zero;

                // Check if worldPosition is already a Vector2 or needs conversion
                float worldX, worldY;
                
                if (worldPosition.GetType() == vector2Type)
                {
                    worldX = (float)(worldXProperty.GetValue(worldPosition) ?? 0f);
                    worldY = (float)(worldYProperty.GetValue(worldPosition) ?? 0f);
                }
                else if (worldPosition is Vector2 vec)
                {
                    worldX = vec.X;
                    worldY = vec.Y;
                }
                else
                {
                    return Vector2.Zero;
                }

                // Convert to screen coordinates (tile size is typically 64x64)
                float screenX = worldX - viewportX;
                float screenY = worldY - viewportY;

                return new Vector2(screenX, screenY);
            }
            catch
            {
                return Vector2.Zero;
            }
        }

        public static Vector2 GetTilePosition(int tileX, int tileY)
        {
            // Convert tile coordinates to world position
            const float tileSize = 64f;
            return new Vector2(tileX * tileSize, tileY * tileSize);
        }

        public static object? CreateXnaVector2(float x, float y)
        {
            if (_gameAssembly == null) return null;
            
            var vector2Type = _gameAssembly.GetType("Microsoft.Xna.Framework.Vector2");
            if (vector2Type == null) return null;
            
            var constructor = vector2Type.GetConstructor(new[] { typeof(float), typeof(float) });
            return constructor?.Invoke(new object[] { x, y });
        }
    }
}

