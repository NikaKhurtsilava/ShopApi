using Dapper;
using Microsoft.Data.SqlClient;
using ShopApi.Domain.Models;
using System.Collections.Generic;
using System.Data;

namespace ShopApi.Infrastructure.Repositories;

public class ProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        using IDbConnection db = new SqlConnection(_connectionString);

        return db.QueryFirstOrDefault<Product>(
            "SELECT Id, Price FROM Products WHERE Id = @Id",
            new { Id = id }
        );
    }

    public IEnumerable<Product> GetAll()
    {
        using IDbConnection db = new SqlConnection(_connectionString);

        return db.Query<Product>(
            "SELECT Id, Price FROM Products"
        ).ToList();
    }

    public async Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids)
    {
        using IDbConnection db = new SqlConnection(_connectionString);

        return db.Query<Product>(
            "SELECT Id, Price FROM Products WHERE Id IN @Ids",
            new { Ids = ids }
        );
    }
}
