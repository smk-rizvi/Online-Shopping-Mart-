using Microsoft.EntityFrameworkCore;
using ShoppingMartAPI.Data;
using ShoppingMartAPI.Models;
using ShoppingMartAPI.Models.DTOs;

namespace ShoppingMartAPI.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto?> CreateProductAsync(ProductCreateDto createDto);
        Task<ProductDto?> UpdateProductAsync(int id, ProductUpdateDto updateDto);
        Task<bool> DeleteProductAsync(int id);
        Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category);
    }
    
    public class ProductService : IProductService
    {
        private readonly ShoppingMartDbContext _context;
        private readonly ILogger<ProductService> _logger;
        
        public ProductService(ShoppingMartDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }
        
        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            try
            {
                var products = await _context.Products
                    .OrderBy(p => p.Name)
                    .ToListAsync();
                    
                return products.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                return Enumerable.Empty<ProductDto>();
            }
        }
        
        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                return product != null ? MapToDto(product) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by ID {ProductId}", id);
                return null;
            }
        }
        
        public async Task<ProductDto?> CreateProductAsync(ProductCreateDto createDto)
        {
            try
            {
                var product = new Product
                {
                    Name = createDto.Name,
                    Description = createDto.Description,
                    Price = createDto.Price,
                    Stock = createDto.Stock,
                    Category = createDto.Category,
                    ImageUrl = createDto.ImageUrl
                };
                
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                
                return MapToDto(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product with name {ProductName}", createDto.Name);
                return null;
            }
        }
        
        public async Task<ProductDto?> UpdateProductAsync(int id, ProductUpdateDto updateDto)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return null;
                
                if (updateDto.Name != null) product.Name = updateDto.Name;
                if (updateDto.Description != null) product.Description = updateDto.Description;
                if (updateDto.Price.HasValue) product.Price = updateDto.Price.Value;
                if (updateDto.Stock.HasValue) product.Stock = updateDto.Stock.Value;
                if (updateDto.Category != null) product.Category = updateDto.Category;
                if (updateDto.ImageUrl != null) product.ImageUrl = updateDto.ImageUrl;
                
                product.UpdatedAt = DateTime.UtcNow;
                
                await _context.SaveChangesAsync();
                return MapToDto(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product with ID {ProductId}", id);
                return null;
            }
        }
        
        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return false;
                
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product with ID {ProductId}", id);
                return false;
            }
        }
        
        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.Name.Contains(searchTerm) || 
                               (p.Description != null && p.Description.Contains(searchTerm)) ||
                               (p.Category != null && p.Category.Contains(searchTerm)))
                    .OrderBy(p => p.Name)
                    .ToListAsync();
                    
                return products.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products with term {SearchTerm}", searchTerm);
                return Enumerable.Empty<ProductDto>();
            }
        }
        
        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.Category == category)
                    .OrderBy(p => p.Name)
                    .ToListAsync();
                    
                return products.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products by category {Category}", category);
                return Enumerable.Empty<ProductDto>();
            }
        }
        
        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                Category = product.Category,
                ImageUrl = product.ImageUrl,
                CreatedAt = product.CreatedAt
            };
        }
    }
}