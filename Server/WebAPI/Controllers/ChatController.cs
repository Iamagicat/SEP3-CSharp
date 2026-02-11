using Entities;
using Microsoft.AspNetCore.Mvc;
using RepositoryContracts;
using SEP3.DTOs.Chat;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatRepository _repository;

    public ChatController(IChatRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateChat([FromBody] CreateChatDTO dto)
    {
        if (dto is null) return BadRequest("Body is required.");

        var chat = new Chat
        {
            ClubId = dto.ClubId,
            OwnerUserId = dto.OwnerUserId,
            ClientUserId = dto.ClientUserId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.InsertAsync(chat);

        return CreatedAtAction(
            nameof(GetById),
            new { id = chat.Id },
            chat
        );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Chat>> GetById([FromRoute] string id)
    {
        var chat = await _repository.GetByIdAsync(id);
        return chat is null ? NotFound() : Ok(chat);
    }

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<Chat>>> GetByUser([FromRoute] int userId)
    {
        var chats = await _repository.GetByUserAsync(userId);
        return Ok(chats);
    }
}