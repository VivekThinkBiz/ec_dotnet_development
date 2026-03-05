using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECWebApi.Utility;

/// <summary>
/// Helper class for parsing JWT token payloads.
/// This helper reads claims from the JWT payload without signature validation.
/// Token signature validation is handled separately by comparing the full token string.
/// </summary>
public static class JwtTokenHelper
{
    /// <summary>
    /// Extracts claims from a JWT token string by parsing the payload section.
    /// Supports standard claims: sub, name, email, and admin.
    /// Returns an empty list if the token cannot be parsed.
    /// </summary>
    /// <param name="token">The raw JWT token string (without the "Bearer " prefix).</param>
    /// <returns>A list of claims extracted from the token payload.</returns>
    public static List<Claim> ExtractClaims(string token)
    {
        var claims = new List<Claim>();

        try
        {
            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(token))
            {
                return claims;
            }

            var jwtToken = handler.ReadJwtToken(token);

            var subClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub);
            if (subClaim != null)
            {
                claims.Add(new Claim(ClaimTypes.NameIdentifier, subClaim.Value));
            }

            var nameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "name");
            if (nameClaim != null)
            {
                claims.Add(new Claim(ClaimTypes.Name, nameClaim.Value));
            }

            var emailClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email);
            if (emailClaim != null)
            {
                claims.Add(new Claim(ClaimTypes.Email, emailClaim.Value));
            }

            var adminClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "admin");
            if (adminClaim != null && string.Equals(adminClaim.Value, "true", StringComparison.OrdinalIgnoreCase))
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }
        }
        catch (Exception)
        {
            // If parsing fails, return the empty list.
            // Authentication still works because the token string comparison already passed.
        }

        return claims;
    }
}
