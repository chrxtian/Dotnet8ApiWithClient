using Dotnet8Api.Api.Data;
using Dotnet8Api.Api.DTOs;
using Dotnet8Api.Api.Models;

namespace Dotnet8Api.Api.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
    Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto);
    Task<bool> DeleteProductAsync(int id);
}

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository repository, ILogger<ProductService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        _logger.LogInformation("Retrieving all products");
        var products = await _repository.GetAllAsync();
        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving product with ID: {ProductId}", id);
        var product = await _repository.GetByIdAsync(id);
        return product != null ? MapToDto(product) : null;
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
    {
        _logger.LogInformation("Creating new product: {ProductName}", createProductDto.Name);

        var product = new Product
        {
            Name = createProductDto.Name,
            Description = createProductDto.Description,
            Price = createProductDto.Price,
            StockQuantity = createProductDto.StockQuantity
        };

        var createdProduct = await _repository.CreateAsync(product);
        _logger.LogInformation("Product created with ID: {ProductId}", createdProduct.Id);

        return MapToDto(createdProduct);
    }

    public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
    {
        _logger.LogInformation("Updating product with ID: {ProductId}", id);

        var existingProduct = await _repository.GetByIdAsync(id);
        if (existingProduct == null)
        {
            _logger.LogWarning("Product with ID: {ProductId} not found for update", id);
            return null;
        }

        // Update only the fields that were provided
        if (!string.IsNullOrWhiteSpace(updateProductDto.Name))
            existingProduct.Name = updateProductDto.Name;

        if (!string.IsNullOrWhiteSpace(updateProductDto.Description))
            existingProduct.Description = updateProductDto.Description;

        if (updateProductDto.Price.HasValue)
            existingProduct.Price = updateProductDto.Price.Value;

        if (updateProductDto.StockQuantity.HasValue)
            existingProduct.StockQuantity = updateProductDto.StockQuantity.Value;

        if (updateProductDto.IsActive.HasValue)
            existingProduct.IsActive = updateProductDto.IsActive.Value;

        var updatedProduct = await _repository.UpdateAsync(id, existingProduct);
        if (updatedProduct != null)
        {
            _logger.LogInformation("Product with ID: {ProductId} updated successfully", id);
        }

        return updatedProduct != null ? MapToDto(updatedProduct) : null;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        _logger.LogInformation("Deleting product with ID: {ProductId}", id);

        var result = await _repository.DeleteAsync(id);
        if (result)
        {
            _logger.LogInformation("Product with ID: {ProductId} deleted successfully", id);
        }
        else
        {
            _logger.LogWarning("Product with ID: {ProductId} not found for deletion", id);
        }

        return result;
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,
            IsActive = product.IsActive
        };
    }
}
