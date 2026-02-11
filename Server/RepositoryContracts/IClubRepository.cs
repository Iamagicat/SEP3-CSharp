using Entities;

namespace RepositoryContracts;

public interface IClubRepository
{
    Task<Club> CreateAsync(Club club);
    Task<Club?> GetSingle(int id);
    Task<bool> UpdateContentAsync(Club club);
    Task<bool> DeleteAsync(int id);
    Task<List<Club>> GetManyAsync();
}