using Microsoft.AspNetCore.Identity.Data;

namespace BlazorClubClient.Services.Contracts;

public interface IUserService
{
    Task Login(string email, string password);
    Task Register(string username, string email, string password);
}