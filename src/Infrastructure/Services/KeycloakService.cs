using System.Net.Http.Json;
using System.Text.Json;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    /// <summary>
    /// Service for communicating with Keycloak API
    /// </summary>
    public class KeycloakService : IKeycloakService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _keycloakBaseUrl;
        private readonly string _realm;
        private readonly string _clientId;

        public KeycloakService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            var keycloakConfig = _configuration.GetSection("Keycloak");
            _keycloakBaseUrl = keycloakConfig["Authority"]?.Replace("/realms/neuai", "") ?? "https://auth-sandbox.neuai.com.br";
            _realm = keycloakConfig["Realm"] ?? "neuai";
            _clientId = keycloakConfig["ClientId"] ?? "app";
        }

        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        /// <param name="username">The username</param>
        /// <param name="password">The password</param>
        /// <returns>Token response from Keycloak</returns>
        public async Task<KeycloakTokenResponse?> LoginAsync(string username, string password)
        {
            try
            {
                var tokenRequest = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "password"),
                    new KeyValuePair<string, string>("client_id", _clientId),
                    new KeyValuePair<string, string>("username", username),
                    new KeyValuePair<string, string>("password", password)
                });

                var url = $"{_keycloakBaseUrl}/realms/{_realm}/protocol/openid-connect/token";

                var response = await _httpClient.PostAsync(url, tokenRequest);

                var responseContent = await response.Content.ReadAsStringAsync();


                if (!response.IsSuccessStatusCode)
                {
                    // Try to get error details
                    var errorResponse = JsonSerializer.Deserialize<KeycloakTokenResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return errorResponse ?? new KeycloakTokenResponse
                    {
                        Error = "authentication_failed",
                        ErrorDescription = $"Failed to authenticate user. Status: {response.StatusCode}, Content: {responseContent}"
                    };
                }

                // Try to deserialize the response
                var tokenResponse = JsonSerializer.Deserialize<KeycloakTokenResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (tokenResponse == null)
                {
                    return new KeycloakTokenResponse
                    {
                        Error = "deserialization_error",
                        ErrorDescription = "Failed to deserialize token response from Keycloak"
                    };
                }

                return tokenResponse;
            }
            catch (Exception ex)
            {
                // Log the exception in production
                Console.WriteLine($"Error during login: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return new KeycloakTokenResponse
                {
                    Error = "internal_error",
                    ErrorDescription = $"An internal error occurred during authentication: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Gets user information from Keycloak by user ID
        /// Note: This requires admin access or the user's own token
        /// </summary>
        /// <param name="userId">The Keycloak user ID</param>
        /// <returns>User information from Keycloak</returns>
        public async Task<KeycloakUserInfo?> GetUserInfoAsync(string userId)
        {
            try
            {
                // For public clients, we can't use admin API without proper setup
                // Instead, we'll return basic info that can be extracted from JWT token
                // In a real scenario, you might want to use the user's own token to get their info
                return new KeycloakUserInfo
                {
                    Id = userId,
                    Email = "", // Will be filled from JWT token
                    Name = "", // Will be filled from JWT token
                    Username = "", // Will be filled from JWT token
                    EmailVerified = true,
                    Enabled = true
                };
            }
            catch (Exception ex)
            {
                // Log the exception in production
                Console.WriteLine($"Error getting user info from Keycloak: {ex.Message}");
                return null;
            }
        }



        /// <summary>
        /// Gets user roles from JWT token claims
        /// For public clients, roles are typically included in the JWT token
        /// </summary>
        /// <param name="userId">The Keycloak user ID</param>
        /// <returns>Array of role names</returns>
        public async Task<string[]> GetUserRolesAsync(string userId)
        {
            try
            {
                // For public clients, we can't easily get roles from admin API
                // Roles should be included in the JWT token claims
                // This method is kept for compatibility but returns empty array
                // Use JWT token claims instead for role information
                return Array.Empty<string>();
            }
            catch (Exception ex)
            {
                // Log the exception in production
                Console.WriteLine($"Error getting user roles from Keycloak: {ex.Message}");
                return Array.Empty<string>();
            }
        }

        /// <summary>
        /// Gets user information from JWT token (alternative method for public clients)
        /// </summary>
        /// <param name="token">The JWT token</param>
        /// <returns>User information from token</returns>
        public async Task<KeycloakUserInfo?> GetUserInfoFromTokenAsync(string token)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                var response = await _httpClient.GetAsync($"{_keycloakBaseUrl}/realms/{_realm}/protocol/openid-connect/userinfo");

                if (!response.IsSuccessStatusCode)
                    return null;

                var userJson = await response.Content.ReadAsStringAsync();
                var userInfo = JsonSerializer.Deserialize<KeycloakUserInfo>(userJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return userInfo;
            }
            catch (Exception ex)
            {
                // Log the exception in production
                Console.WriteLine($"Error getting user info from token: {ex.Message}");
                return null;
            }
        }
    }
}
