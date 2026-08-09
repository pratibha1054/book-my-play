using System.ComponentModel.DataAnnotations;

namespace bookmyplay.API.DTOs
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Full Name is required")]
        public string? FullName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string? Role { get; set; }
    }
}
