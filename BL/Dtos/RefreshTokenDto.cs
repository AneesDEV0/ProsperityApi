using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class RefreshTokenDto
    {
        [Required]
        public string AccessToken { get; set; } = null!;

        [Required]
        public string RefreshToken { get; set; } = null!;
    }
}
