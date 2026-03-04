using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces
{
    public interface IRefreshTokenRepository : IRepository<RefreshToken>
    {
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task<IEnumerable<RefreshToken>> GetActiveTokensByUserIdAsync(int userId);
        Task RevokeAllUserTokensAsync(int userId, string revokedByIp);
    }
}