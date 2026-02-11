using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorClubClient.Services.Contracts;
using Entities;
using SEP3.DTOs.Message;

namespace BlazorClubClient.Services;

public class MessageServiceClient : IMessageService
{
    private readonly HttpClient _httpClient;

    // JSON options: enum <-> string ("CLIENT", "OWNER")
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public MessageServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Message> CreateMessageAsync(CreateMessageDTO dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Message", dto, JsonOptions);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<Message>(JsonOptions);
        if (created is null)
            throw new Exception("Failed to deserialize created Message.");

        return created;
    }

    public async Task<Message?> GetMessageByIdAsync(string id)
    {
        var response = await _httpClient.GetAsync($"api/Message/{id}");
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Message>(JsonOptions);
    }

    public async Task<List<Message>> GetMessagesByChatAsync(string chatId)
    {
        var response = await _httpClient.GetAsync($"api/chats/{chatId}/messages");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<Message>>(JsonOptions)
               ?? new List<Message>();
    }

    public async Task<Message?> UpdateMessageAsync(string id, UpdateMessageDTO dto)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, $"api/Message/{id}")
        {
            Content = JsonContent.Create(dto, options: JsonOptions)
        };

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Message>(JsonOptions);
    }

    public async Task DeleteMessageAsync(string id)
    {
        var response = await _httpClient.DeleteAsync($"api/Message/{id}");
        response.EnsureSuccessStatusCode();
    }
}
