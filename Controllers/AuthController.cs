using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsApi.Common;
using ProductsApi.DTOs;
using ProductsApi.Exceptions;
using ProductsApi.Services;

namespace ProductsApi.Controllers
{
    /// <summary>
    /// Issues JWT access tokens used to authorize write operations on
    /// other endpoints. Replace the hardcoded check with a real user
    /// store (e.g. ASP.NET Identity) before going to production.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _config;

        public AuthController(ITokenService tokenService, IConfiguration config)
        {
            _tokenService = tokenService;
            _config = config;
        }

        /// <summary>
        /// Authenticates a user and returns a JWT bearer token.
        /// Demo credentials are read from configuration (Demo:Username / Demo:Password).
        /// </summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var demoUser = _config["Demo:Username"] ?? "admin";
            var demoPass = _config["Demo:Password"] ?? "admin123";

            if (dto.Username != demoUser || dto.Password != demoPass)
                throw new BadRequestException("Invalid username or password.");

            var token = _tokenService.GenerateToken(dto.Username);
            return Ok(ApiResponse<object>.Ok(new { token, expiresInMinutes = 60 }));
        }
    }
}
