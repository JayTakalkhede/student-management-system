using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.API.Models;
using StudentManagementSystem.API.Models.DTOs;
using StudentManagementSystem.API.Services;

namespace StudentManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            _logger.LogInformation("Login attempt for user: {Username}", loginDto.Username);

            if (!_authService.ValidateCredentials(loginDto.Username, loginDto.Password))
            {
                _logger.LogWarning("Invalid login attempt for user: {Username}", loginDto.Username);
                return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid username or password"));
            }

            var token = _authService.GenerateJwtToken(loginDto.Username);
            _logger.LogInformation("User {Username} logged in successfully", loginDto.Username);

            return Ok(ApiResponse<object>.SuccessResponse(new { token }, "Login successful"));
        }
    }
}
