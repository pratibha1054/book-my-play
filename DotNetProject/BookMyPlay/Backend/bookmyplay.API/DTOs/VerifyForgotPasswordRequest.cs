using System.ComponentModel.DataAnnotations;

namespace bookmyplay.API.DTOs
{
    public class VerifyForgotPasswordRequest
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Captcha is required")]
        public string? EnteredCaptcha { get; set; }

        [Required(ErrorMessage = "Generated captcha is required")]
        public string? GeneratedCaptcha { get; set; }
    }
}
