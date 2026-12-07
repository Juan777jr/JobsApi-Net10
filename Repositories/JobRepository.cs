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

    // Única diferencia de SQL entre motores: como obtener el id recién insertado
    private string WithNewId(string insertSql) =>
    db. IsMySql
    ? insertSql + "; SELECT LAST_INSERT_ID();"
    : insertSql + " RETURNING id;";
    
    private static void AddJobParameters(DbCommand command, Job job)
    {
        AddParameter(command, "@title", job.Title);
        AddParameter(command, "@type", job.Type);
        AddParameter(command, "@description", job.Description);
        AddParameter(command, "@location", job.Location);
        AddParameter(command, "@salary", job.Salary);
    }
    private static void AddCompanyParameters(DbCommand command, Company company)
    {
    AddParameter(command, "@name", company.Name);
    AddParameter(command, "@description", company.Description);
    AddParameter(command, "@email", company.ContactEmail);
    AddParameter(command, "@phone", company.ContactPhone);
    }

    // POST /api/jobs -> 2 INSERT dentro de una transacción
    public async Task<Job> CreateAsync(Job job)
    {
        await using var connection = await db.OpenConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        // 1) Insertar La empresa y obtener su id
        await using var companyCommand = CreateCommand(connection, WithNewId("""
            INSERT INTO companies (name, description, contact_email, contact_phone)
            VALUES (@name, @description, @email, @phone)
            """), transaction);
        AddCompanyParameters(companyCommand, job. Company) ;
        var companyId = Convert. ToInt32(await companyCommand.ExecuteScalarAsync());

        // 2) Insertar el empLeo apuntando a esa empresa
        await using var jobCommand = CreateCommand(connection, WithNewId("""
        INSERT INTO jobs (title, type, description, location, salary, company_id)
        VALUES (@title, @type, @description, @location, @salary, @companyId)
        """), transaction);
        AddJobParameters(jobCommand, job);
        AddParameter(jobCommand, "@companyId", companyId);
        job. Id = Convert. ToInt32(await jobCommand. ExecuteScalarAsync());

        // Si algo falla antes de esta Linea, La transaccion se deshace sola al cerrarse (no hay Commit)
        await transaction.CommitAsync();
        return job;
    }

    // PUT /api/jobs/{id} -> devuelve folse si el empleo no existe
    public async Task<bool> UpdateAsync(int id, Job job)
    {
        await using var connection = await db.OpenConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        await using var jobCommand = CreateCommand(connection, """
            UPDATE jobs
            SET title = @title, type = @type, description = @description,
                location = @location, salary = @salary
            WHERE id = @id
            """, transaction);
        AddJobParameters(jobCommand, job);
        AddParameter(jobCommand, "@id", id);
        var rows = await jobCommand. ExecuteNonQueryAsync();
        if (rows == 0) return false;

        await using var companyCommand = CreateCommand(connection,"""
            UPDATE companies
            SET name = @name, description = @description,
                contact_email = @email, contact_phone = @phone
            WHERE id = (SELECT company_id FROM jobs WHERE id = @id)
            """, transaction);
        AddCompanyParameters(companyCommand, job. Company) ;
        AddParameter(companyCommand, "@id", id);
        await companyCommand. ExecuteNonQueryAsync();

        await transaction. CommitAsync();
        job. Id = id;
        return true;
    }

    // DELETE /api/jobs/{id} -> devuelve folse si el empleo no existe
    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = await db.OpenConnectionAsync();
        await using var command = CreateCommand(connection, 
        "DELETE FROM jobs WHERE id = (SELECT id FROM jobs WHERE id = @id)");
        AddParameter(command, "@id", id);
        return await command. ExecuteNonQueryAsync() > 0;
    }
}