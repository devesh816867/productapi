using ProductApi.Models;
using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class CreateReviewDto
    {
        public int productId { get; set; }

        [Range(1,5)]
        public int rating { get; set; }

        [Required]
        public string comment { get; set; }
    }
}
