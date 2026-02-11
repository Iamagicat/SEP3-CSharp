namespace SEP3.DTOs.Chat;

public record CreateChatDTO
{
    public required int ClubId { get; init; }
    public required int OwnerUserId { get; init; }
    public required int ClientUserId { get; init; }
}