namespace TechBuddy.Application.DTOs;

public class ChatMessageDto
{
    public Guid Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public string SenderType { get; set; } = "User";
    public string? SenderName { get; set; }
    public bool IsFromBot { get; set; }
    public DateTime Timestamp { get; set; }
}

public class ChatRequestDto
{
    public string UserId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid? TicketId { get; set; }
}

public class ChatResponseDto
{
    public string Response { get; set; } = string.Empty;
    public Guid? TicketId { get; set; }
    public bool RequiresEscalation { get; set; }
}
