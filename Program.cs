using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
.AddJsonOptions(options =>
// React envia el id como texto ("1") en el PUT; esto permite Leerlo como numero
options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString);

var app = builder.Build();

app.MapControllers();

app.Run();