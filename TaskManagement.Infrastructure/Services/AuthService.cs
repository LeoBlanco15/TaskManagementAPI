using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaskManagement.Core.Constants;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Settings;

namespace TaskManagement.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IPasswordHasher passwordHasher,
            IJwtService jwtService,
            IOptions<JwtSettings> jwtSettings,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }

        public async Task<(User user, string accessToken, string refreshToken, DateTime expiresAt)> LoginAsync(
            string email,
            string password,
            string ipAddress)
        {
            _logger.LogInformation("Login attempt for email: {Email}", email);

            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null || !_passwordHasher.VerifyPassword(password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid login attempt for email: {Email}", email);
                throw new BadRequestException(ErrorMessages.InvalidCredentials);
            }

            if (!user.IsActive)
            {
                _logger.LogWarning("Inactive user login attempt: {Email}", email);
                throw new BadRequestException(ErrorMessages.UserNotActive);
            }

            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshTokenString = _jwtService.GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

            var refreshToken = RefreshToken.Create(
                user.Id,
                refreshTokenString,
                DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                ipAddress
            );

            await _refreshTokenRepository.AddAsync(refreshToken);

            _logger.LogInformation("User logged in successfully: {Email}", email);

            return (user, accessToken, refreshTokenString, expiresAt);
        }

        public async Task<(string accessToken, string refreshToken, DateTime expiresAt)> RefreshTokenAsync(
            string refreshToken,
            string ipAddress)
        {
            _logger.LogInformation("Refresh token attempt from IP: {IpAddress}", ipAddress);

            var token = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

            if (token == null)
            {
                _logger.LogWarning("Invalid refresh token used");
                throw new BadRequestException(ErrorMessages.InvalidRefreshToken);
            }

            if (!token.IsActive())
            {
                if (token.IsRevoked)
                {
                    _logger.LogWarning("Revoked refresh token used for user: {UserId}", token.UserId);
                    throw new BadRequestException(ErrorMessages.RevokedRefreshToken);
                }

                if (token.IsExpired())
                {
                    _logger.LogWarning("Expired refresh token used for user: {UserId}", token.UserId);
                    throw new BadRequestException(ErrorMessages.ExpiredRefreshToken);
                }
            }

            var user = await _userRepository.GetByIdAsync(token.UserId);
            if (user == null || !user.IsActive)
            {
                _logger.LogWarning("User not found or inactive for token refresh: {UserId}", token.UserId);
                throw new BadRequestException(ErrorMessages.UserNotFound);
            }

            // Revoke old token
            token.Revoke(ipAddress);
            await _refreshTokenRepository.UpdateAsync(token);

            // Generate new tokens
            var newAccessToken = _jwtService.GenerateAccessToken(user);
            var newRefreshTokenString = _jwtService.GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

            var newRefreshToken = RefreshToken.Create(
                user.Id,
                newRefreshTokenString,
                DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                ipAddress
            );

            await _refreshTokenRepository.AddAsync(newRefreshToken);

            _logger.LogInformation("Token refreshed successfully for user: {UserId}", user.Id);

            return (newAccessToken, newRefreshTokenString, expiresAt);
        }

        public async Task RevokeTokenAsync(string refreshToken, string ipAddress)
        {
            _logger.LogInformation("Revoking refresh token from IP: {IpAddress}", ipAddress);

            var token = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

            if (token == null)
            {
                _logger.LogWarning("Attempted to revoke invalid token");
                throw new BadRequestException(ErrorMessages.InvalidRefreshToken);
            }

            if (token.IsRevoked)
            {
                _logger.LogWarning("Attempted to revoke already revoked token");
                return;
            }

            token.Revoke(ipAddress);
            await _refreshTokenRepository.UpdateAsync(token);

            _logger.LogInformation("Refresh token revoked successfully");
        }

        public async Task RevokeAllUserTokensAsync(int userId, string ipAddress)
        {
            _logger.LogInformation("Revoking all tokens for user: {UserId}", userId);
            await _refreshTokenRepository.RevokeAllUserTokensAsync(userId, ipAddress);
            _logger.LogInformation("All tokens revoked for user: {UserId}", userId);
        }
    }
}