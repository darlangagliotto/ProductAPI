using ProductCatalogApi.Data;
using ProductCatalogApi.Models;
using Microsoft.EntityFrameworkCore;
using ProductCatalogApi.Dtos;
using ProductCatalogApi.Interfaces;

namespace ProductCatalogApi.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductCatalogContext _context;
        public ProductService(ProductCatalogContext context)
        {
            _context = context;
        }

        public async Task<List<ProductResponseDto>> GetAllAsync()
        {
            var products =  await _context.Products.ToListAsync();            
            return products.Select(MapToResponse).ToList();
        }

        public async Task<ProductResponseDto?> GetByIdAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            return MapToResponse(product);
        }

        public async Task<ProductResponseDto> CreateAsync(ProductRequestDto request)
        {
            var product = new Product(
                request.Name,
                request.Price,
                request.Description,
                request.Category
            );

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return MapToResponse(product);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        private static ProductResponseDto MapToResponse(Product product) =>
           new ProductResponseDto
           {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Category = product.Category  
           };
    }
}