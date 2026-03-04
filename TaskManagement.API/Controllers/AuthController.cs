using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.API.DTOs.Auth;
using TaskManagement.API.DTOs.User;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService,
            IMapper mapper,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _mapper = mapper;
            _logger = logger;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginDto loginDto)
        {
            var ipAddress = GetIpAddress();

            var (user, accessToken, refreshToken, expiresAt) = await _authService.LoginAsync(
                loginDto.Email,
                loginDto.Password,
                ipAddress
            );

            var userDto = _mapper.Map<UserResponseDto>(user);

            var response = new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                User = userDto
            };

            return Ok(response);
        }

        // POST: api/auth/refresh-token
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> RefreshToken(RefreshTokenDto refreshTokenDto)
        {
            var ipAddress = GetIpAddress();

            var (accessToken, refreshToken, expiresAt) = await _authService.RefreshTokenAsync(
                refreshTokenDto.RefreshToken,
                ipAddress
            );

            var response = new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                User = null! // We don't return user info on refresh
            };

            return Ok(response);
        }

        // POST: api/auth/revoke-token
        [HttpPost("revoke-token")]
        [Authorize]
        public async Task<IActionResult> RevokeToken(RefreshTokenDto refreshTokenDto)
        {
            var ipAddress = GetIpAddress();
            await _authService.RevokeTokenAsync(refreshTokenDto.RefreshToken, ipAddress);
            return NoContent();
        }

        // POST: api/auth/logout
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout(RefreshTokenDto refreshTokenDto)
        {
            var ipAddress = GetIpAddress();
            await _authService.RevokeTokenAsync(refreshTokenDto.RefreshToken, ipAddress);
            _logger.LogInformation("User logged out from IP: {IpAddress}", ipAddress);
            return NoContent();
        }

        // Helper method to get client IP address
        private string GetIpAddress()
        {
            // Check if behind a proxy
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                return Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim();
            }

            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }
}