namespace TechBuddy.Core.Entities;

public class DeviceIssue : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = "Low";
    public string Category { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public string? RecommendedAction { get; set; }
    
    public Guid DeviceHealthId { get; set; }
    public DeviceHealth DeviceHealth { get; set; } = null!;
}
