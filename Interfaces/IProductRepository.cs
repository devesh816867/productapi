using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProducts();
        Task<Product?> GetProduct(int id);
        Task <int> CreateProduct(Product product);
        Task <int> UpdateProduct(int id, Product product);
        Task <int> DeleteProduct(int id);
    }
}
