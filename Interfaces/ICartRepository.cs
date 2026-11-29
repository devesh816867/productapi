using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface ICartRepository
    {
        Task<IEnumerable<CartItem>> GetCart(int userId);
        Task<CartItem?> GetCartItem(int userId, int productId);
        Task AddToCart(int userId, CartItem cartItem);
        Task UpdateCart(int userId, int ProductId, int quantity);
        Task RemoveFromCart(int userId, int ProductId);
        Task ClearCart(int userId);
    }
}
