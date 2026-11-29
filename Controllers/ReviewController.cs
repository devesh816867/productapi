using Microsoft.AspNetCore.Mvc;
using ProductApi.Interfaces;
using ProductApi.Models;
using ProductApi.DTOs;
using System.Security.Claims;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        [HttpPost]
        public async Task <IActionResult> CreateReview(CreateReviewDto req)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _reviewService.CreateReview(req,userId);
            return Ok("review created successfully");
        }

        [HttpGet("product/{productId}")]
        public async Task <IActionResult>GetReviewsByProduct(int productId)
        {
            var reviews = await _reviewService.GetReviewsByProduct(productId);
            return Ok(reviews);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult>UpdateReview(string id, UpdateReviewDto req) 
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _reviewService.UpdateReview(id, req, userId);
            return Ok("review updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult>DeleteReview(string id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _reviewService.DeleteReview(id, userId);
            return Ok("review deleted successfully");
        }
    }
}
