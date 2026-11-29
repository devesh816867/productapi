using Dapper;
using Microsoft.Data.SqlClient;
using ProductApi.Interfaces;
using ProductApi.Models;
using System.Data;


namespace ProductApi.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly IConfiguration _configuration;
        
        public CartRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private string GetConnectionString()
        {
            return _configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<IEnumerable<CartItem>>GetCart(int userId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryAsync<CartItem>("GetCart", new { UserId = userId },commandType:CommandType.StoredProcedure);
        }

        public async Task AddToCart(int userId, CartItem cartItem)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("AddToCart", new {UserId= userId, cartItem.ProductId, cartItem.Quantity},commandType:CommandType.StoredProcedure);
        }

        public async Task<CartItem?> GetCartItem(int userId, int productId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryFirstOrDefaultAsync<CartItem>("GetCartItem", new { UserId = userId, ProductId = productId },commandType:CommandType.StoredProcedure);
        }

        public async Task UpdateCart(int userId, int productId, int quantity)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("UpdateCart", new { UserId = userId, ProductId =productId, Quantity = quantity },commandType:CommandType.StoredProcedure);
        }

        public async Task RemoveFromCart(int userId, int productId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("RemoveFromCart", new { UserId = userId, ProductId = productId },commandType:CommandType.StoredProcedure);
        }

        public async Task ClearCart(int userId)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("ClearCart", new { UserId = userId },commandType:CommandType.StoredProcedure);
        }
    }
}
