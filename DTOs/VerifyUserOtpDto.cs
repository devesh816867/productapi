using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class VerifyUserOtpDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Otp { get; set; }
    }
}
