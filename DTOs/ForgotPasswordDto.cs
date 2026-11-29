using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
