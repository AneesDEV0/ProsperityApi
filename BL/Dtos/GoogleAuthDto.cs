using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    /// <summary>
    /// Receives the Google ID Token from the React frontend.
    /// Frontend uses @react-oauth/google → useGoogleLogin() to obtain the credential.
    /// </summary>
    public class GoogleAuthDto
    {
        [Required(ErrorMessage = "Google ID token is required")]
        public string IdToken { get; set; } = null!;
    }
}
