namespace TechBuddy.Core.Entities;

public class ChatMessage : BaseEntity
{
    public string Message { get; set; } = string.Empty;
    public string SenderType { get; set; } = "User";
    public string? SenderName { get; set; }
    public bool IsFromBot { get; set; }
    public DateTime Timestamp { get; set; }
    
    public Guid? SupportTicketId { get; set; }
    public SupportTicket? SupportTicket { get; set; }
}
