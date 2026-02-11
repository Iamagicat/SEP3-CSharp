using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Entities;

public class Chat
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int ClubId { get; set; }
    public int OwnerUserId { get; set; }
    public int ClientUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? LastMessagePreview { get; set; }
    public DateTime? LastMessageAt { get; set; }
}