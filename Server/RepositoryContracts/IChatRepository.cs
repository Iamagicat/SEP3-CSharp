using Entities;

namespace RepositoryContracts;

public interface IChatRepository
{
    public Task<Chat> InsertAsync(Chat chat);
    public Task<Chat?> GetByIdAsync(string id);
    public Task<List<Chat>> GetByUserAsync(int userId);
}