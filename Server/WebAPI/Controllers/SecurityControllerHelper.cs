using Microsoft.IdentityModel.Tokens;

namespace WebApi.Controllers;

public class SecurityControllerHelper
{
    public static (int statusCode, string message) ValidateToken(string authHeader)
    {
        // Read the Authorization header
        // var authHeader = Request.Headers["Authorization"].ToString();

        if (string.IsNullOrWhiteSpace(authHeader))
            return (400, "Authorization header is missing.");

        // Must start with "Bearer "
        if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return (400, "Authorization header must start with 'Bearer '.");

        // Extract token after "Bearer "
        var token = authHeader.Substring("Bearer ".Length).Trim();

        if (string.IsNullOrWhiteSpace(token))
            return (400, "JWT token is missing after 'Bearer ' prefix.");

        try
        {
            // Validate the token with your validator
            JwtValidator.JwtValidator.Validate(token);

            return (200, "Authentication token is valid.");
        }
        catch (SecurityTokenSignatureKeyNotFoundException ex)
        {
            return (401, "Authentication token is invalid " + ex.Message);
        }
    }
    
}