using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class CreateCategoryDto
    {
        [Required]
        [StringLength(100,MinimumLength =2)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }
    }
}
