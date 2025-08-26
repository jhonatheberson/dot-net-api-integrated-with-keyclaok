using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using API.Requests.Products;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize] // Require authentication for all endpoints
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public ProductsController(IProductService productService, IUserService userService, IJwtService jwtService)
        {
            _productService = productService;
            _userService = userService;
            _jwtService = jwtService;
        }

        /// <summary>
        /// Get all products for the authenticated user
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var products = await _productService.GetAllByUserIdAsync(user.Id);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get a product by id for the authenticated user
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ProductDto>> GetById(Guid id)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var product = await _productService.GetByIdAsync(id, user.Id);
                if (product == null)
                    return NotFound();

                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Create a new product for the authenticated user
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var product = await _productService.CreateAsync(
                    request.Name,
                    request.Description,
                    request.URL_Logo,
                    request.api_key,
                    request.assistant_id,
                    request.realm_id,
                    user.Id);

                return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Update a product for the authenticated user
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                await _productService.UpdateAsync(id, request.Name, request.Description, request.URL_Logo, request.api_key, request.assistant_id, request.realm_id, user.Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                if (ex.Message == "Product not found")
                    return NotFound();

                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Delete a product for the authenticated user
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                await _productService.DeleteAsync(id, user.Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get current user information from JWT token
        /// </summary>
        private async Task<UserDto> GetCurrentUserAsync()
        {
            var keycloakId = _jwtService.GetUserId(User);
            var email = _jwtService.GetUserEmail(User);
            var name = _jwtService.GetUserName(User);
            return await _userService.GetOrCreateFromKeycloakAsync(keycloakId, email, name);
        }
    }
}