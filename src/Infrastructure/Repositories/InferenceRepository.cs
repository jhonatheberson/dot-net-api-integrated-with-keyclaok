using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class InferenceRepository : IInferenceRepository
    {
        private readonly ApplicationDbContext _context;

        public InferenceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Inference?> GetByIdAsync(Guid id)
        {
            return await _context.Inferences.FindAsync(id);
        }

        public async Task<Inference?> GetByIdAndUserIdAsync(Guid id, Guid userId)
        {
            return await _context.Inferences.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
        }

        public async Task<IEnumerable<Inference>> GetAllAsync()
        {
            return await _context.Inferences.ToListAsync();
        }

        public async Task<IEnumerable<Inference>> GetAllByUserIdAsync(Guid userId)
        {
            return await _context.Inferences.Where(i => i.UserId == userId).ToListAsync();
        }

        public async Task<Inference> AddAsync(Inference inference)
        {
            await _context.Inferences.AddAsync(inference);
            await _context.SaveChangesAsync();
            return inference;
        }

        public async Task UpdateAsync(Inference inference)
        {
            _context.Entry(inference).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var inference = await _context.Inferences.FindAsync(id);
            if (inference != null)
            {
                _context.Inferences.Remove(inference);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Guid id, Guid userId)
        {
            var inference = await _context.Inferences.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
            if (inference != null)
            {
                _context.Inferences.Remove(inference);
                await _context.SaveChangesAsync();
            }
        }
    }
}