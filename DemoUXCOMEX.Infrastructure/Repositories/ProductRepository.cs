using DemoUXCOMEX.Domain.Entities;
using DemoUXCOMEX.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Dapper;

namespace DemoUXCOMEX.Infrastructure.Repositories
{
    public class ProductRepository : BaseRepository, IProductRepository
    {
        public ProductRepository(IConfiguration config) : base(config) { }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var conn = Connection();
            return await conn.QueryAsync<Product>("SELECT * FROM Products ORDER BY Name");
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            using var conn = Connection();
            return await conn.QuerySingleOrDefaultAsync<Product>("SELECT * FROM Products WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddAsync(Product entity)
        {
            using var conn = Connection();
            var sql = @"INSERT INTO Products (Name, Description, Price, Stock) VALUES (@Name,@Description,@Price,@Stock);
                        SELECT CAST(SCOPE_IDENTITY() as int);";
            return await conn.QuerySingleAsync<int>(sql, entity);
        }

        public async Task UpdateAsync(Product entity)
        {
            using var conn = Connection();
            await conn.ExecuteAsync("UPDATE Products SET Name=@Name, Description=@Description, Price=@Price, Stock=@Stock WHERE Id=@Id", entity);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = Connection();
            await conn.ExecuteAsync("DELETE FROM Products WHERE Id = @Id", new { Id = id });
        }
    }
}