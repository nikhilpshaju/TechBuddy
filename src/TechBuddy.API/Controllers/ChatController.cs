using Microsoft.AspNetCore.Mvc;
using TechBuddy.Application.DTOs;
using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;

namespace TechBuddy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatbotService _chatbotService;

    public ChatController(IChatbotService chatbotService)
    {
        _chatbotService = chatbotService;
    }

    [HttpPost("message")]
    public async Task<ActionResult<ChatResponseDto>> SendMessage([FromBody] ChatRequestDto request)
    {
        var response = await _chatbotService.ProcessUserMessageAsync(request.UserId, request.Message);
        
        var chatMessage = new ChatMessage
        {
            Message = request.Message,
            SenderType = "User",
            IsFromBot = false,
            Timestamp = DateTime.UtcNow,
            SupportTicketId = request.TicketId
        };

        await _chatbotService.SaveChatMessageAsync(chatMessage);

        var botMessage = new ChatMessage
        {
            Message = response,
            SenderType = "Bot",
            IsFromBot = true,
            Timestamp = DateTime.UtcNow,
            SupportTicketId = request.TicketId
        };

        await _chatbotService.SaveChatMessageAsync(botMessage);

        return Ok(new ChatResponseDto
        {
            Response = response,
            TicketId = request.TicketId,
            RequiresEscalation = response.Contains("escalate")
        });
    }

    [HttpGet("history/{ticketId}")]
    public async Task<ActionResult<IEnumerable<ChatMessageDto>>> GetChatHistory(Guid ticketId)
    {
        var messages = await _chatbotService.GetChatHistoryAsync(ticketId);
        var messageDtos = messages.Select(m => new ChatMessageDto
        {
            Id = m.Id,
            Message = m.Message,
            SenderType = m.SenderType,
            SenderName = m.SenderName,
            IsFromBot = m.IsFromBot,
            Timestamp = m.Timestamp
        });

        return Ok(messageDtos);
    }

    [HttpPost("escalate/{ticketId}")]
    public async Task<ActionResult> EscalateToLiveAgent(Guid ticketId)
    {
        var result = await _chatbotService.EscalateToLiveAgentAsync(ticketId);
        if (!result)
            return NotFound("Ticket not found");

        return Ok(new { message = "Ticket escalated to live agent successfully" });
    }
}
