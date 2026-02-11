namespace SEP3.DTOs.Message;

public record UpdateMessageDTO
{
    public required string Id { get; init; }
    public required string Content { get; init; }
}