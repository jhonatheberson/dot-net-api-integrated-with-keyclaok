using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Mappers; // Importar o mapper
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System.Linq;

namespace Application.Services
{
    /// <summary>
    /// Service responsible for handling product-related operations
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        /// <summary>
        /// Initializes a new instance of the ProductService
        /// </summary>
        /// <param name="productRepository">The product repository dependency</param>
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        /// <summary>
        /// Retrieves a product by its unique identifier for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the product</param>
        /// <param name="userId">The user ID who owns the product</param>
        /// <returns>The product DTO if found, null otherwise</returns>
        public async Task<ProductDto?> GetByIdAsync(Guid id, Guid userId)
        {
            var product = await _productRepository.GetByIdAndUserIdAsync(id, userId);
            return product == null ? null : ProductMapper.ToDto(product);
        }

        /// <summary>
        /// Retrieves all products for a specific user
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <returns>A collection of product DTOs</returns>
        public async Task<IEnumerable<ProductDto>> GetAllByUserIdAsync(Guid userId)
        {
            var products = await _productRepository.GetAllByUserIdAsync(userId);
            return ProductMapper.ToDto(products);
        }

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
        /// <exception cref="DomainException">Thrown when the product data is invalid</exception>
        public async Task<ProductDto> CreateAsync(string name, string description, string urlLogo, string apiKey, string assistantId, string realmId, Guid userId)
        {
            var product = new Product(name, description, urlLogo, apiKey, assistantId, realmId, userId);
            await _productRepository.AddAsync(product);
            return ProductMapper.ToDto(product);
        }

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
        /// <exception cref="Exception">Thrown when the product is not found</exception>
        /// <exception cref="DomainException">Thrown when the update data is invalid</exception>
        public async Task UpdateAsync(Guid id, string name, string description, string urlLogo, string apiKey, string assistantId, string realmId, Guid userId)
        {
            var product = await _productRepository.GetByIdAndUserIdAsync(id, userId);
            if (product == null)
                throw new Exception("Product not found");

            product.UpdateDetails(name, description, urlLogo, apiKey, assistantId, realmId);
            await _productRepository.UpdateAsync(product);
        }

        /// <summary>
        /// Deletes a product from the system for a specific user
        /// </summary>
        /// <param name="id">The unique identifier of the product to delete</param>
        /// <param name="userId">The user ID who owns the product</param>
        public async Task DeleteAsync(Guid id, Guid userId)
        {
            await _productRepository.DeleteAsync(id, userId);
        }

        // Legacy methods for backward compatibility (deprecated)
        /// <summary>
        /// Retrieves a product by its unique identifier (deprecated - use GetByIdAsync(id, userId))
        /// </summary>
        /// <param name="id">The unique identifier of the product</param>
        /// <returns>The product DTO if found, null otherwise</returns>
        [Obsolete("Use GetByIdAsync(id, userId) instead")]
        public async Task<ProductDto?> GetByIdAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product == null ? null : ProductMapper.ToDto(product);
        }

        /// <summary>
        /// Retrieves all products from the system (deprecated - use GetAllByUserIdAsync(userId))
        /// </summary>
        /// <returns>A collection of product DTOs</returns>
        [Obsolete("Use GetAllByUserIdAsync(userId) instead")]
        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return ProductMapper.ToDto(products);
        }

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
        /// <exception cref="DomainException">Thrown when the product data is invalid</exception>
        [Obsolete("Use CreateAsync with userId parameter instead")]
        public async Task<ProductDto> CreateAsync(string name, string description, string urlLogo, string apiKey, string assistantId, string realmId)
        {
            throw new NotImplementedException("Use CreateAsync with userId parameter instead");
        }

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
        /// <exception cref="Exception">Thrown when the product is not found</exception>
        /// <exception cref="DomainException">Thrown when the update data is invalid</exception>
        [Obsolete("Use UpdateAsync with userId parameter instead")]
        public async Task UpdateAsync(Guid id, string name, string description, string urlLogo, string apiKey, string assistantId, string realmId)
        {
            throw new NotImplementedException("Use UpdateAsync with userId parameter instead");
        }

        /// <summary>
        /// Deletes a product from the system (deprecated - use DeleteAsync with userId)
        /// </summary>
        /// <param name="id">The unique identifier of the product to delete</param>
        [Obsolete("Use DeleteAsync with userId parameter instead")]
        public async Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException("Use DeleteAsync with userId parameter instead");
        }
    }
}