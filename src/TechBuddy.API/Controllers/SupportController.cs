using Microsoft.AspNetCore.Mvc;
using TechBuddy.Application.DTOs;
using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;

namespace TechBuddy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SupportController : ControllerBase
{
    private readonly ISupportService _supportService;

    public SupportController(ISupportService supportService)
    {
        _supportService = supportService;
    }

    [HttpPost("ticket")]
    public async Task<ActionResult<SupportTicketDto>> CreateTicket([FromBody] CreateTicketDto request)
    {
        var ticket = new SupportTicket
        {
            UserId = Guid.Parse(request.UserId),
            Subject = request.Subject,
            Description = request.Description,
            Priority = request.Priority,
            Category = request.Category
        };

        var createdTicket = await _supportService.CreateTicketAsync(ticket);

        var ticketDto = new SupportTicketDto
        {
            Id = createdTicket.Id,
            TicketNumber = createdTicket.TicketNumber,
            Subject = createdTicket.Subject,
            Description = createdTicket.Description,
            Status = createdTicket.Status,
            Priority = createdTicket.Priority,
            Category = createdTicket.Category,
            CreatedDate = createdTicket.CreatedDate
        };

        return CreatedAtAction(nameof(GetTicket), new { id = ticketDto.Id }, ticketDto);
    }

    [HttpGet("ticket/{id}")]
    public async Task<ActionResult<SupportTicketDto>> GetTicket(Guid id)
    {
        var ticket = await _supportService.GetTicketByIdAsync(id);
        if (ticket == null)
            return NotFound("Ticket not found");

        var ticketDto = new SupportTicketDto
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            Subject = ticket.Subject,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            Category = ticket.Category,
            CreatedDate = ticket.CreatedDate,
            ResolvedDate = ticket.ResolvedDate,
            Resolution = ticket.Resolution,
            ChatMessages = ticket.ChatMessages.Select(m => new ChatMessageDto
            {
                Id = m.Id,
                Message = m.Message,
                SenderType = m.SenderType,
                IsFromBot = m.IsFromBot,
                Timestamp = m.Timestamp
            }).ToList()
        };

        return Ok(ticketDto);
    }

    [HttpGet("user/{userId}/tickets")]
    public async Task<ActionResult<IEnumerable<SupportTicketDto>>> GetUserTickets(Guid userId)
    {
        var tickets = await _supportService.GetUserTicketsAsync(userId);
        var ticketDtos = tickets.Select(t => new SupportTicketDto
        {
            Id = t.Id,
            TicketNumber = t.TicketNumber,
            Subject = t.Subject,
            Status = t.Status,
            Priority = t.Priority,
            CreatedDate = t.CreatedDate
        });

        return Ok(ticketDtos);
    }

    [HttpPost("ticket/{id}/callback")]
    public async Task<ActionResult> RequestCallback(Guid id)
    {
        var result = await _supportService.RequestCallbackAsync(id);
        if (!result)
            return NotFound("Ticket not found");

        return Ok(new { message = "Callback requested successfully" });
    }

    [HttpPost("ticket/{id}/close")]
    public async Task<ActionResult> CloseTicket(Guid id, [FromBody] string resolution)
    {
        var result = await _supportService.CloseTicketAsync(id, resolution);
        if (!result)
            return NotFound("Ticket not found");

        return Ok(new { message = "Ticket closed successfully" });
    }
}
