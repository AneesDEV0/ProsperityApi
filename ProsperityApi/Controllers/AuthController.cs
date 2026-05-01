using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Swashbuckle.AspNetCore.Annotations;

namespace ProsperityApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        // ------------------------------------------------------------------
        // POST /api/auth/register
        // ------------------------------------------------------------------
        /// <summary>Register a new user account.</summary>
        /// <remarks>
        /// Returns a JWT access token and a refresh token on success.
        /// Store the refresh token securely — it is needed to rotate access tokens.
        /// </remarks>
        [SwaggerOperation(Summary = "Register User", Description = "Handles initial user registration with email and password, generating the first set of access and refresh tokens.")]
        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _userService.RegisterAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ------------------------------------------------------------------
        // POST /api/auth/login
        // ------------------------------------------------------------------
        /// <summary>Authenticate with email and password.</summary>
        [SwaggerOperation(Summary = "Login User", Description = "Logs in an existing user and provides a new access and refresh token pair.")]
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _userService.LoginAsync(dto);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        // ------------------------------------------------------------------
        // POST /api/auth/google
        // ------------------------------------------------------------------
        /// <summary>
        /// Sign in / register with a Google account.
        /// Send the ID token obtained from <c>@react-oauth/google</c> on the frontend.
        /// </summary>
        [SwaggerOperation(Summary = "Google OAuth Login", Description = "Validates a Google ID token with Google's servers and either signs the user in or automatically registers them, returning standard tokens.")]
        [HttpPost("google")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleAuthDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var device = Request.Headers.UserAgent.ToString();

            var result = await _userService.GoogleLoginAsync(dto, ip, device);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        // ------------------------------------------------------------------
        // POST /api/auth/refresh
        // ------------------------------------------------------------------
        /// <summary>
        /// Rotate tokens. Send the expired access token + the refresh token.
        /// The old refresh token is immediately revoked on use.
        /// </summary>
        [SwaggerOperation(Summary = "Refresh Access Token", Description = "Trades a valid refresh token pair for a new access token and a new refresh token to maintain secure sessions indefinitely.")]
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _userService.RefreshTokenAsync(dto);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        // ------------------------------------------------------------------
        // POST /api/auth/logout
        // ------------------------------------------------------------------
        /// <summary>
        /// Revoke the current session. 
        /// Send the refresh token in the request body to invalidate it.
        /// </summary>
        [SwaggerOperation(Summary = "Logout User", Description = "Invalidates the refresh token on the database so it can no longer be used to generate access tokens.")]
        [HttpPost("logout")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Logout([FromBody] string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return BadRequest(new { message = "Refresh token is required." });

            var revoked = await _userService.LogoutAsync(refreshToken);
            return Ok(new { message = revoked ? "Logged out successfully." : "Session was already ended." });
        }

        // ------------------------------------------------------------------
        // GET /api/auth/me
        // ------------------------------------------------------------------
        /// <summary>
        /// Get the authenticated user's profile.
        /// Requires a valid Bearer token in the Authorization header.
        /// </summary>
        [SwaggerOperation(Summary = "Get Current User", Description = "Fetches the basic user account details (like email and ID) mapped to the bearer token.")]
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(typeof(UserInfoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Me()
        {

            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                       ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(); if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var user = await _userService.GetUserByIdAsync(userId);
            return user is null ? NotFound() : Ok(user);
        }
    }
}
