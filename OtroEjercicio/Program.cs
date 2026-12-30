using Microsoft.Data.SqlClient;
using OtroEjercicio.Middleware;
using OtroEjercicio.Middleware;
using OtroEjercicio.Repositories.Implementations;
using OtroEjercicio.Repositories.Interdaces;
using OtroEjercicio.Repositories.Interfaces;
using OtroEjercicio.Utils;
using System.Data;
var builder = WebApplication.CreateBuilder(args);

// Controladores y Swagger
builder.Services
    .AddControllers(options => options.Filters.Add<ValidacionGlobalFilter>())
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new TrimStringConverter()))
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = ValidacionGlobal.RespuestaInvalida);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexión a SQL Server (IDbConnection)
builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorio
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();

//  Manejo global de errores 
builder.Services.AddExceptionHandler<ManejadorExcepcionesGlobal>();
builder.Services.AddProblemDetails();


builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontAutorizado", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();


app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("FrontAutorizado");
app.UseAuthorization();
app.MapControllers();

app.Run();