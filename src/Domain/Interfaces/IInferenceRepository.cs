using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IInferenceRepository
    {
        Task<Inference?> GetByIdAsync(Guid id);
        Task<Inference?> GetByIdAndUserIdAsync(Guid id, Guid userId);
        Task<IEnumerable<Inference>> GetAllAsync();
        Task<IEnumerable<Inference>> GetAllByUserIdAsync(Guid userId);
        Task<Inference> AddAsync(Inference inferences);
        Task UpdateAsync(Inference inferences);
        Task DeleteAsync(Guid id);
        Task DeleteAsync(Guid id, Guid userId);
    }
}