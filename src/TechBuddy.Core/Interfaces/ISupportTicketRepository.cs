using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface ISupportTicketRepository : IRepository<SupportTicket>
{
    Task<IEnumerable<SupportTicket>> GetByUserIdAsync(Guid userId);
    Task<SupportTicket?> GetByTicketNumberAsync(string ticketNumber);
    Task<IEnumerable<SupportTicket>> GetOpenTicketsAsync();
}
