using System;
using System.Numerics;
using ImGuiNET;

namespace StardewCheatInternal
{
    public static class Renderer
    {
        public static void DrawLine(Vector2 start, Vector2 end, Vector4 color, float thickness = 1.0f)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            drawList.AddLine(start, end, ImGui.ColorConvertFloat4ToU32(color), thickness);
        }

        public static void DrawRect(Vector2 min, Vector2 max, Vector4 color, float thickness = 1.0f)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            drawList.AddRect(min, max, ImGui.ColorConvertFloat4ToU32(color), 0.0f, ImDrawFlags.None, thickness);
        }

        public static void DrawFilledRect(Vector2 min, Vector2 max, Vector4 color)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            drawList.AddRectFilled(min, max, ImGui.ColorConvertFloat4ToU32(color));
        }

        public static void DrawText(Vector2 pos, string text, Vector4 color, float fontSize = 13.0f)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            drawList.AddText(ImGui.GetFont(), fontSize, pos, ImGui.ColorConvertFloat4ToU32(color), text);
        }

        public static void DrawCircle(Vector2 center, float radius, Vector4 color, int segments = 32, float thickness = 1.0f)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            drawList.AddCircle(center, radius, ImGui.ColorConvertFloat4ToU32(color), segments, thickness);
        }

        public static void DrawFilledCircle(Vector2 center, float radius, Vector4 color, int segments = 32)
        {
            var drawList = ImGui.GetBackgroundDrawList();
            drawList.AddCircleFilled(center, radius, ImGui.ColorConvertFloat4ToU32(color), segments);
        }
    }
}

