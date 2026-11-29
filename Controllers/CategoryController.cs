using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProductApi.Models;
using ProductApi.Interfaces;
using ProductApi.DTOs;
using Asp.Versioning;

namespace ProductApi.Controllers
{
    //[Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion(1.0)]
    [ApiVersion(2.0)]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public  CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryService.GetCategories();
            return Ok(categories);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult>GetCategory(int id)
        {
            var category = await _categoryService.GetCategory(id);
            if (category == null)
            {
                return null;
            }
            return Ok(category);
        }

        [Authorize(Roles ="Admin, SuperAdmin,StateAdmin")]
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto req)
        {
            await _categoryService.CreateCategory(req);
            return Ok();
        }

        [Authorize(Roles = "Admin, SuperAdmin, StateAdmin")]
        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateCategory(int id, UpdateCategoryDto req)
        {
            await _categoryService.UpdateCategory(id, req);
            return Ok();
        }

        [Authorize(Roles ="Admin, SuperAdmin, StateAdmin")]
        [HttpDelete]

        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _categoryService.DeleteCategory(id);
            return Ok();
        }
        
    }
}
