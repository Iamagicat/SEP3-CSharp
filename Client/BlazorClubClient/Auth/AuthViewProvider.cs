using System.Security.Claims;
using BlazorClubClient.Security;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace BlazorClubClient.Auth;
/// <summary>
/// The responsibility of this class is to tell UI which view should be presented: authorised or unauthorised
/// Also it adds or cleans JWT token to/from session storage
/// </summary>
public class AuthViewProvider : AuthenticationStateProvider
{
    private readonly IJSRuntime _jsRuntime;
    
    public AuthViewProvider(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }
    
    // this method is being called when the page is opened 
    // it checks for JWT token and draws the UI based on it's existence  
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        string jwtToken = "";
        try
        {
            jwtToken = await _jsRuntime.InvokeAsync<string>(
                "sessionStorage.getItem", "authToken");
        }
        catch (InvalidOperationException)
        {
            return new AuthenticationState(new());
        }

        if (string.IsNullOrEmpty(jwtToken))
        {
            return new AuthenticationState(new());
        }
        
        ClaimsPrincipal claimsPrincipal = GetClaimsPrincipalFromJWTToken(jwtToken);
        
        return new AuthenticationState(claimsPrincipal);
    }

    // here we add JWT token to the session storage on successful login
    // it also updates the front end and starts to show authorized content 
    public async Task MarkAsAuthenticated(string jwtToken)
    {
        await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", "authToken", jwtToken);

        ClaimsPrincipal claimsPrincipal = GetClaimsPrincipalFromJWTToken(jwtToken);
        
        //redraws the UI 
        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(claimsPrincipal)));
    }

    public async Task<string> GetJWTToken()
    {
        var jwtToken = await _jsRuntime.InvokeAsync<string>(
            "sessionStorage.getItem", "authToken");
        
        return jwtToken;
    }
    
    // here we remove the JWT token from the session storage on logout  
    // it also updates the front end and starts to show unauthorised content  
    public async Task MarkAsNotAuthenticated()
    {
        await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", "authToken"); //deleting token from sessionStorage
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity()); //making not authenticated or anonymous user
        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(anonymous))); //showing blazor that autheantication status got changed(redraws UI)
    }
    // retrieves claims from JWT token
    private ClaimsPrincipal GetClaimsPrincipalFromJWTToken(string jwtToken)
    {
        List<Claim> claims = JwtTokenParser.ParseClaimsFromJwt(jwtToken);

        var userId = claims.FirstOrDefault(c => c.Type == "userId")?.Value;
        
        claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));

        ClaimsIdentity identity = new ClaimsIdentity(claims, "apiauth");
        return new ClaimsPrincipal(identity);
    }
    
   
}