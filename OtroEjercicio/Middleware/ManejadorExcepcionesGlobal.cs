using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace OtroEjercicio.Middleware;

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
            // 50001 = error propio de los procedimientos 
            SqlException { Number: 50001 } ex => (
                StatusCodes.Status409Conflict,
                "Registro duplicado",
                ex.Message),

            // 547 = llave foránea 
            SqlException { Number: 547 } => (
                StatusCodes.Status400BadRequest,
                "Referencia inválida",
                "La categoría indicada no existe."),
           
            SqlException { Number: 50003 } ex => (
                StatusCodes.Status400BadRequest,
                "Categoría inválida",
                ex.Message),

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

        return true;
    }
}