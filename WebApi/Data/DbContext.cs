using System.Data;
using Npgsql;

namespace WebApi.Data;

public interface IDbContext
{
    IDbConnection GetConnection();
}
public class DbContext  : IDbContext
{
    private string _connectionString;

    public DbContext(string connectionString)
    {
        _connectionString = connectionString;
    }
    
    public IDbConnection GetConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}