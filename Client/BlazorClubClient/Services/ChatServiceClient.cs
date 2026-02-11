using System.Net;
using System.Net.Http.Json;
using BlazorClubClient.Services.Contracts;
using Entities;
using SEP3.DTOs.Chat;

namespace BlazorClubClient.Services;

public class ChatServiceClient : IChatService
{
    private readonly HttpClient _httpClient;

    public ChatServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Chat> CreateChatAsync(CreateChatDTO dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Chat", dto);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<Chat>();
        if (created is null)
            throw new Exception("Failed to deserialize created Chat.");

        return created;
    }

    public async Task<Chat?> GetChatByIdAsync(string id)
    {
        var response = await _httpClient.GetAsync($"api/Chat/{id}");
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Chat>();
    }

    public async Task<List<Chat>> GetChatsForUserAsync(int userId)
    {
        var response = await _httpClient.GetAsync($"api/Chat/user/{userId}");
        
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return new List<Chat>();
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<Chat>>()
               ?? new List<Chat>();
    }
}