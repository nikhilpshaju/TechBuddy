using Microsoft.EntityFrameworkCore;
using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;
using TechBuddy.Infrastructure.Data;

namespace TechBuddy.Infrastructure.Repositories;

public class SupportTicketRepository : Repository<SupportTicket>, ISupportTicketRepository
{
    public SupportTicketRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<SupportTicket>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(t => t.ChatMessages)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedDate)
            .ToListAsync();
    }

    public async Task<SupportTicket?> GetByTicketNumberAsync(string ticketNumber)
    {
        return await _dbSet
            .Include(t => t.ChatMessages)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);
    }

    public async Task<IEnumerable<SupportTicket>> GetOpenTicketsAsync()
    {
        return await _dbSet
            .Include(t => t.ChatMessages)
            .Include(t => t.User)
            .Where(t => t.Status == "Open" || t.Status == "In Progress")
            .OrderByDescending(t => t.CreatedDate)
            .ToListAsync();
    }
}
