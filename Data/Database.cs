using System. Data. Common;
using MySqlConnector;
using Npgsql;

namespace JobsApi.Data;

/// <summary>
/// Abre conexiones hacia MySQL o PostgreSQL segun "DatabaseProvider" en appsettings.json.
/// DevueLve DbConnection (clase base de ADO.NET), asi el resto del codigo no depende del motor.
/// </summary>
public class Database
{
    private readonly string _connectionString;
    public bool IsMySql { get; }
    public Database(IConfiguration configuration)
    {
        var provider = configuration["DatabaseProvider"] ?? "MySql"; // "MySqL" o "PostgreSqL"
        IsMySql = provider == "MySql";
        _connectionString = configuration.GetConnectionString(provider) !;
    }
    public async Task<DbConnection> OpenConnectionAsync()
    {
        DbConnection connection = IsMySql
        ? new MySqlConnection(_connectionString)
        : new NpgsqlConnection(_connectionString);
        
        await connection.OpenAsync();
        return connection;
    }
}