using ProductApi.DTOs;
using ProductApi.Interfaces;
using ProductApi.Models;
using ProductApi.Exceptions;


namespace ProductApi.Service
{
    public class ReviewService :IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }
        public async Task CreateReview(CreateReviewDto req, int userId)
        {
            var review = new Review
            {
                id = Guid.NewGuid().ToString(),
                productId = req.productId,
                rating = req.rating,
                comment = req.comment,
                userId = userId,
            };
            await _reviewRepository.CreateReview(review);
        }
        public async Task <IEnumerable<Review>>GetReviewsByProduct(int productId)
        {
            return await _reviewRepository.GetReviewsByProduct(productId);
        }

        public async Task UpdateReview(string id, UpdateReviewDto req, int userId)
        {
            var review = await _reviewRepository.GetReviewById(id);
            if (review == null)
            {
                throw new ApiException("review not found", 404);
            }
            if (review.userId != userId)
            {
                throw new ApiException("you cannot update this review", 403);
            }
            review.rating = req.rating;
            review.comment = req.comment;
            await _reviewRepository.UpdateReview(id, review);
        }

        public async Task DeleteReview(string id,int userId)
        {
            var review = await _reviewRepository.GetReviewById(id);
            if (review == null)
            {
                throw new ApiException("review not found", 404);
            }
            if(review.userId != userId)
            {
                throw new ApiException("you cannot delete this review", 403);
            }
            await _reviewRepository.DeleteReview(id, review.productId);
        }
    }
}