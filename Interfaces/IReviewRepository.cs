using ProductApi.Models;

namespace ProductApi.Interfaces
{
    public interface IReviewRepository
    {
        Task CreateReview(Review review);
        Task<IEnumerable<Review>> GetReviewsByProduct(int productId);
        Task<Review?> GetReviewById(string id);
        Task UpdateReview(string id, Review review);
        Task DeleteReview(string id, int productId);
    }
}
