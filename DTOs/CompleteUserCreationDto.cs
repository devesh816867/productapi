using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class CompleteUserCreationDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
