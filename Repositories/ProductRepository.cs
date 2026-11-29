using Dapper;
using Microsoft.Data.SqlClient;
using ProductApi.Models;
using ProductApi.Interfaces;
using System.Data;

namespace ProductApi.Repositories
{
    public class ProductRepository :IProductRepository
    {
        private readonly IConfiguration _configuration;

        public ProductRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private string GetConnectionString()
        {
            return _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Product>>GetProducts()
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryAsync<Product>("GetProducts",commandType:CommandType.StoredProcedure);
        }

        public async Task<Product?>GetProduct(int id)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryFirstOrDefaultAsync<Product>("GetProductById",new { Id = id },commandType:CommandType.StoredProcedure);
        }
        public async Task <int> CreateProduct(Product product)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.ExecuteScalarAsync<int>("CreateProduct", new {product.Name,product.Price,product.Quantity,product.CategoryId,product.BlobName,product.FileContentType,product.FileName}, commandType:CommandType.StoredProcedure);
        }
        public async Task<int> UpdateProduct(int id, Product product)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.ExecuteScalarAsync<int>("UpdateProduct", new
            {
                Id = id,
                product.Name,
                product.Price,
                product.Quantity,
                product.CategoryId,
                product.BlobName,
                product.FileName,
                product.FileContentType,   
            }, commandType:CommandType.StoredProcedure);

        }
        public async Task<int> DeleteProduct(int id)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.ExecuteScalarAsync<int>("DeleteProduct", new { Id = id },commandType:CommandType.StoredProcedure);
        }
    }
}
