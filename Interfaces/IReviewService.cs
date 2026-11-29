using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IReviewService
    {
        Task CreateReview(CreateReviewDto req, int userId);
        Task<IEnumerable<Review>> GetReviewsByProduct(int productId);
        Task UpdateReview(string id, UpdateReviewDto req, int userId);
        Task DeleteReview(string id, int userId);
    }
}
