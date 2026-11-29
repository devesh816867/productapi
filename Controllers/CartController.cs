using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProductApi.Models;
using ProductApi.Interfaces;
using System.Security.Claims;
using ProductApi.DTOs;
using System.Runtime.InteropServices;
using Asp.Versioning;

namespace ProductApi.Controllers
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion(1.0)]
    [ApiVersion(2.0)]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult>GetCart()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var cart = await _cartService.GetCart(userId);
            return Ok(cart);
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetCartItem(int productId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var cart = await _cartService.GetCartItem(userId, productId);
            return Ok(cart);
        }

        [HttpPost]
        public async Task<IActionResult>AddToCart(AddToCartDto req)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _cartService.AddToCart(userId,req);
            return Ok("product added to cart successfully");
        }

        [HttpPut]
        public async Task<IActionResult>UpdateCart(int productId, int quantity)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _cartService.UpdateCart(userId, productId, quantity);
            return Ok("cart updated");
        }
        [HttpDelete("{productId}")]
        public async Task<IActionResult>RemoveFromCart(int productId,RemoveFromCart req)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _cartService.RemoveFromCart(userId, productId, req.Quantity);
            return Ok("product removed from cart");
        }
        [HttpDelete]
        public async Task<IActionResult>ClearCart()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _cartService.ClearCart(userId);
            return Ok("cart deleted");
        }
    }
}
