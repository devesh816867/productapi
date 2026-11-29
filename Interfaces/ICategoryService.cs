using ProductApi.Models;
using ProductApi.DTOs;

namespace ProductApi.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetCategories();
        Task<Category?> GetCategory(int id);
        Task<Category?> GetCategoryByName(string name);
        Task CreateCategory(CreateCategoryDto req);
        Task UpdateCategory(int id, UpdateCategoryDto req);
        Task DeleteCategory(int id);    

    }
}
