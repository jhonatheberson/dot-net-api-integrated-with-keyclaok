using System;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    /// <summary>
    /// Interface for user service operations
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Retrieves a user by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the user</param>
        /// <returns>The user DTO if found, null otherwise</returns>
        Task<UserDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves a user by its Keycloak ID
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <returns>The user DTO if found, null otherwise</returns>
        Task<UserDto?> GetByKeycloakIdAsync(string keycloakId);

        /// <summary>
        /// Creates a new user in the system
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <param name="email">The email of the user</param>
        /// <param name="name">The name of the user</param>
        /// <returns>The created user DTO</returns>
        Task<UserDto> CreateAsync(string keycloakId, string email, string name);

        /// <summary>
        /// Updates an existing user's details
        /// </summary>
        /// <param name="id">The unique identifier of the user to update</param>
        /// <param name="email">The new email of the user</param>
        /// <param name="name">The new name of the user</param>
        Task UpdateAsync(Guid id, string email, string name);

        /// <summary>
        /// Gets or creates a user based on Keycloak information
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <param name="email">The email of the user</param>
        /// <param name="name">The name of the user</param>
        /// <returns>The user DTO</returns>
        Task<UserDto> GetOrCreateAsync(string keycloakId, string email, string name);

        /// <summary>
        /// Gets or creates a user based on Keycloak ID only (uses JWT token info)
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <param name="email">The email from JWT token</param>
        /// <param name="name">The name from JWT token</param>
        /// <returns>The user DTO</returns>
        Task<UserDto> GetOrCreateFromKeycloakAsync(string keycloakId, string email, string name);

        /// <summary>
        /// Syncs user information from JWT token
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <param name="email">The email from JWT token</param>
        /// <param name="name">The name from JWT token</param>
        /// <returns>The updated user DTO</returns>
        Task<UserDto> SyncFromKeycloakAsync(string keycloakId, string email, string name);
    }
}
