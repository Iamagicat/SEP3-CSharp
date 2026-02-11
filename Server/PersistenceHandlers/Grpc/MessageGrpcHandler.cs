using APIContracts.Enum;
namespace PersistenceHandlers.Grpc;
using PersistenceContracts;
public class MessageGrpcHandler : IFindMyClubPersistenceHandler
{
    public async Task<object> HandleAsync(ActionType action, object payload)
    {
        return new NotImplementedException();
    }
}