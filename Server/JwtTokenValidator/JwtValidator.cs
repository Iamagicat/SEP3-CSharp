using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace JwtValidator;

public class JwtValidator
{
    // This must be EXACTLY the same secret key used by the Java Spring Boot backend.
    // HS256 is a symmetric algorithm → same key for signing and verifying.
    private const string Secret = "yourSecretKeyHerexmgxdghcfhmfcgyhcdfmhfjcgjcgmdcfhmf";

    // The JwtSecurityTokenHandler is the main class that can read and validate JWT tokens.
    public static JwtSecurityToken Validate(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        byte[] keyBytes = Base64UrlEncoder.DecodeBytes(Secret);
        
        var validationParams = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            // We DO validate the signing key to make sure the token is authentic.
            ValidateIssuerSigningKey = true,
            // The signing key used to verify the token's signature.
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            // We check if the token is expired.
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero // no tolerance on expiration 
        };
        tokenHandler.ValidateToken(token, validationParams, out SecurityToken validatedToken);
        return (JwtSecurityToken)validatedToken;
    }
}