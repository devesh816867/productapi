using ProductApi.Models;
using ProductApi.Interfaces;
using ProductApi.DTOs;
using ProductApi.Exceptions;
using Microsoft.AspNetCore.SignalR;
using ProductApi.Hubs;

namespace ProductApi.Service
{
    public class ProductService :IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryService _categoryService;
        private readonly ICacheService _cacheService;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly BlobService _blobService;

        public ProductService(IProductRepository productRepository, ICategoryService categoryService, ICacheService cacheService,IHubContext<NotificationHub> hubContext,BlobService blobService)
        {
            _productRepository = productRepository;
            _categoryService = categoryService;
            _cacheService = cacheService;
            _hubContext = hubContext;
            _blobService = blobService;
        }

        public async Task<IEnumerable<Product>>GetProducts()
        {
            return await _cacheService.GetOrCreateAsync(
                "products:all",
                () => _productRepository.GetProducts());
        }

        public async Task<Product?> GetProduct(int id)
        {
            var key = $"product:{id}";
   
            var cachedProduct = await _cacheService.GetAsync<Product>(key);
            if(cachedProduct != null)
            {
                return cachedProduct;
            }
            //if not found in redis, get from sql server

            var product = await _productRepository.GetProduct(id); 
            if(product == null)
            {
                throw new ApiException("Product does not exist", 404);
            }

            await _cacheService.SetAsync(key, product, TimeSpan.FromMinutes(15));

            return product;
        }

        public async Task <int> CreateProduct(CreateProductRequest request)
        {
            var category = await _categoryService.GetCategoryByName(request.CategoryName);

            //file upload

            string? blobName = null;
            string? fileName = null;
            string? fileContentType = null;

            if (request.File != null)
            {
                blobName = await _blobService.UploadFile(request.File);
                fileName = request.File.FileName;
                fileContentType = request.File.ContentType;
            }

            if (category == null)
            {
                throw new ApiException("category does not exist", 400);
            }
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price,
                Quantity = request.Quantity,
                CategoryId = category.Id,
                BlobName=blobName,
                FileName = fileName,
                FileContentType = fileContentType
            };
            int id = await _productRepository.CreateProduct(product);

            //notification

            var message = $"new product added :{product.Name}";
            await _hubContext.Clients.All.SendAsync("ProductCreated", message);

            await _cacheService.RemoveAsync("products:all");
            return id;
        }
        public async Task <int> UpdateProduct(int id, UpdateProductRequest request)
        {
            var existingProduct = await _productRepository.GetProduct(id);
            if (existingProduct == null)
            {
                throw new ApiException("product not found", 404);
            }

            var category = await _categoryService.GetCategoryByName(request.CategoryName);

            // file upload
     
            string? blobName = existingProduct.BlobName;
            string? fileName = existingProduct.FileName;
            string? fileContentType = existingProduct.FileContentType;
           
            if (request.File != null)
            {
                blobName = await _blobService.UploadFile(request.File);
                fileName = request.File.FileName;
                fileContentType = request.File.ContentType;
            }

            if(category == null)
            {
                throw new ApiException("category does not exist",400);
            }
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price,
                Quantity = request.Quantity,
                CategoryId = category.Id,
                BlobName = blobName,
                FileName = fileName,
                FileContentType = fileContentType
            };
            int productId = await _productRepository.UpdateProduct(id, product);

            //notification

            var message = $"product updated:{product.Name}";
            await _hubContext.Clients.All.SendAsync("ProductUpdated", message);

            await _cacheService.RemoveAsync("products:all");
            await _cacheService.RemoveAsync("product:{id}");
            return productId;
        }
        public async Task<int> DeleteProduct(int id)
        {
            var existingProduct = await _productRepository.GetProduct(id);
            if(existingProduct == null)
            {
                throw new ApiException("product does not exist", 404);
            }

            //deletes blob from azure
            await _blobService.DeleteFile(existingProduct.BlobName);

            //then deletes product from sql database
            int productId = await _productRepository.DeleteProduct(id);

            //notification
            var message = $"product deleted:{existingProduct.Name}";
            await _hubContext.Clients.All.SendAsync("ProductDeleted", message);

            await _cacheService.RemoveAsync("products:all");
            await _cacheService.RemoveAsync("product:{id}");
            return productId;
        }
    }
}
