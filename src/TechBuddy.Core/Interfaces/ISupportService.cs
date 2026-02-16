using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface ISupportService
{
    Task<SupportTicket> CreateTicketAsync(SupportTicket ticket);
    Task<SupportTicket?> GetTicketByIdAsync(Guid ticketId);
    Task<IEnumerable<SupportTicket>> GetUserTicketsAsync(Guid userId);
    Task<bool> RequestCallbackAsync(Guid ticketId);
    Task<bool> CloseTicketAsync(Guid ticketId, string resolution);
}
