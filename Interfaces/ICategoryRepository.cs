using ProductApi.Models;
using ProductApi.DTOs;

namespace ProductApi.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetCategories();
        Task<Category?>GetCategory(int id);
        Task<Category?> GetCategoryByName(string name);
        Task CreateCategory(Category category);
        Task UpdateCategory(int id, Category category);
        Task DeleteCategory(int id);

    }
}
