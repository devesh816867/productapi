using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class Login
    {
        [Required]
        public string UsernameOrEmail { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
