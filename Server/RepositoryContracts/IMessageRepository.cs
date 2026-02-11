using Entities;

namespace RepositoryContracts;

public interface IMessageRepository
{
    Task<Message> InsertAsync(Message message);
    Task<List<Message>> GetByChatAsync(string chatId);
    Task<Message?> GetByIdAsync(string id);
    Task<bool> UpdateContentAsync(string id, string newContent);
    Task<bool> DeleteAsync(string id);
}