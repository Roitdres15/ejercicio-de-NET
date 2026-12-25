using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using OtroEjercicio.Utils;

namespace OtroEjercicio.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var path = httpContext.Request.Path;

            if (exception is SqlException sqlEx)
            {
                var (status, title, detail) = sqlEx.Number switch
                {
                    50001 or 2601 or 2627 => (
                        StatusCodes.Status409Conflict,
                        "Nombre repetido",
                        "Ya existe un producto con ese nombre."
                    ),
                    50002 => (
                        StatusCodes.Status400BadRequest,
                        "Estado inválido",
                        "El estado enviado no es válido."
                    ),
                    _ => (
                        StatusCodes.Status500InternalServerError,
                        "Error interno del servidor",
                        "Ocurrió un error al procesar la operación."
                    )
                };

                if (status == StatusCodes.Status500InternalServerError)
                    _logger.LogError(exception, "Error de SQL en {Path}", path);

                httpContext.Response.StatusCode = status;
                await httpContext.Response.WriteAsJsonAsync(
                    ProductoHelper.CrearError(status, title, detail, path),
                    cancellationToken
                );
                return true;
            }

            _logger.LogError(exception, "Error inesperado en {Path}", path);

            var problem = ProductoHelper.CrearError(
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                "Ocurrió un error inesperado. Intente nuevamente más tarde.",
                path
            );

            httpContext.Response.StatusCode = problem.Status!.Value;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
    }
}