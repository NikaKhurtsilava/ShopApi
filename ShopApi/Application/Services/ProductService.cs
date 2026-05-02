using ShopApi.Application.Common;
using ShopApi.Application.DTOs.Responses;
using ShopApi.Domain.Models;
using ShopApi.Infrastructure.Repositories;

namespace ShopApi.Application.Services;

public class ProductService
{
    private readonly ProductRepository _productRepository;

    public ProductService(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Result<IEnumerable<Product>> GetAllProducts()
    {
        var products = _productRepository.GetAll();
        return Result<IEnumerable<Product>>.Success(products);
    }

    public async Task<Result<ProductResponse>> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return Result<ProductResponse>.Failure($"Product with id {id} not found");

        var response = new ProductResponse
        {
            Id = product.Id,
            Price = product.Price
        };

        return Result<ProductResponse>.Success(response);
    }
}