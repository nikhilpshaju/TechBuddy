namespace TechBuddy.Core.Entities;

public class Application : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public bool IsPopular { get; set; }
    public bool RequiresApproval { get; set; }
    public List<string> TargetPersonas { get; set; } = new List<string>();
}
