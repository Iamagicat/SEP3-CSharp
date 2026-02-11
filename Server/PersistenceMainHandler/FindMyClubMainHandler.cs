using APIContracts.DTOs;
using APIContracts.Enum;
using PersistenceContracts;
using PersistenceHandlers.Grpc;
using PersistenceHandlers.Mongo;

namespace PersistenceMainHandler;

public class FindMyClubMainHandler 
{
    private  ClubGrpcHandler _clubGrpcHandler;
    private  MessageMongoHandler _messageMongoHandler;
    

    public void FindHandlers(
        ClubGrpcHandler clubGrpcHandler,
        MessageMongoHandler messageMongoHandler)
    
    {
        _clubGrpcHandler = clubGrpcHandler;
        _messageMongoHandler = messageMongoHandler;
    }
    private IFindMyClubPersistenceHandler? _handler;

    private void SetHandler(HandlerType handlerType)
    {
        _handler = handlerType switch
        {
            HandlerType.ClubGrpc => _clubGrpcHandler,
            HandlerType.MessageMongo => _messageMongoHandler,
            _ => throw new ArgumentOutOfRangeException(nameof(handlerType), handlerType, "Unknown handler type")
        };
    }

    public async Task<object> SendRequest(Request request)
    {
        SetHandler(request.Handler);

        if (_handler is null)
            throw new InvalidOperationException("Handler not initialized");

        return await _handler.HandleAsync(request.Action, request.Payload);
    }
}