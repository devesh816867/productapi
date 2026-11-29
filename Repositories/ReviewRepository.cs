using Microsoft.Azure.Cosmos;
using ProductApi.Interfaces;
using ProductApi.Models;
using System.Runtime.InteropServices;

namespace ProductApi.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly Container _container;
        
        public ReviewRepository(CosmosClient cosmosClinet , IConfiguration configuration)
        {
            string databaseName = configuration["CosmosDB:DatabaseName"];
            _container = cosmosClinet.GetContainer(databaseName, "Reviews");
        }
        
        public async Task CreateReview(Review review)
        {
            await _container.CreateItemAsync(review, new PartitionKey(review.productId));
        } 
        public async Task<IEnumerable<Review>> GetReviewsByProduct(int productId)
        {
            var query = new QueryDefinition("select *from c where c.productId=@productId").WithParameter("@productId", productId);

            var iterator = _container.GetItemQueryIterator<Review>(query);
            var reviews = new List<Review>();
            while (iterator.HasMoreResults) // checks if cosmos has another page of reviews
            {
                var response = await iterator.ReadNextAsync(); // reads the next page for reviews
                reviews.AddRange(response); // adds up all the reviews
            }
            return reviews;
        }

        public async Task<Review?> GetReviewById(string id)
        {
            var query = new QueryDefinition("select *from c where c.id=@id").WithParameter("@id", id);
            var iterator = _container.GetItemQueryIterator<Review>(query);
            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                var review = response.FirstOrDefault();
                if (review != null)
                {
                    return review;
                }
            }
            return null;
        }
        public async Task UpdateReview(string id, Review review)
        {
            await _container.ReplaceItemAsync(review, id, new PartitionKey(review.productId));
        }
        public async Task DeleteReview(string id, int productId)
        {
            await _container.DeleteItemAsync<Review>(id, new PartitionKey(productId));
        }
    }
}
