using APIContracts.Enum;
using Entities;
using MongoRepositories;
using RepositoryContracts;

namespace PersistenceHandlers.Mongo;
using PersistenceContracts;
public class MessageMongoHandler : IFindMyClubPersistenceHandler
{
    private readonly IMessageRepository? _messageRepository;
    public MessageMongoHandler(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }
    public async Task<object> HandleAsync(ActionType action, object payload)
    {
        Message message = (Message)payload;
        switch (action)
        {
            case ActionType.Create:
                return await _messageRepository!.InsertAsync(message);
            case ActionType.Update:
                return await _messageRepository!.UpdateContentAsync(message.Id, message.Content);
            case ActionType.Delete:
                return await _messageRepository!.DeleteAsync(message.Id);
            case ActionType.GetSingle:
                return await _messageRepository!.GetByIdAsync(message.Id);
            case ActionType.GetMany:
                return await _messageRepository!.GetByChatAsync(message.ChatId);
            default:
                throw new NotImplementedException($"ActionType {action} is not implemented in MessageMongoHandler.");
        }
        
    }
    
}