namespace StardewCheatInternal
{
    public class CheatEntry
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public CheatCategory Category { get; set; }
        public bool Enabled { get; set; }
        public Action? OnUpdate { get; set; }
        public object? Value { get; set; } // For sliders, etc.
    }
}

