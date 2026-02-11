using Entities;
using MongoDB.Driver;
using RepositoryContracts;

namespace MongoRepositories;

public class MessageRepository : IMessageRepository
{
    private readonly IMongoCollection<Message> _collection;

    public MessageRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Message>("messages");
    }

    public async Task<Message> InsertAsync(Message message)
    {
        await _collection.InsertOneAsync(message);
        return message;
    }

    public async Task<List<Message>> GetByChatAsync(string chatId)
    {
        var filter = Builders<Message>.Filter.Eq(m => m.ChatId, chatId);

        return await _collection.Find(filter)
            .SortBy(m => m.SentAt)
            .ToListAsync();
    }

    public async Task<Message?> GetByIdAsync(string id)
    {
        return await _collection.Find(m => m.Id == id).FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateContentAsync(string id, string newContent)
    {
        var filter = Builders<Message>.Filter.Eq(m => m.Id, id);
        var update = Builders<Message>.Update
            .Set(m => m.Content, newContent)
            .Set(m => m.EditedAt, DateTime.UtcNow);

        var result = await _collection.UpdateOneAsync(filter, update);
        return result.MatchedCount == 1;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var filter = Builders<Message>.Filter.Eq(m => m.Id, id);
        var result = await _collection.DeleteOneAsync(filter);
        return result.DeletedCount == 1;
    }
}