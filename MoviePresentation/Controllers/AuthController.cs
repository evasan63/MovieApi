using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using MovieCore.DTOs;
using MovieService.Contracts;

namespace MoviePresentation.Controllers
{
    /// <summary>
    /// Provides user registration and authentication.
    /// </summary>
    [ApiController]
    [ApiVersionNeutral]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <response code="201">
        /// User successfully registered.
        /// </response>
        /// <response code="400">
        /// Invalid registration details.
        /// </response>
        [AllowAnonymous]
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails),
            StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(
            RegisterDto dto)
        {
            await _authService.RegisterAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created);
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token.
        /// </summary>
        /// <response code="200">
        /// Authentication successful.
        /// </response>
        /// <response code="401">
        /// Invalid credentials.
        /// </response>
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType( typeof(ProblemDetails),
            StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResponseDto>> Login(
            LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            return Ok(result);
        }
    }
}
