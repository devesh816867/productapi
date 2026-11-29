using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace ProductApi.DTOs
{
    public class Register
    {
        [Required]
        [StringLength(100,MinimumLength =3)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100,MinimumLength =3)]
        public string Password { get; set; }
    }
}
