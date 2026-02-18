using ProductCatalogApi.Dtos;
using ProductCatalogApi.Models;

namespace ProductCatalogApi.Interfaces 
{
    public interface IProductService
    {
        Task<List<ProductResponseDto>> GetAllAsync(); 
        Task<ProductResponseDto?> GetByIdAsync(Guid id);

        Task<ProductResponseDto> CreateAsync(ProductRequestDto request);

        Task<bool> DeleteAsync(Guid id);
    }
}