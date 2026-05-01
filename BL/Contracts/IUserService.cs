using BL.Dtos;

namespace BL.Contracts
{
    public interface IUserService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> GoogleLoginAsync(GoogleAuthDto dto, string? ipAddress = null, string? deviceInfo = null);
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
        Task<bool> LogoutAsync(string refreshToken);
        Task<UserInfoDto?> GetUserByIdAsync(string userId);
        Task<UserInfoDto?> GetUserByEmailAsync(string email);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Guid GetLoggedInUser();
    }
}
