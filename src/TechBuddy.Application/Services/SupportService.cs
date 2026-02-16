using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;

namespace TechBuddy.Application.Services;

public class SupportService : ISupportService
{
    private readonly IUnitOfWork _unitOfWork;

    public SupportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SupportTicket> CreateTicketAsync(SupportTicket ticket)
    {
        ticket.TicketNumber = GenerateTicketNumber();
        ticket.CreatedDate = DateTime.UtcNow;
        ticket.Status = "Open";
        
        await _unitOfWork.SupportTickets.AddAsync(ticket);
        await _unitOfWork.SaveChangesAsync();
        
        return ticket;
    }

    public async Task<SupportTicket?> GetTicketByIdAsync(Guid ticketId)
    {
        return await _unitOfWork.SupportTickets.GetByIdAsync(ticketId);
    }

    public async Task<IEnumerable<SupportTicket>> GetUserTicketsAsync(Guid userId)
    {
        return await _unitOfWork.SupportTickets.GetByUserIdAsync(userId);
    }

    public async Task<bool> RequestCallbackAsync(Guid ticketId)
    {
        var ticket = await _unitOfWork.SupportTickets.GetByIdAsync(ticketId);
        if (ticket == null) return false;

        ticket.Status = "Callback Requested";
        await _unitOfWork.SupportTickets.UpdateAsync(ticket);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> CloseTicketAsync(Guid ticketId, string resolution)
    {
        var ticket = await _unitOfWork.SupportTickets.GetByIdAsync(ticketId);
        if (ticket == null) return false;

        ticket.Status = "Closed";
        ticket.Resolution = resolution;
        ticket.ResolvedDate = DateTime.UtcNow;
        
        await _unitOfWork.SupportTickets.UpdateAsync(ticket);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }

    private string GenerateTicketNumber()
    {
        return $"TKT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }
}
