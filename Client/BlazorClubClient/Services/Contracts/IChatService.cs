using Entities;
using SEP3.DTOs.Chat;

namespace BlazorClubClient.Services.Contracts;

public interface IChatService
{
    Task<Chat> CreateChatAsync(CreateChatDTO dto);
    Task<Chat?> GetChatByIdAsync(string id);
    Task<List<Chat>> GetChatsForUserAsync(int userId);
}