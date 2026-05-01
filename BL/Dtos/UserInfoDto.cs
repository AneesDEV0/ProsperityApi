namespace BL.Dtos
{
    /// <summary>
    /// Read-only user info returned inside AuthResponseDto and from GET /api/auth/me.
    /// Never contains passwords, claims, or internal identity fields.
    /// </summary>
    public class UserInfoDto
    {
        public string Id { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Role { get; set; }
    }
}
