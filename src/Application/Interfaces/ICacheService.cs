using System;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    /// <summary>
    /// Interface for cache service operations
    /// </summary>
    public interface ICacheService
    {
        /// <summary>
        /// Gets a value from cache by key
        /// </summary>
        /// <typeparam name="T">The type of the cached value</typeparam>
        /// <param name="key">The cache key</param>
        /// <returns>The cached value if found, default(T) otherwise</returns>
        Task<T?> GetAsync<T>(string key);

        /// <summary>
        /// Sets a value in cache with optional expiration
        /// </summary>
        /// <typeparam name="T">The type of the value to cache</typeparam>
        /// <param name="key">The cache key</param>
        /// <param name="value">The value to cache</param>
        /// <param name="expiry">Optional expiration time</param>
        Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);

        /// <summary>
        /// Removes a value from cache by key
        /// </summary>
        /// <param name="key">The cache key to remove</param>
        Task RemoveAsync(string key);

        /// <summary>
        /// Checks if a key exists in cache
        /// </summary>
        /// <param name="key">The cache key to check</param>
        /// <returns>True if the key exists, false otherwise</returns>
        Task<bool> ExistsAsync(string key);
    }
}
