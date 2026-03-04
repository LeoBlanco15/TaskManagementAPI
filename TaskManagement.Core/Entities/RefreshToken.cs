namespace TaskManagement.Core.Entities
{
    public class RefreshToken : BaseEntity
    {
        public string Token { get; private set; }
        public int UserId { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public bool IsRevoked { get; private set; }
        public string? RevokedByIp { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public string CreatedByIp { get; private set; }

        // Navigation property
        public User User { get; private set; }

        private RefreshToken()
        {
            Token = string.Empty;
            CreatedByIp = string.Empty;
            User = null!;
        }

        public static RefreshToken Create(int userId, string token, DateTime expiresAt, string createdByIp)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("Token cannot be empty", nameof(token));

            if (expiresAt <= DateTime.UtcNow)
                throw new ArgumentException("Expiration date must be in the future", nameof(expiresAt));

            return new RefreshToken
            {
                UserId = userId,
                Token = token,
                ExpiresAt = expiresAt,
                CreatedByIp = createdByIp,
                IsRevoked = false
            };
        }

        public void Revoke(string revokedByIp)
        {
            IsRevoked = true;
            RevokedByIp = revokedByIp;
            RevokedAt = DateTime.UtcNow;
            MarkAsUpdated();
        }

        public bool IsExpired() => DateTime.UtcNow >= ExpiresAt;

        public bool IsActive() => !IsRevoked && !IsExpired();
    }
}