using ProductApi.Interfaces;
using ProductApi.Models;
using ProductApi.Exceptions;
using ProductApi.DTOs;

namespace ProductApi.Service
{
    public class CartService :ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductService _productService;

        public CartService(ICartRepository cartRepository, IProductService productService)
        {
            _cartRepository = cartRepository;
            _productService = productService;
        }

        public async Task<IEnumerable<CartItem>> GetCart(int userId)
        {
            return await _cartRepository.GetCart(userId);
        }
        public async Task<CartItem?>GetCartItem(int userId, int productId)
        {
            return await _cartRepository.GetCartItem(userId, productId);
        }
        public async Task AddToCart(int userId, AddToCartDto req)
        {
            var product = await _productService.GetProduct(req.ProductId);

            if(product == null)
            {
                throw new ApiException("product does not exist",404);
            }
            if (req.Quantity <= 0)
            {
                throw new ApiException("product must be greater than zero",400);
            }
            if (req.Quantity > product.Quantity)
            {
                throw new ApiException("not available",400);
            }
            var existingItem = await _cartRepository.GetCartItem(userId, req.ProductId);
            if (existingItem != null)
            {
                var newQuantity = existingItem.Quantity + req.Quantity;
                if (newQuantity > product.Quantity)
                {
                    throw new ApiException("not enough stock available! please reduce quantity",400);
                }
                await _cartRepository.UpdateCart(userId, req.ProductId, newQuantity);
            }
            else
            {
                if (req.Quantity > product.Quantity)
                {
                    throw new ApiException("not enough stock available! please reduce quantity",400);
                }
            }
            var cartItem = new CartItem
            {
                ProductId = req.ProductId,
                Quantity = req.Quantity
            };

            await _cartRepository.AddToCart(userId, cartItem);
        }
        public async Task UpdateCart(int userId, int productId, int quantity)
        {
            await _cartRepository.UpdateCart(userId, productId, quantity);
        }

        public async Task RemoveFromCart(int userId, int productId, int quantity)
        {
            var cartItem = await _cartRepository.GetCartItem(userId, productId);
            if(quantity ==cartItem.Quantity)
            {
                await _cartRepository.RemoveFromCart(userId, productId);
            }
            else
            {
                await _cartRepository.UpdateCart(userId, productId, cartItem.Quantity - quantity);
            }
        }

        public async Task ClearCart(int userId)
        {
            await _cartRepository.ClearCart(userId);
        }
    }
}
