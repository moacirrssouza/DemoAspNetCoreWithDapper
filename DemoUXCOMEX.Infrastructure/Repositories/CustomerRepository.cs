using DemoUXCOMEX.Domain.Entities;
using DemoUXCOMEX.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Dapper;

namespace DemoUXCOMEX.Infrastructure.Repositories
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        public CustomerRepository(IConfiguration config) : base(config) { }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            using var conn = Connection();
            return await conn.QueryAsync<Customer>("SELECT * FROM Customers ORDER BY Name DESC");
        }
        public async Task<Customer?> GetByIdAsync(int id)
        {
            using var conn = Connection();
            return await conn.QuerySingleOrDefaultAsync<Customer>("SELECT * FROM Customers WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddAsync(Customer entity)
        {
            using var conn = Connection();
            var sql = @"INSERT INTO Customers (Name, Email, Phone, CreatedAt) VALUES (@Name, @Email, @Phone, @CreatedAt);
                        SELECT CAST(SCOPE_IDENTITY() as int);";
            return await conn.QuerySingleAsync<int>(sql, entity);
        }

        public async Task UpdateAsync(Customer entity)
        {
            using var conn = Connection();
            await conn.ExecuteAsync("UPDATE Customers SET Name=@Name, Email=@Email, Phone=@Phone WHERE Id=@Id", entity);
        }

        public async Task<IEnumerable<Customer>> SearchByNameOrEmailAsync(string term)
        {
            using var conn = Connection();
            var q = @"SELECT * FROM Customers WHERE Name LIKE @t OR Email LIKE @t ORDER BY Name";
            return await conn.QueryAsync<Customer>(q, new { t = $"%{term}%" });
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = Connection();
            await conn.ExecuteAsync("DELETE FROM Customers WHERE Id = @Id", new { Id = id });
        }
    }
}