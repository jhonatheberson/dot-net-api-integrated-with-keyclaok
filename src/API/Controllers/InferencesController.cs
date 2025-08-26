using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using API.Requests.Inferences;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize] // Require authentication for all endpoints
    public class InferencesController : ControllerBase
    {
        private readonly IInferenceService _inferencesService;
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public InferencesController(IInferenceService inferencesService, IUserService userService, IJwtService jwtService)
        {
            _inferencesService = inferencesService;
            _userService = userService;
            _jwtService = jwtService;
        }

        /// <summary>
        /// Get all inferences for the authenticated user
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<InferenceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<InferenceDto>>> GetAll()
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var inferences = await _inferencesService.GetAllByUserIdAsync(user.Id);
                return Ok(inferences);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get a inference by id for the authenticated user
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(InferenceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<InferenceDto>> GetById(Guid id)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var inference = await _inferencesService.GetByIdAsync(id, user.Id);
                if (inference == null)
                    return NotFound();

                return Ok(inference);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Create a new inference for the authenticated user
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(InferenceDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<InferenceDto>> Create([FromBody] CreateInferenceRequest request)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var inference = await _inferencesService.CreateAsync(
                    request.Field,
                    request.Value,
                    user.Id);

                return CreatedAtAction(nameof(GetById), new { id = inference.Id }, inference);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Update a inference for the authenticated user
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(InferenceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<InferenceDto>> Update(Guid id, [FromBody] UpdateInferenceRequest request)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var inference = await _inferencesService.UpdateAsync(id, request.Field, request.Value, user.Id);
                return Ok(inference);
            }
            catch (Exception ex)
            {
                if (ex.Message == "Inference not found")
                    return NotFound();

                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Delete a inference for the authenticated user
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
                await _inferencesService.DeleteAsync(id, user.Id);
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