using ProductsApi.Models;

namespace ProductsApi.Repositories
{
    /// <summary>
    /// Data-access contract for products. Keeps EF Core specifics out of
    /// the service/business layer.
    /// </summary>
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(string? search, string? category);
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> GetBySkuAsync(string sku);
        Task<Product> AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
    }
}
