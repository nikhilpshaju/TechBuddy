using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface IChatbotService
{
    Task<string> ProcessUserMessageAsync(string userId, string message);
    Task<ChatMessage> SaveChatMessageAsync(ChatMessage message);
    Task<IEnumerable<ChatMessage>> GetChatHistoryAsync(Guid ticketId);
    Task<bool> EscalateToLiveAgentAsync(Guid ticketId);
}
