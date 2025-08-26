using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    /// <summary>
    /// Interface for product service operations
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Retrieves a product by its unique identifier for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the product</param>
        /// <param name="userId">The user ID who owns the product</param>
        /// <returns>The product DTO if found, null otherwise</returns>
        Task<ProductDto?> GetByIdAsync(Guid id, Guid userId);

        /// <summary>
        /// Retrieves all products for a specific user
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <returns>A collection of product DTOs</returns>
        Task<IEnumerable<ProductDto>> GetAllByUserIdAsync(Guid userId);

        /// <summary>
        /// Creates a new product in the system for a specific user
        /// </summary>
        /// <param name="name">The name of the product</param>
        /// <param name="description">The description of the product</param>
        /// <param name="urlLogo">The URL of the product logo</param>
        /// <param name="apiKey">The API key for the product</param>
        /// <param name="assistantId">The assistant ID for the product</param>
        /// <param name="realmId">The realm ID for the product</param>
        /// <param name="userId">The user ID who owns the product</param>
        /// <returns>The created product DTO</returns>
        Task<ProductDto> CreateAsync(string name, string description, string urlLogo, string apiKey, string assistantId, string realmId, Guid userId);

        /// <summary>
        /// Updates an existing product's details for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the product to update</param>
        /// <param name="name">The new name of the product</param>
        /// <param name="description">The new description of the product</param>
        /// <param name="urlLogo">The new URL of the product logo</param>
        /// <param name="apiKey">The new API key for the product</param>
        /// <param name="assistantId">The new assistant ID for the product</param>
        /// <param name="realmId">The new realm ID for the product</param>
        /// <param name="userId">The user ID who owns the product</param>
        Task UpdateAsync(Guid id, string name, string description, string urlLogo, string apiKey, string assistantId, string realmId, Guid userId);

        /// <summary>
        /// Deletes a product from the system for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the product to delete</param>
        /// <param name="userId">The user ID who owns the product</param>
        Task DeleteAsync(Guid id, Guid userId);

        // Legacy methods for backward compatibility (deprecated)
        /// <summary>
        /// Retrieves a product by its unique identifier (deprecated - use GetByIdAsync(id, userId))
        /// </summary>
        /// <param name="id">The unique identifier of the product</param>
        /// <returns>The product DTO if found, null otherwise</returns>
        [Obsolete("Use GetByIdAsync(id, userId) instead")]
        Task<ProductDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves all products from the system (deprecated - use GetAllByUserIdAsync(userId))
        /// </summary>
        /// <returns>A collection of product DTOs</returns>
        [Obsolete("Use GetAllByUserIdAsync(userId) instead")]
        Task<IEnumerable<ProductDto>> GetAllAsync();

        /// <summary>
        /// Creates a new product in the system (deprecated - use CreateAsync with userId)
        /// </summary>
        /// <param name="name">The name of the product</param>
        /// <param name="description">The description of the product</param>
        /// <param name="urlLogo">The URL of the product logo</param>
        /// <param name="apiKey">The API key for the product</param>
        /// <param name="assistantId">The assistant ID for the product</param>
        /// <param name="realmId">The realm ID for the product</param>
        /// <returns>The created product DTO</returns>
        [Obsolete("Use CreateAsync with userId parameter instead")]
        Task<ProductDto> CreateAsync(string name, string description, string urlLogo, string apiKey, string assistantId, string realmId);

        /// <summary>
        /// Updates an existing product's details (deprecated - use UpdateAsync with userId)
        /// </summary>
        /// <param name="id">The unique identifier of the product to update</param>
        /// <param name="name">The new name of the product</param>
        /// <param name="description">The new description of the product</param>
        /// <param name="urlLogo">The new URL of the product logo</param>
        /// <param name="apiKey">The new API key for the product</param>
        /// <param name="assistantId">The new assistant ID for the product</param>
        /// <param name="realmId">The new realm ID for the product</param>
        [Obsolete("Use UpdateAsync with userId parameter instead")]
        Task UpdateAsync(Guid id, string name, string description, string urlLogo, string apiKey, string assistantId, string realmId);

        /// <summary>
        /// Deletes a product from the system (deprecated - use DeleteAsync with userId)
        /// </summary>
        /// <param name="id">The unique identifier of the product to delete</param>
        [Obsolete("Use DeleteAsync with userId parameter instead")]
        Task DeleteAsync(Guid id);
    }
}
