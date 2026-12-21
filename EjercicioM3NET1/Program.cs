using EjercicioM3NET1.Data;
using EjercicioM3NET1.Middleware;
using GestionNotas.Api.Data;
using Microsoft.Data.SqlClient;
using EjercicioM3NET1.Utils;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 1. Controladores + Validación global + Trim automático + Respuestas RFC 9110 en español
builder.Services
    .AddControllers(options => options.Filters.Add<ValidacionGlobalFilter>())
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new TrimStringConverter()))
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = ValidacionGlobal.RespuestaInvalida);

// 2. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Conexión a SQL Server y clases Data (Dapper)
// (Si en tu proyecto ya usas DbConnectionFactory en lugar de IDbConnection directo, conserva esa línea)
builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICategoriaData, CategoriaData>();
builder.Services.AddScoped<INotaData, NotaData>();

// 4. Manejo global de excepciones (captura FK 547 de Notas y errores SQL inesperados)
builder.Services.AddExceptionHandler<ManejadorExcepcionesGlobal>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Importante: va arriba para interceptar las excepciones antes que Swagger/Controllers
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();