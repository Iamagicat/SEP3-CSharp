using System.Net;
using System.Text.Json;
using APIContracts.DTOs.Errors;
using APIContracts.DTOs.Requests;
using BlazorClubClient.Auth;
using BlazorClubClient.Services.Contracts;

namespace BlazorClubClient.Services;

public class UserServiceClient : IUserService
{
    private readonly HttpClient _httpClient;
    private readonly AuthViewProvider _authViewProvider;
    
    public UserServiceClient(HttpClient httpClient, AuthViewProvider authViewProvider)
    {
        _httpClient = httpClient;
        _authViewProvider = authViewProvider;
    }
    
    //correct for REST
    public async Task Login(string email, string password)
    {
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
                "auth/login",
                new LoginRequest
                {
                    Email = email,
                    Password = password
                });
        
            string content = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                string jwtToken = content.Trim().Trim('"');

                if (string.IsNullOrEmpty(jwtToken))
                {
                    throw new Exception("Invalid token");
                }

                await _authViewProvider.MarkAsAuthenticated(jwtToken);
                return;
            }
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                //parse the error JSON
                var errorObj = JsonSerializer.Deserialize<ErrorResponse>(content);
                //throw the first error (or join all)
                throw new ApplicationException(string.Join("\n", errorObj.errors));
            }
            
            throw new ApplicationException(content);
            
            
    }

    public async Task Register(string username, string email, string password)
    {
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
            "auth/register",
            new RegisterRequest
            {
                Username = username,
                Email = email,
                Password = password
            });
        string content = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            return;
        }

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            //parse the error JSON
            var errorObj = JsonSerializer.Deserialize<ErrorResponse>(content);
            //throw the first error (or join all)
            throw new ApplicationException(string.Join("\n", errorObj.errors));
        }

        throw new ApplicationException($"Registration failed:\n{content}");
        
    }
    // TODO: create Logout through calling AuthViewProvider.MarkAsNotAuthenticated
}