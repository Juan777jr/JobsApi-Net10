using System.Data.Common;
using JobsApi.Data;
using JobsApi.Models;

namespace JobsApi.Repositories;

/// <summary>
/// Acceso a datos con ADO.NET: cada metodo ejecuta consultas SQL escritas a mano (sin Entity Framework)
/// Los valores siempre se envian como parametros (@nombre) para evitar inyección SQL.
/// </summary>
public class JobRepository(Database db)
{
    // Los columnas van en este orden; ReadJob Las Lee por posición (@ .. 9)
    private const string SelectJobs = """
    SELECT j.id, j.title, j.type, j.description, j.location, j.salary,
        c.name, c.description, c.contact_email, c.contact_phone
FROM jobs j
INNER JOIN companies c ON c.id = j.company_id
""";

    // GET /api/jobs
    public async Task<List<Job>> GetAllAsync(int page, int perPage)
    {
        await using var connection = await db.OpenConnectionAsync();
        await using var command = CreateCommand(connection, SelectJobs + " ORDER BY j.id LIMIT @limit OFFSET @offset");
        AddParameter(command, "@limit", perPage);
        AddParameter(command, "@offset", (page - 1) * perPage);

    var jobs = new List<Job>();
    await using var reader = await command. ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        jobs.Add(ReadJob(reader));
    }
    return jobs;
    }

    // GET /api/jobs/{id}
    public async Task<Job?> GetByIdAsync(int id)
    {
        await using var connection = await db.OpenConnectionAsync();
        await using var command = CreateCommand(connection, SelectJobs + " WHERE j.id = @id");
        AddParameter(command, "@id", id);

        await using var reader = await command. ExecuteReaderAsync();
        return await reader. ReadAsync() ? ReadJob(reader) : null;
    }


    private static DbCommand CreateCommand(DbConnection connection, string sql, DbTransaction? transaction = null)
    {
        var command = connection. CreateCommand();
        command. CommandText = sql;
        command. Transaction = transaction;
        return command;
    }
    
    private static void AddParameter(DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command. Parameters. Add(parameter);
    }

    // Convierte La fila actual del Lector en un objeto Job
    private static Job ReadJob(DbDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Title = reader.GetString(1),
        Type = reader.GetString(2),
        Description = reader.IsDBNull(3) ? null : reader.GetString(3),
        Location = reader.GetString(4),
        Salary = reader.GetString(5),
        Company = new Company
        {
            Name = reader.GetString(6),
            Description = reader.IsDBNull(7) ? null : reader.GetString(7),
            ContactEmail = reader.GetString(8),
            ContactPhone = reader.IsDBNull(9) ? null : reader.GetString(9)
        }
    };
}