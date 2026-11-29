using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface ICartService
    {
        Task<IEnumerable<CartItem>> GetCart(int userId);
        Task<CartItem?> GetCartItem(int userId, int productId);
        Task AddToCart(int userId, AddToCartDto req);
        Task UpdateCart(int userId, int productId, int quantity);
        Task RemoveFromCart(int userId, int productId,int Quantity);
        Task ClearCart(int userId);
    }
}
