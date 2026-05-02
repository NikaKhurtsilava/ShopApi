using ShopApi.Application.Common;
using ShopApi.Infrastructure.Repositories;

namespace ShopApi.Application.Services;

public class PricingService
{
    private readonly ProductRepository _productRepository;

    public PricingService(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<decimal>> CalculateTotalPriceAsync(int productId, int quantity, decimal discountPercentage)
    {
        var product = await _productRepository.GetByIdAsync(productId);

        if (product == null)
            return Result<decimal>.Failure($"Product with id {productId} not found");

        var total = product.Price * quantity * (1 - discountPercentage);

        return Result<decimal>.Success(total);
    }
}
