using Marketplace.Api.Contracts;
using Marketplace.Api.Domain.Entities;
using Marketplace.Api.Exceptions;
using Marketplace.Api.Repositories;

namespace Marketplace.Api.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);
        return products.Select(ToResponse).ToList();
    }

    public async Task<ProductResponse> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Product not found");
        }

        return ToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
    {
        ValidatePrice(request.Price);
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Stock = request.Stock
        };

        await _repository.AddAsync(product, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(product);
    }

    public async Task<ProductResponse> UpdateAsync(long id, ProductRequest request, CancellationToken cancellationToken = default)
    {
        ValidatePrice(request.Price);
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Product not found");
        }

        product.Name = request.Name;
        product.Price = request.Price;
        product.Stock = request.Stock;

        await _repository.UpdateAsync(product);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(product);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Product not found");
        }

        await _repository.DeleteAsync(product);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private static void ValidatePrice(decimal price)
    {
        if (price < 0)
        {
            throw new BusinessException("Product price cannot be negative");
        }
    }

    private static ProductResponse ToResponse(Product product) =>
        new()
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock
        };
}
