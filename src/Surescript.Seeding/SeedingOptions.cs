namespace Surescript.Seeding;

public sealed class SeedingOptions
{
    public bool Enabled { get; set; } = false;
    public string EnvironmentAllowList { get; set; } = "Development"; // comma-separated
}