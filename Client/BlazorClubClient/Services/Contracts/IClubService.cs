namespace BlazorClubClient.Services.Contracts;
using Entities;
public interface IClubService
{
    /// <summary>
    /// Creates a new club
    /// </summary>
    Task SendMessageAsync(Club club);
    
    /// <summary>
    /// Retrieves a single club by its ID
    /// </summary>
    Task<Club?> GetClubByIdAsync(int id);
    
    /// <summary>
    /// Updates an existing club's information
    /// </summary>
    Task UpdateClubAsync(Club club);
    
    /// <summary>
    /// Deletes a club by its ID
    /// </summary>
    Task DeleteClubAsync(int id);
    
    /// <summary>
    /// Retrieves all clubs from the database
    /// </summary>
    Task<List<Club>> GetAllClubsAsync();
}
