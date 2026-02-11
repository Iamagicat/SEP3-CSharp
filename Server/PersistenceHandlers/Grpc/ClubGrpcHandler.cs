using APIContracts.Enum;
using RepositoryContracts;
using Entities;
namespace PersistenceHandlers.Grpc;
using PersistenceContracts;
public class ClubGrpcHandler : IFindMyClubPersistenceHandler
{
    private IClubRepository _clubRepository;
    public ClubGrpcHandler(IClubRepository clubRepository)
    {
        _clubRepository = clubRepository;
    }
    public async Task<object> HandleAsync(ActionType action, object payload)
    {
        Club club = payload as Club ?? throw new ArgumentException("Payload is not of type Club");
        switch (action)
        {
            case ActionType.Create:
                    return await _clubRepository.CreateAsync(club);
            case ActionType.GetSingle:
                return await _clubRepository.GetSingle(club.Id) ?? throw new InvalidOperationException();
            case ActionType.Update:
                return await _clubRepository.UpdateContentAsync(club);
            case ActionType.Delete:
                return await _clubRepository.DeleteAsync(club.Id);
            case ActionType.GetMany:
                return _clubRepository.GetManyAsync();
            default:
                throw new NotImplementedException($"Action {action} is not implemented.");
        }
    }
}