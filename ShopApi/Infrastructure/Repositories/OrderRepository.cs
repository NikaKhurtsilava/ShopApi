using Dapper;
using Microsoft.Data.SqlClient;
using ShopApi.Domain.Models;
using System.Data;

namespace ShopApi.Infrastructure.Repositories;

public class OrderRepository
{
    public async Task<int> CreateOrderAsync(Order order, IDbConnection db, IDbTransaction transaction)
    {
        var sql = @"
            INSERT INTO Orders (CreatedAt, TotalPrice)
            VALUES (@CreatedAt, @TotalPrice);
            SELECT CAST(SCOPE_IDENTITY() as int);
        ";

        return await db.QuerySingleAsync<int>(sql, order, transaction);
    }

    public async Task CreateOrderItemsAsync(IEnumerable<OrderItem> items, IDbConnection db, IDbTransaction transaction)
    {
        var sql = @"
            INSERT INTO OrderItems (OrderId, ProductId, Quantity)
            VALUES (@OrderId, @ProductId, @Quantity);
        ";

        await db.ExecuteAsync(sql, items, transaction);
    }
}