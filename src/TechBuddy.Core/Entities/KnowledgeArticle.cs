namespace TechBuddy.Core.Entities;

public class KnowledgeArticle : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new List<string>();
    public string? VideoUrl { get; set; }
    public int ViewCount { get; set; }
    public bool IsFeatured { get; set; }
    public List<string> TargetPersonas { get; set; } = new List<string>();
}
