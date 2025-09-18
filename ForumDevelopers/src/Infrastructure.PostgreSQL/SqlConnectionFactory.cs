using System.Data;
using Application;
using Application.Database;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Infrastructure.PostgreSQL;

public class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly IConfiguration _configuration;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection Create()
    {
        return new NpgsqlConnection(_configuration.GetConnectionString("Database"));
    }
}