using ProductsApi.DTOs;
using ProductsApi.Exceptions;
using ProductsApi.Models;
using ProductsApi.Repositories;

namespace ProductsApi.Services
{
    /// <inheritdoc/>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync(string? search, string? category)
        {
            var products = await _repository.GetAllAsync(search, category);
            return products.Select(ToDto);
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Product with id {id} was not found.");
            return ToDto(product);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var existing = await _repository.GetBySkuAsync(dto.Sku);
            if (existing is not null)
                throw new BadRequestException($"A product with SKU '{dto.Sku}' already exists.");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Sku = dto.Sku,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                Category = dto.Category,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repository.AddAsync(product);
            return ToDto(created);
        }

        public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Product with id {id} was not found.");

            var skuOwner = await _repository.GetBySkuAsync(dto.Sku);
            if (skuOwner is not null && skuOwner.Id != id)
                throw new BadRequestException($"A different product already uses SKU '{dto.Sku}'.");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Sku = dto.Sku;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.Category = dto.Category;
            product.IsActive = dto.IsActive;

            await _repository.UpdateAsync(product);
            return ToDto(product);
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Product with id {id} was not found.");

            await _repository.DeleteAsync(product);
        }

        private static ProductDto ToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Sku = p.Sku,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            Category = p.Category,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }
}
