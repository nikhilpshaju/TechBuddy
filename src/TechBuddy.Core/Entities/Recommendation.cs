namespace TechBuddy.Core.Entities;

public class Recommendation : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string ActionUrl { get; set; } = string.Empty;
    public string TargetPersona { get; set; } = string.Empty;
    public int Priority { get; set; }
    public bool IsActive { get; set; } = true;
}
