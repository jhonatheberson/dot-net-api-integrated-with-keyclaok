using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    /// <summary>
    /// Interface for Keycloak API communication
    /// </summary>
    public interface IKeycloakService
    {
        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        /// <param name="username">The username</param>
        /// <param name="password">The password</param>
        /// <returns>Token response from Keycloak</returns>
        Task<KeycloakTokenResponse?> LoginAsync(string username, string password);

        /// <summary>
        /// Gets user information from Keycloak by user ID
        /// Note: This requires admin access or the user's own token
        /// </summary>
        /// <param name="userId">The Keycloak user ID</param>
        /// <returns>User information from Keycloak</returns>
        Task<KeycloakUserInfo?> GetUserInfoAsync(string userId);



        /// <summary>
        /// Gets user roles from JWT token claims
        /// For public clients, roles are typically included in the JWT token
        /// </summary>
        /// <param name="userId">The Keycloak user ID</param>
        /// <returns>Array of role names</returns>
        Task<string[]> GetUserRolesAsync(string userId);

        /// <summary>
        /// Gets user information from JWT token (alternative method for public clients)
        /// </summary>
        /// <param name="token">The JWT token</param>
        /// <returns>User information from token</returns>
        Task<KeycloakUserInfo?> GetUserInfoFromTokenAsync(string token);
    }

    /// <summary>
    /// User information from Keycloak
    /// </summary>
    public class KeycloakUserInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public bool EmailVerified { get; set; }
        public bool Enabled { get; set; }
    }

    /// <summary>
    /// Token response from Keycloak
    /// </summary>
    public class KeycloakTokenResponse
    {
        [System.Text.Json.Serialization.JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("token_type")]
        public string TokenType { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("error_description")]
        public string? ErrorDescription { get; set; }
    }
}
