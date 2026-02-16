using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;

namespace TechBuddy.Application.Services;

public class ChatbotService : IChatbotService
{
    private readonly IUnitOfWork _unitOfWork;

    public ChatbotService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<string> ProcessUserMessageAsync(string userId, string message)
    {
        message = message.ToLower();

        if (message.Contains("slow") || message.Contains("running slow"))
            return "I understand your device is running slow. Let me check your device health and provide some recommendations.";
        
        if (message.Contains("password") || message.Contains("reset password"))
            return "To reset your password, please visit the Self-Service Portal or I can escalate this to a live agent.";
        
        if (message.Contains("teams") || message.Contains("not loading"))
            return "For Teams issues, try these steps: 1) Clear cache 2) Restart Teams 3) Check your internet connection. Would you like me to escalate to a specialist?";
        
        if (message.Contains("install") || message.Contains("app"))
            return "I can help you find and request applications. What app are you looking for?";

        return "I understand your concern. Let me connect you with a support agent who can help you better.";
    }

    public async Task<ChatMessage> SaveChatMessageAsync(ChatMessage message)
    {
        message.Timestamp = DateTime.UtcNow;
        var savedMessage = await _unitOfWork.SaveChangesAsync() > 0 ? message : null;
        return savedMessage ?? message;
    }

    public async Task<IEnumerable<ChatMessage>> GetChatHistoryAsync(Guid ticketId)
    {
        var ticket = await _unitOfWork.SupportTickets.GetByIdAsync(ticketId);
        return ticket?.ChatMessages ?? new List<ChatMessage>();
    }

    public async Task<bool> EscalateToLiveAgentAsync(Guid ticketId)
    {
        var ticket = await _unitOfWork.SupportTickets.GetByIdAsync(ticketId);
        if (ticket == null) return false;

        ticket.Status = "Escalated";
        await _unitOfWork.SupportTickets.UpdateAsync(ticket);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}
