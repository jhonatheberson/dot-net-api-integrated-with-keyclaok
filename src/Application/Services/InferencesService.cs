using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Mappers;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System.Linq;

namespace Application.Services
{
    /// <summary>
    /// Service responsible for handling inference-related operations
    /// </summary>
    public class InferencesService : IInferenceService
    {
        private readonly IInferenceRepository _inferenceRepository;

        /// <summary>
        /// Initializes a new instance of the InferencesService
        /// </summary>
        /// <param name="inferenceRepository">The inference repository dependency</param>
        public InferencesService(IInferenceRepository inferenceRepository)
        {
            _inferenceRepository = inferenceRepository;
        }

        /// <summary>
        /// Retrieves a inference by its unique identifier for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the inference</param>
        /// <param name="userId">The user ID who owns the inference</param>
        /// <returns>The inference DTO if found, null otherwise</returns>
        public async Task<InferenceDto?> GetByIdAsync(Guid id, Guid userId)
        {
            var inference = await _inferenceRepository.GetByIdAndUserIdAsync(id, userId);
            return inference == null ? null : InferenceMapper.ToDto(inference);
        }

        /// <summary>
        /// Retrieves all inferences for a specific user
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <returns>A collection of inference DTOs</returns>
        public async Task<IEnumerable<InferenceDto>> GetAllByUserIdAsync(Guid userId)
        {
            var inferences = await _inferenceRepository.GetAllByUserIdAsync(userId);
            return InferenceMapper.ToDto(inferences);
        }

        /// <summary>
        /// Creates a new inference in the system for a specific user
        /// </summary>
        /// <param name="field">The field of the inference</param>
        /// <param name="value">The value of the inference</param>
        /// <param name="userId">The user ID who owns the inference</param>
        /// <returns>The created inference DTO</returns>
        /// <exception cref="DomainException">Thrown when the inference data is invalid</exception>
        public async Task<InferenceDto> CreateAsync(string field, string value, Guid userId)
        {
            var inference = new Inference(field, value, userId);
            await _inferenceRepository.AddAsync(inference);
            return InferenceMapper.ToDto(inference);
        }

        /// <summary>
        /// Updates an existing inference's details for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the inference to update</param>
        /// <param name="field">The new field of the inference</param>
        /// <param name="value">The new value of the inference</param>
        /// <param name="userId">The user ID who owns the inference</param>
        /// <returns>The updated inference DTO</returns>
        public async Task<InferenceDto> UpdateAsync(Guid id, string field, string value, Guid userId)
        {
            var inference = await _inferenceRepository.GetByIdAndUserIdAsync(id, userId);
            if (inference == null)
                throw new Exception("Inference not found");

            inference.UpdateDetails(field, value);
            await _inferenceRepository.UpdateAsync(inference);
            return InferenceMapper.ToDto(inference);
        }

        /// <summary>
        /// Deletes a inference from the system for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the inference to delete</param>
        /// <param name="userId">The user ID who owns the inference</param>
        public async Task DeleteAsync(Guid id, Guid userId)
        {
            await _inferenceRepository.DeleteAsync(id, userId);
        }

        // Legacy methods for backward compatibility (deprecated)
        /// <summary>
        /// Retrieves a inference by its unique identifier (deprecated - use GetByIdAsync(id, userId))
        /// </summary>
        /// <param name="id">The unique identifier of the inference</param>
        /// <returns>The inference DTO if found, null otherwise</returns>
        [Obsolete("Use GetByIdAsync(id, userId) instead")]
        public async Task<InferenceDto?> GetByIdAsync(Guid id)
        {
            var inference = await _inferenceRepository.GetByIdAsync(id);
            return inference == null ? null : InferenceMapper.ToDto(inference);
        }

        /// <summary>
        /// Retrieves all inferences from the system (deprecated - use GetAllByUserIdAsync(userId))
        /// </summary>
        /// <returns>A collection of inference DTOs</returns>
        [Obsolete("Use GetAllByUserIdAsync(userId) instead")]
        public async Task<IEnumerable<InferenceDto>> GetAllAsync()
        {
            var inferences = await _inferenceRepository.GetAllAsync();
            return InferenceMapper.ToDto(inferences);
        }

        /// <summary>
        /// Creates a new inference in the system (deprecated - use CreateAsync with userId)
        /// </summary>
        /// <param name="field">The field of the inference</param>
        /// <param name="value">The value of the inference</param>
        /// <returns>The created inference DTO</returns>
        /// <exception cref="DomainException">Thrown when the inference data is invalid</exception>
        [Obsolete("Use CreateAsync with userId parameter instead")]
        public async Task<InferenceDto> CreateAsync(string field, string value)
        {
            throw new NotImplementedException("Use CreateAsync with userId parameter instead");
        }

        /// <summary>
        /// Updates an existing inference's details (deprecated - use UpdateAsync with userId)
        /// </summary>
        /// <param name="id">The unique identifier of the inference to update</param>
        /// <param name="field">The new field of the inference</param>
        /// <param name="value">The new value of the inference</param>
        /// <returns>The updated inference DTO</returns>
        [Obsolete("Use UpdateAsync with userId parameter instead")]
        public async Task<InferenceDto> UpdateAsync(Guid id, string field, string value)
        {
            throw new NotImplementedException("Use UpdateAsync with userId parameter instead");
        }

        /// <summary>
        /// Deletes a inference from the system (deprecated - use DeleteAsync with userId)
        /// </summary>
        /// <param name="id">The unique identifier of the inference to delete</param>
        [Obsolete("Use DeleteAsync with userId parameter instead")]
        public async Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException("Use DeleteAsync with userId parameter instead");
        }
    }
}