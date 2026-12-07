using System. Text.Json. Serialization;
using JobsApi.Data;
using JobsApi. Repositories;

var builder = WebApplication.CreateBuilder(args);

// Inyección de dependencias: ASP.NET Core crea estos objetos
// y se Los entrega a Los constructores que Los piden
builder.Services.AddSingleton<Database>();
builder.Services.AddScoped<JobRepository>();

builder.Services.AddControllers()
.AddJsonOptions(options =>
    // React envia el id como texto ("1") en el PUT; esto permite Leerlo como numero
    options. JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString);

// PENDIENTE: CORS, solo si el frontend LLama a La API sin el proxy de Vite
// PENDIENTE: documentación interactiva (OpenAPI / Swagger)
// PENDIENTE: manejo gLobal de errores (hoy un error de base de datos responde 500)

var app = builder.Build();

app.MapControllers();

app. Run();