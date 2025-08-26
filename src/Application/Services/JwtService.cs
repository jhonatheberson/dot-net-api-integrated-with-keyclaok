using System.Security.Claims;
using System.Text.Json;
using Application.Interfaces;

namespace Application.Services
{
    /// <summary>
    /// Service for handling JWT token operations
    /// </summary>
    public class JwtService : IJwtService
    {
        /// <summary>
        /// Extracts the user ID from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>The user ID (sub claim)</returns>
        public string GetUserId(ClaimsPrincipal claims)
        {
            var userId = claims.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? claims.FindFirst("sub")?.Value
                        ?? claims.FindFirst("user_id")?.Value;

            if (string.IsNullOrEmpty(userId))
                throw new InvalidOperationException("User ID not found in token claims");

            return userId;
        }

        /// <summary>
        /// Extracts the user email from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>The user email</returns>
        public string GetUserEmail(ClaimsPrincipal claims)
        {
            var email = claims.FindFirst(ClaimTypes.Email)?.Value
                       ?? claims.FindFirst("email")?.Value;

            if (string.IsNullOrEmpty(email))
                throw new InvalidOperationException("Email not found in token claims");

            return email;
        }

        /// <summary>
        /// Extracts the user name from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>The user name</returns>
        public string GetUserName(ClaimsPrincipal claims)
        {
            var name = claims.FindFirst(ClaimTypes.Name)?.Value
                      ?? claims.FindFirst("name")?.Value
                      ?? claims.FindFirst("preferred_username")?.Value;

            if (string.IsNullOrEmpty(name))
                throw new InvalidOperationException("Name not found in token claims");

            return name;
        }

        /// <summary>
        /// Extracts all user information from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>A tuple containing user ID, email, and name</returns>
        public (string UserId, string Email, string Name) GetUserInfo(ClaimsPrincipal claims)
        {
            var userId = GetUserId(claims);
            var email = GetUserEmail(claims);
            var name = GetUserName(claims);

            return (userId, email, name);
        }

        /// <summary>
        /// Checks if the user has a specific role
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <param name="role">The role to check</param>
        /// <returns>True if the user has the role, false otherwise</returns>
        public bool HasRole(ClaimsPrincipal claims, string role)
        {
            return claims.IsInRole(role) ||
                   claims.HasClaim(c => c.Type == "realm_access" && c.Value.Contains(role)) ||
                   claims.HasClaim(c => c.Type == "resource_access" && c.Value.Contains(role));
        }

        /// <summary>
        /// Gets all roles from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>An array of role names</returns>
        public string[] GetRoles(ClaimsPrincipal claims)
        {
            return claims.FindAll(ClaimTypes.Role)
                        .Select(c => c.Value)
                        .ToArray();
        }
    }
}
