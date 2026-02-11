using Entities;
using MongoDB.Bson;
using MongoDB.Driver;
using RepositoryContracts;

namespace MongoRepositories;

public class ChatRepository : IChatRepository
{
    private readonly IMongoCollection<Chat> _collection;

    public ChatRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Chat>("chats");
    }

    public async Task<Chat> InsertAsync(Chat chat)
    {
        await _collection.InsertOneAsync(chat);
        return chat;
    }

    public async Task<Chat?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out var oid)) return null;

        var filter = Builders<Chat>.Filter.Eq("_id", oid);
        return await _collection.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<List<Chat>> GetByUserAsync(int userId)
    {
        var filter = Builders<Chat>.Filter.Or(
            Builders<Chat>.Filter.Eq(c => c.OwnerUserId, userId),
            Builders<Chat>.Filter.Eq(c => c.ClientUserId, userId)
        );

        var sort = Builders<Chat>.Sort
            .Descending(c => c.LastMessageAt)
            .Descending(c => c.CreatedAt);

        return await _collection
            .Find(filter)
            .Sort(sort)
            .ToListAsync();
    }
}