
using System.Text.Json.Serialization;

namespace ProductApi.Models
{
    public class Review
    {
       
        public string id { get; set; }
      
        public int productId { get; set; }
        public int rating { get; set; }
        public string comment { get; set; }
        public int userId { get; set; }
    }
}
