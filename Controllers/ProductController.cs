using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.Interfaces;
using ProductApi.DTOs;
using Asp.Versioning;
using ProductApi.Service;
using ProductApi.Filters;


namespace ProductApi.Controllers
{
    [ApiController]
    [ApiVersion(1.0)]
    [ApiVersion(2.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    //[Authorize]

    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly BlobService _blobService;
        public ProductController(IProductService productService, BlobService blobService)
        {
            _productService = productService;
            _blobService = blobService;
        }

        [HttpGet]
        [MapToApiVersion(1.0)]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetProducts();
            return Ok(products);
        }

        [HttpGet]
        //for getting data from v2 
        [MapToApiVersion(2.0)]
        public async Task<IActionResult> GetProductsV2()
        {
            var products = await _productService.GetProducts();
            return Ok(new
            {
                totalProducts = products.Count(),
                products
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetProduct(id);
            return Ok(product);
        }

        //[Authorize(Roles ="Admin, StateAdmin, SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductRequest request)
        {
            var id = await _productService.CreateProduct(request);
            var response = new ApiResponse
            {
                Id = id,
                StatusCode = 200,
                Message = "product added successfully"
            };
            return Ok(response);
        }

        //[Authorize(Roles ="Admin, StateAdmidn, SuperAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] UpdateProductRequest request)
        {
            var productId =  await _productService.UpdateProduct(id, request);
            var response = new ApiResponse
            {
                Id = productId,
                StatusCode = 200,
                Message = "product updated successfully"
            };
            return Ok(response);
        }

        //[Authorize(Roles = "Admin,StateAdmin, SuperAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var productId = await _productService.DeleteProduct(id);
            var response = new ApiResponse
            {
                Id = productId,
                StatusCode = 200,
                Message = "product deleted successfully"
            };
            return Ok(response);
        }

        //for downloading files
        [HttpGet("id/download")]

        public async Task<IActionResult> DownloadFile(int id)
        {
            var product = await _productService.GetProduct(id);
            
            if(product == null)
                return NotFound("product not found");

            if (string.IsNullOrEmpty(product.BlobName))
                return NotFound("file not uploaded");

            var stream = await _blobService.DownloadFile(product.BlobName);

            return File(stream,product.FileContentType, product.FileName);          
        }
    }
}
