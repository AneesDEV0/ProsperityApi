namespace Domain
{
    public class TbRefreshToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Cryptographically random 256-bit token (Base64 encoded)</summary>
        public string Token { get; set; } = null!;

        /// <summary>FK → TbUser (IdentityUser.Id is string)</summary>
        public string UserId { get; set; } = null!;
        public TbUser User { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }

        /// <summary>Set to true on logout or when rotated</summary>
        public bool IsRevoked { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>e.g. "Chrome 124 / Windows 11" — from User-Agent header</summary>
        public string? DeviceInfo { get; set; }

        /// <summary>Client IP address at login time</summary>
        public string? IpAddress { get; set; }
    }
}
