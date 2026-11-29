using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class AddToCartDto
    {
        [Range(1,int.MaxValue)]
        [DefaultValue("")]
        public int ProductId { get; set; }

        [Range(1,int.MaxValue)]
        [DefaultValue("")]
        public int Quantity { get; set; }
    }
}
