using System;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using API.Requests.Auth;
using System.Text.Json;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;
        private readonly IKeycloakService _keycloakService;

        public AuthController(IUserService userService, IJwtService jwtService, IKeycloakService keycloakService)
        {
            _userService = userService;
            _jwtService = jwtService;
            _keycloakService = keycloakService;
        }

        /// <summary>
        /// Login with username and password
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { error = "invalid_request", error_description = "Username and password are required" });
                }

                var tokenResponse = await _keycloakService.LoginAsync(request.Username, request.Password);

                if (tokenResponse == null)
                {
                    return Unauthorized(new { error = "authentication_failed", error_description = "Authentication failed" });
                }

                if (!string.IsNullOrEmpty(tokenResponse.Error))
                {
                    return Unauthorized(new { error = tokenResponse.Error, error_description = tokenResponse.ErrorDescription });
                }

                var loginResponse = new LoginResponse
                {
                    AccessToken = tokenResponse.AccessToken,
                    RefreshToken = tokenResponse.RefreshToken,
                    TokenType = tokenResponse.TokenType,
                    ExpiresIn = tokenResponse.ExpiresIn,
                    Scope = tokenResponse.Scope
                };

                return Ok(loginResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "internal_error", error_description = ex.Message });
            }
        }

        /// <summary>
        /// Decode JWT token to see claims
        /// </summary>
        [HttpPost("decode-token")]
        [AllowAnonymous]
        public ActionResult<object> DecodeToken([FromBody] ValidateTokenRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Token))
                {
                    return BadRequest(new { error = "invalid_request", error_description = "Token is required" });
                }

                var parts = request.Token.Split('.');
                if (parts.Length != 3)
                {
                    return BadRequest(new { error = "invalid_token", error_description = "Invalid JWT token format" });
                }

                // Decode the payload (second part)
                var payload = parts[1];
                // Add padding if needed
                payload = payload.PadRight(4 * ((payload.Length + 3) / 4), '=');
                payload = payload.Replace('-', '+').Replace('_', '/');

                var jsonBytes = Convert.FromBase64String(payload);
                var json = System.Text.Encoding.UTF8.GetString(jsonBytes);

                var claims = JsonSerializer.Deserialize<object>(json);

                return Ok(new {
                    claims = claims,
                    rawPayload = json
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "internal_error", error_description = ex.Message });
            }
        }


        /// <summary>
        /// Test endpoint to check if token works with protected endpoint
        /// </summary>
        [HttpPost("test-protected")]
        [Authorize]
        public ActionResult<object> TestProtected()
        {
            try
            {
                var userId = _jwtService.GetUserId(User);
                var email = _jwtService.GetUserEmail(User);
                var name = _jwtService.GetUserName(User);

                return Ok(new {
                    message = "Token is valid and working!",
                    userId = userId,
                    email = email,
                    name = name,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "token_error", error_description = ex.Message });
            }
        }

        /// <summary>
        /// Get current user information
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            try
            {
                var keycloakId = _jwtService.GetUserId(User);
                var email = _jwtService.GetUserEmail(User);
                var name = _jwtService.GetUserName(User);
                var user = await _userService.GetOrCreateFromKeycloakAsync(keycloakId, email, name);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Sync current user information from JWT token
        /// </summary>
        [HttpPost("sync")]
        [Authorize]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> SyncUser()
        {
            try
            {
                var keycloakId = _jwtService.GetUserId(User);
                var email = _jwtService.GetUserEmail(User);
                var name = _jwtService.GetUserName(User);
                var user = await _userService.SyncFromKeycloakAsync(keycloakId, email, name);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get user roles from JWT token
        /// </summary>
        [HttpGet("roles")]
        [Authorize]
        [ProducesResponseType(typeof(string[]), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<string[]> GetRoles()
        {
            try
            {
                var roles = _jwtService.GetRoles(User);
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Check if user has specific role
        /// </summary>
        [HttpGet("has-role/{role}")]
        [Authorize]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<bool> HasRole(string role)
        {
            try
            {
                var hasRole = _jwtService.HasRole(User, role);
                return Ok(hasRole);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Health check endpoint (no authentication required)
        /// </summary>
        [HttpGet("health")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public ActionResult<object> Health()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }
    }

    public class ValidateTokenRequest
    {
        public required string Token { get; set; }
    }
}
