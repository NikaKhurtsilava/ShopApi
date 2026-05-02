using Microsoft.Data.SqlClient;
using ShopApi.Application.Common;
using ShopApi.Domain.Models;
using ShopApi.Infrastructure.Repositories;
using ShopApi.Presentation.Contracts.Requests;
using ShopApi.Presentation.Contracts.Responses;

namespace ShopApi.Application.Services;

public class OrderService
{
    private readonly ProductRepository _productRepository;
    private readonly OrderRepository _orderRepository;
    private readonly string _connectionString;

    public OrderService(ProductRepository productRepository, OrderRepository orderRepository, IConfiguration configuration)
    {
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<Result<CreateOrderResponse>> CreateOrderAsync(CreateOrderRequest request)
    {
        var productIds = request.Items.Select(i => i.ProductId).ToList();

        var products = (await _productRepository
            .GetByIdsAsync(productIds))
            .ToDictionary(p => p.Id);

        decimal total = 0;

        foreach (var item in request.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
                return Result<CreateOrderResponse>.Failure(
                        $"Product with id {item.ProductId} not found"
                    );
            total += product.Price * item.Quantity;
        }

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var transaction = connection.BeginTransaction();

        try
        {
            var order = new Order
            {
                CreatedAt = DateTime.UtcNow,
                TotalPrice = total
            };

            var orderId = await _orderRepository.CreateOrderAsync(order, connection, transaction);

            var orderItems = request.Items.Select(i => new OrderItem
            {
                OrderId = orderId,
                ProductId = i.ProductId,
                Quantity = i.Quantity
            });

            await _orderRepository.CreateOrderItemsAsync(orderItems, connection, transaction);

            await transaction.CommitAsync();

            return Result<CreateOrderResponse>.Success(new CreateOrderResponse
            {
                TotalPrice = total
            });
        }
        catch
        {
            await transaction.RollbackAsync();

            return Result<CreateOrderResponse>.Failure("Failed to create order");
        }


    }

}
