namespace BL.Dtos
{
    /// <summary>
    /// Returned by every auth endpoint that issues tokens:
    /// /register, /login, /google, /refresh
    /// </summary>
    public class AuthResponseDto
    {
        public bool Success { get; set; }

        /// <summary>Short-lived JWT Bearer token — attach as Authorization: Bearer {Token}</summary>
        public string? Token { get; set; }

        /// <summary>Long-lived refresh token — store securely, send to POST /auth/refresh</summary>
        public string? RefreshToken { get; set; }

        /// <summary>UTC time when the access token expires — use to schedule a refresh call</summary>
        public DateTime AccessTokenExpiry { get; set; }

        /// <summary>Basic user info — null when Success is false</summary>
        public UserInfoDto? User { get; set; }

        /// <summary>Error messages — populated only when Success is false</summary>
        public IEnumerable<string>? Errors { get; set; }
    }
}

