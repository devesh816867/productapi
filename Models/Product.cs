namespace ProductApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public string? BlobName { get; set; }
        public string FileName { get; set; }
        public string FileContentType { get; set; }
    }
}
