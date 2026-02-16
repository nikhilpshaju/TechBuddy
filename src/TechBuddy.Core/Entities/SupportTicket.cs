namespace TechBuddy.Core.Entities;

public class SupportTicket : BaseEntity
{
    public string TicketNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public string Priority { get; set; } = "Medium";
    public string Category { get; set; } = string.Empty;
    public DateTime? ResolvedDate { get; set; }
    public string? Resolution { get; set; }
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
}
