using Entities;

namespace SEP3.DTOs.Message;

public record CreateMessageDTO
{
    public required string ChatId { get; init; }
    public required int SenderUserId { get; init; }
    public required SenderRole SenderRole { get; init; }
    public required string Content { get; init; }
}