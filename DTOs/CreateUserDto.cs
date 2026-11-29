using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class CreateUserDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
