using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class ResetPasswordDto
    {
        [Required]
        public string ResetToken { get; set; }

        [Required]
        [StringLength(100,MinimumLength =3)]
        public string NewPassword { get; set; }
    }
}
