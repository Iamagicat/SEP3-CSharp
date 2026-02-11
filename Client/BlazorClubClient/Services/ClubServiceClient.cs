using BlazorClubClient.Services.Contracts;
using Entities;

namespace BlazorClubClient.Services;

public class ClubServiceClient : IClubService
{
    private readonly HttpClient _httpClient;
    
    public ClubServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    // POST: api/club
    public async Task SendMessageAsync(Club club)
    {
        var response = await _httpClient.PostAsJsonAsync("api/club", club);
        response.EnsureSuccessStatusCode();
    }

    // GET: api/club/{id}
    public async Task<Club?> GetClubByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/club/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Club>();
            }
            return null;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Error getting club: {ex.Message}");
            return null;
        }
    }

    // PUT: api/club/{id}
    public async Task UpdateClubAsync(Club club)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/club/{club.Id}", club);
        response.EnsureSuccessStatusCode();
    }

    // DELETE: api/club/{id}
    public async Task DeleteClubAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/club/{id}");
        response.EnsureSuccessStatusCode();
    }
    
    // GET: api/club
    public async Task<List<Club>> GetAllClubsAsync()
    {
        try
        {
            Console.WriteLine($"Calling: {_httpClient.BaseAddress}api/club");
            var response = await _httpClient.GetAsync("api/club");
            
            Console.WriteLine($"Response status: {response.StatusCode}");
            response.EnsureSuccessStatusCode();
            
            var clubs = await response.Content.ReadFromJsonAsync<List<Club>>() ?? new List<Club>();
            Console.WriteLine($"Received {clubs.Count} clubs");
            return clubs;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting clubs: {ex.Message}");
            throw;
        }
    }
}