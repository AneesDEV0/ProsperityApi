using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    /// <summary>
    /// Admin-facing read model for user management endpoints (GetAll, GetById).
    /// NOT used for authentication — see RegisterDto, LoginDto, AuthResponseDto.
    /// </summary>
    public class UserDto : BaseDto
    {
        public string? Email { get; set; }
        public string? FullName { get; set; }
    }
}
