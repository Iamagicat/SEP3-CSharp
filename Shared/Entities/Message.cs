using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Entities;

public class Message
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    public string ChatId { get; set; } = default!;
    public int ClubId { get; set; } = default!;
    public int UserId { get; set; } = default!;
    public int SenderUserId { get; set; } = default!;
    public SenderRole SenderRole { get; set; } = default!;

    public string Content { get; set; } = default!;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? EditedAt { get; set; }
}
