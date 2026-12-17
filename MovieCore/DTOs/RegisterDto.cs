using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class RegisterDto
    {
        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(128, MinimumLength = 12)]
        public string Password { get; set; } = string.Empty;
    }
}
