using ProductApi.Models;
using ProductApi.DTOs;

namespace ProductApi.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProducts();
        Task<Product?> GetProduct(int id);
        Task <int> CreateProduct(CreateProductRequest product);
        Task <int> UpdateProduct(int id, UpdateProductRequest request);
        Task <int> DeleteProduct(int id);

    }
}
