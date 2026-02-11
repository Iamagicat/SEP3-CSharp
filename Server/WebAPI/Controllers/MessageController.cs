using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RepositoryContracts;
using SEP3.DTOs.Message;
using WebApi.Hubs;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class MessageController : ControllerBase
{
    private readonly IMessageRepository _repository;
    private readonly IHubContext<ChatHub> _hubContext;

    public MessageController(
        IMessageRepository repository,
        IHubContext<ChatHub> hubContext)
    {
        _repository = repository;
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<IActionResult> CreateMessage([FromBody] CreateMessageDTO dto)
    {
        // Do not remove
        // var authHeader = Request.Headers["Authorization"].ToString();
        //
        // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
        //
        // if (!stausCode.Equals(200))
        // {
        //     return StatusCode(stausCode, authMessage);
        // }
        
        if (dto is null)
            return BadRequest("Request body is required.");

        if (string.IsNullOrWhiteSpace(dto.ChatId))
            return BadRequest("ChatId is required.");

        if (string.IsNullOrWhiteSpace(dto.Content))
            return BadRequest("Content cannot be empty.");

        
        var message = new Message
        {
            ChatId = dto.ChatId,
            SenderUserId = dto.SenderUserId,
            SenderRole = dto.SenderRole,
            Content = dto.Content.Trim(),
            SentAt = DateTime.UtcNow,
            EditedAt = null
        };

        await _repository.InsertAsync(message);
        
        await _hubContext.Clients
            .Group(message.ChatId)
            .SendCoreAsync("MessageCreated", new object?[] { message });
        
        return CreatedAtAction(
            nameof(GetById),
            new { id = message.Id },
            message
        );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Message>> GetById([FromRoute] string id)
    {
        // Do not remove
        // var authHeader = Request.Headers["Authorization"].ToString();
        //
        // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
        //
        // if (!stausCode.Equals(200))
        // {
        //     return StatusCode(stausCode, authMessage);
        // }
        
        var msg = await _repository.GetByIdAsync(id);
        return msg is null ? NotFound() : Ok(msg);
    }
    
    [HttpGet("/api/chats/{chatId}/messages")]
    public async Task<ActionResult<List<Message>>> GetByChat(
        [FromRoute] string chatId)
    {
        // Do not remove
        // var authHeader = Request.Headers["Authorization"].ToString();
        //
        // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
        //
        // if (!stausCode.Equals(200))
        // {
        //     return StatusCode(stausCode, authMessage);
        // }
        
        var items = await _repository.GetByChatAsync(chatId);
        return Ok(items);
        var messages = await _repository.GetByChatAsync(chatId);
        return Ok(messages);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] string id)
    {
        // Do not remove
        // var authHeader = Request.Headers["Authorization"].ToString();
        //
        // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
        //
        // if (!stausCode.Equals(200))
        // {
        //     return StatusCode(stausCode, authMessage);
        // }
        
        var ok = await _repository.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
        var isSuccess = await _repository.DeleteAsync(id);
        return isSuccess ? NoContent() : NotFound();
    }
    
    [HttpPatch("{id}")]
    public async Task<IActionResult> Edit(
        [FromRoute] string id,
        [FromBody] UpdateMessageDTO dto)
    {
        
        // Do not remove
        // var authHeader = Request.Headers["Authorization"].ToString();
        //
        // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
        //
        // if (!stausCode.Equals(200))
        // {
        //     return StatusCode(stausCode, authMessage);
        // }
        
        if (string.IsNullOrWhiteSpace(dto.Content)) 
            return BadRequest("Content cannot be empty.");
        if (dto is null)
            return BadRequest("Request body is required.");
        
        var isSuccess = await _repository.UpdateContentAsync(id, dto.Content.Trim());
        if (!isSuccess) return NotFound();
        var updated = await _repository.GetByIdAsync(id);
        
        
        return Ok(updated);
    }
}