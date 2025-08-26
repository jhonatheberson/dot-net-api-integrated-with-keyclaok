using System;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Mappers;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    /// <summary>
    /// Service responsible for handling user-related operations
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IKeycloakService _keycloakService;

        /// <summary>
        /// Initializes a new instance of the UserService
        /// </summary>
        /// <param name="userRepository">The user repository dependency</param>
        /// <param name="keycloakService">The Keycloak service dependency</param>
        public UserService(IUserRepository userRepository, IKeycloakService keycloakService)
        {
            _userRepository = userRepository;
            _keycloakService = keycloakService;
        }

        /// <summary>
        /// Retrieves a user by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the user</param>
        /// <returns>The user DTO if found, null otherwise</returns>
        public async Task<UserDto?> GetByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : UserMapper.ToDto(user);
        }

        /// <summary>
        /// Retrieves a user by its Keycloak ID
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <returns>The user DTO if found, null otherwise</returns>
        public async Task<UserDto?> GetByKeycloakIdAsync(string keycloakId)
        {
            var user = await _userRepository.GetByKeycloakIdAsync(keycloakId);
            return user == null ? null : UserMapper.ToDto(user);
        }

        /// <summary>
        /// Creates a new user in the system
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <param name="email">The email of the user</param>
        /// <param name="name">The name of the user</param>
        /// <returns>The created user DTO</returns>
        public async Task<UserDto> CreateAsync(string keycloakId, string email, string name)
        {
            var user = new User(keycloakId, email, name);
            await _userRepository.AddAsync(user);
            return UserMapper.ToDto(user);
        }

        /// <summary>
        /// Updates an existing user's details
        /// </summary>
        /// <param name="id">The unique identifier of the user to update</param>
        /// <param name="email">The new email of the user</param>
        /// <param name="name">The new name of the user</param>
        public async Task UpdateAsync(Guid id, string email, string name)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new Exception("User not found");

            user.UpdateDetails(email, name);
            await _userRepository.UpdateAsync(user);
        }

        /// <summary>
        /// Gets or creates a user based on Keycloak information
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <param name="email">The email of the user</param>
        /// <param name="name">The name of the user</param>
        /// <returns>The user DTO</returns>
        public async Task<UserDto> GetOrCreateAsync(string keycloakId, string email, string name)
        {
            var existingUser = await _userRepository.GetByKeycloakIdAsync(keycloakId);
            if (existingUser != null)
            {
                // Update user information if it has changed
                if (existingUser.Email != email || existingUser.Name != name)
                {
                    existingUser.UpdateDetails(email, name);
                    await _userRepository.UpdateAsync(existingUser);
                }
                return UserMapper.ToDto(existingUser);
            }

            // Create new user
            return await CreateAsync(keycloakId, email, name);
        }

        /// <summary>
        /// Gets or creates a user based on Keycloak ID only (uses JWT token info)
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <param name="email">The email from JWT token</param>
        /// <param name="name">The name from JWT token</param>
        /// <returns>The user DTO</returns>
        public async Task<UserDto> GetOrCreateFromKeycloakAsync(string keycloakId, string email, string name)
        {
            // First, try to get from local database
            var existingUser = await _userRepository.GetByKeycloakIdAsync(keycloakId);
            if (existingUser != null)
            {
                // Update user information if it has changed
                if (existingUser.Email != email || existingUser.Name != name)
                {
                    existingUser.UpdateDetails(email, name);
                    await _userRepository.UpdateAsync(existingUser);
                }
                return UserMapper.ToDto(existingUser);
            }

            // Create new user with information from JWT token
            return await CreateAsync(keycloakId, email, name);
        }

        /// <summary>
        /// Syncs user information from JWT token
        /// </summary>
        /// <param name="keycloakId">The Keycloak ID of the user</param>
        /// <param name="email">The email from JWT token</param>
        /// <param name="name">The name from JWT token</param>
        /// <returns>The updated user DTO</returns>
        public async Task<UserDto> SyncFromKeycloakAsync(string keycloakId, string email, string name)
        {
            var existingUser = await _userRepository.GetByKeycloakIdAsync(keycloakId);
            if (existingUser != null)
            {
                // Update existing user
                existingUser.UpdateDetails(email, name);
                await _userRepository.UpdateAsync(existingUser);
                return UserMapper.ToDto(existingUser);
            }
            else
            {
                // Create new user
                return await CreateAsync(keycloakId, email, name);
            }
        }
    }
}
