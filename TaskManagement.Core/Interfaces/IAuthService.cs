using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces
{
    public interface IAuthService
    {
        Task<(User user, string accessToken, string refreshToken, DateTime expiresAt)> LoginAsync(string email, string password, string ipAddress);
        Task<(string accessToken, string refreshToken, DateTime expiresAt)> RefreshTokenAsync(string refreshToken, string ipAddress);
        Task RevokeTokenAsync(string refreshToken, string ipAddress);
        Task RevokeAllUserTokensAsync(int userId, string ipAddress);
    }
}