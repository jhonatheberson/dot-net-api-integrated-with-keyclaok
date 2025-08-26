using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    /// <summary>
    /// Interface for inference service operations
    /// </summary>
    public interface IInferenceService
    {
        /// <summary>
        /// Retrieves a inference by its unique identifier for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the inference</param>
        /// <param name="userId">The user ID who owns the inference</param>
        /// <returns>The inference DTO if found, null otherwise</returns>
        Task<InferenceDto?> GetByIdAsync(Guid id, Guid userId);

        /// <summary>
        /// Retrieves all inferences for a specific user
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <returns>A collection of inference DTOs</returns>
        Task<IEnumerable<InferenceDto>> GetAllByUserIdAsync(Guid userId);

        /// <summary>
        /// Creates a new inference in the system for a specific user
        /// </summary>
        /// <param name="field">The field of the inference</param>
        /// <param name="value">The value of the inference</param>
        /// <param name="userId">The user ID who owns the inference</param>
        /// <returns>The created inference DTO</returns>
        Task<InferenceDto> CreateAsync(string field, string value, Guid userId);

        /// <summary>
        /// Updates an existing inference's details for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the inference to update</param>
        /// <param name="field">The new field of the inference</param>
        /// <param name="value">The new value of the inference</param>
        /// <param name="userId">The user ID who owns the inference</param>
        /// <returns>The updated inference DTO</returns>
        Task<InferenceDto> UpdateAsync(Guid id, string field, string value, Guid userId);

        /// <summary>
        /// Deletes a inference from the system for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the inference to delete</param>
        /// <param name="userId">The user ID who owns the inference</param>
        Task DeleteAsync(Guid id, Guid userId);

        // Legacy methods for backward compatibility (deprecated)
        /// <summary>
        /// Retrieves a inference by its unique identifier (deprecated - use GetByIdAsync(id, userId))
        /// </summary>
        /// <param name="id">The unique identifier of the inference</param>
        /// <returns>The inference DTO if found, null otherwise</returns>
        [Obsolete("Use GetByIdAsync(id, userId) instead")]
        Task<InferenceDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves all inferences from the system (deprecated - use GetAllByUserIdAsync(userId))
        /// </summary>
        /// <returns>A collection of inference DTOs</returns>
        [Obsolete("Use GetAllByUserIdAsync(userId) instead")]
        Task<IEnumerable<InferenceDto>> GetAllAsync();

        /// <summary>
        /// Creates a new inference in the system (deprecated - use CreateAsync with userId)
        /// </summary>
        /// <param name="field">The field of the inference</param>
        /// <param name="value">The value of the inference</param>
        /// <returns>The created inference DTO</returns>
        [Obsolete("Use CreateAsync with userId parameter instead")]
        Task<InferenceDto> CreateAsync(string field, string value);

        /// <summary>
        /// Updates an existing inference's details (deprecated - use UpdateAsync with userId)
        /// </summary>
        /// <param name="id">The unique identifier of the inference to update</param>
        /// <param name="field">The new field of the inference</param>
        /// <param name="value">The new value of the inference</param>
        /// <returns>The updated inference DTO</returns>
        [Obsolete("Use UpdateAsync with userId parameter instead")]
        Task<InferenceDto> UpdateAsync(Guid id, string field, string value);

        /// <summary>
        /// Deletes a inference from the system (deprecated - use DeleteAsync with userId)
        /// </summary>
        /// <param name="id">The unique identifier of the inference to delete</param>
        [Obsolete("Use DeleteAsync with userId parameter instead")]
        Task DeleteAsync(Guid id);
    }
}
