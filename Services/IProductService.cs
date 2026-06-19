using ProductsApi.DTOs;

namespace ProductsApi.Services
{
    /// <summary>
    /// Business-logic contract for product operations, sitting between
    /// the controllers and the repository layer.
    /// </summary>
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync(string? search, string? category);
        Task<ProductDto> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(CreateProductDto dto);
        Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto);
        Task DeleteAsync(int id);
    }
}
