using ProductApi.Models;
using ProductApi.Interfaces;
using ProductApi.DTOs;

namespace ProductApi.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await _categoryRepository.GetCategories();
        }
        public async Task<Category?>GetCategory(int id)
        {
            return await _categoryRepository.GetCategory(id);
        }
        public async Task<Category?>GetCategoryByName(string name)
        {
            return await _categoryRepository.GetCategoryByName(name);
        }

        public async Task CreateCategory(CreateCategoryDto req)
        {
            var category = new Category
            {
                Name = req.Name,
                Description = req.Description
            };

            await _categoryRepository.CreateCategory(category);
        }
        public async Task UpdateCategory(int id, UpdateCategoryDto req)
        {
            var category = new Category
            {
                Name = req.Name,
                Description = req.Description
            };

            await _categoryRepository.UpdateCategory(id, category);
        }
        public async Task DeleteCategory(int id)
        {
            await _categoryRepository.DeleteCategory(id);
        }
    }
}
