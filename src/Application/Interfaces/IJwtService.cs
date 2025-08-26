using System.Security.Claims;

namespace Application.Interfaces
{
    /// <summary>
    /// Interface for JWT token operations
    /// </summary>
    public interface IJwtService
    {
        /// <summary>
        /// Extracts the user ID from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>The user ID (sub claim)</returns>
        string GetUserId(ClaimsPrincipal claims);

        /// <summary>
        /// Extracts the user email from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>The user email</returns>
        string GetUserEmail(ClaimsPrincipal claims);

        /// <summary>
        /// Extracts the user name from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>The user name</returns>
        string GetUserName(ClaimsPrincipal claims);

        /// <summary>
        /// Extracts all user information from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>A tuple containing user ID, email, and name</returns>
        (string UserId, string Email, string Name) GetUserInfo(ClaimsPrincipal claims);

        /// <summary>
        /// Checks if the user has a specific role
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <param name="role">The role to check</param>
        /// <returns>True if the user has the role, false otherwise</returns>
        bool HasRole(ClaimsPrincipal claims, string role);

        /// <summary>
        /// Gets all roles from the JWT token claims
        /// </summary>
        /// <param name="claims">The claims from the JWT token</param>
        /// <returns>An array of role names</returns>
        string[] GetRoles(ClaimsPrincipal claims);
    }
}
