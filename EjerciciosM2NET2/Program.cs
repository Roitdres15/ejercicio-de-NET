using System.Data;
using System.Data.SqlClient;
using EjercicioM2NET1.Middleware;
using Microsoft.Data.SqlClient;
using EjercicioM2NET1.Services;

var builder = WebApplication.CreateBuilder(args);

// Controladores
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexión a SQL Server (Dapper la abre y la cierra solo)
builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servicios del Ejercicio 2
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<INotaService, NotaService>();

// Manejo global de errores
builder.Services.AddExceptionHandler<ManejadorExcepcionesGlobal>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Debe ir primero para capturar los errores del resto del pipeline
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