using APIContracts.DTOs;
using APIContracts.Enum;

namespace PersistenceContracts;

public interface IFindMyClubPersistenceHandler
{
    Task<object> HandleAsync(ActionType action, object payload);
}