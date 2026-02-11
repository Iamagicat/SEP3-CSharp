using Entities;
using SEP3.DTOs.Message;

namespace BlazorClubClient.Services.Contracts;

public interface IMessageService
{
    Task<Message> CreateMessageAsync(CreateMessageDTO dto);
    Task<Message?> GetMessageByIdAsync(string id);
    Task<List<Message>> GetMessagesByChatAsync(string chatId);
    Task<Message?> UpdateMessageAsync(string id, UpdateMessageDTO dto);
    Task DeleteMessageAsync(string id);
}