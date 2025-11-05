using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DemoUXCOMEX.Infrastructure.Repositories;

public abstract class BaseRepository
{
    private readonly string _connectionString;
    protected BaseRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    protected IDbConnection Connection() => new SqlConnection(_connectionString);
}