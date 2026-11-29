using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class CreateProductRequest
    {
        [Required]
        [StringLength(100,MinimumLength =2)]
        [DefaultValue("")]
        public string Name { get; set; }

        [Range(1,double.MaxValue)]
        [DefaultValue("")]
        public double Price { get; set; }

        [Range(1,int.MaxValue)]
        [DefaultValue("")]
        public int Quantity { get; set; }

        [Required]
        [DefaultValue("")]
        public string CategoryName { get; set; }
        public IFormFile? File { get; set; }

    }
}
