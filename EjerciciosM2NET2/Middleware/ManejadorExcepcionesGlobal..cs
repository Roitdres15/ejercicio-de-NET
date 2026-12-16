using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace EjercicioM2NET1.Middleware;

public class ManejadorExcepcionesGlobal : IExceptionHandler
{
    private readonly ILogger<ManejadorExcepcionesGlobal> _logger;

    public ManejadorExcepcionesGlobal(ILogger<ManejadorExcepcionesGlobal> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Error no controlado: {Mensaje}", exception.Message);

        var (status, titulo, detalle) = exception switch
        {
            // 547 = violación de llave foránea (la categoría no existe)
            SqlException { Number: 547 } => (
                StatusCodes.Status400BadRequest,
                "Referencia inválida",
                "La categoría indicada no existe."),

            SqlException => (
                StatusCodes.Status503ServiceUnavailable,
                "Error de base de datos",
                "No se pudo completar la operación en la base de datos."),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Error interno",
                "Ocurrió un error inesperado.")
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = titulo, Detail = detalle },
            cancellationToken);

        return true; // true = el error ya fue atendido
    }
}