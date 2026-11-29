using Dapper;
using Microsoft.Data.SqlClient;
using ProductApi.Interfaces;
using ProductApi.Models;
using System.Data;


namespace ProductApi.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IConfiguration _configuration;

        public CategoryRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private string GetConnectionString()
        {
            return _configuration.GetConnectionString("Defaultconnection");
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryAsync<Category>("GetCategories",commandType:CommandType.StoredProcedure);
        }

        public async Task<Category?>GetCategory(int id)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryFirstOrDefaultAsync<Category>("GetCategory",new { Id = id }, commandType:CommandType.StoredProcedure);
        }

        public async Task<Category?>GetCategoryByName(string name)
        {
            using var connection = new SqlConnection(GetConnectionString());
            return await connection.QueryFirstOrDefaultAsync<Category>("GetCategoryByName", new { Name = name },commandType:CommandType.StoredProcedure);
        }

        public async Task CreateCategory(Category category)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("CreateCategory",commandType:CommandType.StoredProcedure);
        }
        public async Task UpdateCategory(int id, Category category)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("UpdateCategory", new
            {
                Id = id,
                category.Name,
                category.Description
            },commandType:CommandType.StoredProcedure);

        }
        public async Task DeleteCategory(int id)
        {
            using var connection = new SqlConnection(GetConnectionString());
            await connection.ExecuteAsync("DeleteCategory", new { Id = id },commandType:CommandType.StoredProcedure);
        }
    }
}
