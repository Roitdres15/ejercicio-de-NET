using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace OtroEjercicio.Utils;

public sealed class TrimStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString()?.Trim(),
            JsonTokenType.Null => null,
            _ => throw new JsonException("El valor debe ser texto.")
        };

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        => writer.WriteStringValue(value?.Trim());
}

public sealed class ValidacionGlobalFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        ValidacionGlobal.ValidarQuery(context.HttpContext.Request.Query, context.ModelState);

        foreach (var key in context.ActionArguments.Keys.ToList())
        {
            var arg = context.ActionArguments[key];
            if (arg is null) continue;

            if (arg is int entero && ValidacionGlobal.EsCampoId(key) && entero < 1)
            {
                context.ModelState.AddModelError(key, $"El campo {key} debe ser un número entero positivo.");
                continue;
            }

            if (arg is string texto)
            {
                context.ActionArguments[key] = texto.Trim();
                continue;
            }

            if (arg.GetType().IsClass)
            {
                foreach (var prop in arg.GetType().GetProperties())
                {
                    if (!prop.CanRead || !prop.CanWrite || prop.GetIndexParameters().Length > 0) continue;
                    if (prop.PropertyType == typeof(string) && prop.GetValue(arg) is string s)
                        prop.SetValue(arg, s.Trim());
                }

                if (arg.GetType().GetProperty("FechaInicio")?.GetValue(arg) is DateTime inicio &&
                    arg.GetType().GetProperty("FechaFin")?.GetValue(arg) is DateTime fin &&
                    inicio > fin)
                {
                    context.ModelState.AddModelError("FechaInicio", "La fecha de inicio no puede ser mayor que la fecha de fin.");
                }
            }
        }

        if (!context.ModelState.IsValid)
            context.Result = new BadRequestObjectResult(
                ValidacionGlobal.CrearError(context.HttpContext, context.ModelState));
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}

public static class ValidacionGlobal
{
    public static IActionResult RespuestaInvalida(ActionContext context)
    {
        ValidarQuery(context.HttpContext.Request.Query, context.ModelState);
        return new BadRequestObjectResult(CrearError(context.HttpContext, context.ModelState));
    }

    public static ValidationProblemDetails CrearError(HttpContext http, ModelStateDictionary modelState)
    {
        var errores = new Dictionary<string, string[]>();

        foreach (var item in modelState)
        {
            if (item.Value.Errors.Count == 0) continue;

            var campo = item.Key.StartsWith("$.") ? item.Key[2..] : item.Key;
            errores[campo] = item.Value.Errors
                .Select(e => Traducir(campo, e.ErrorMessage))
                .Distinct()
                .ToArray();
        }

        return new ValidationProblemDetails(errores)
        {
            Status = StatusCodes.Status400BadRequest,
            Extensions = { ["traceId"] = Activity.Current?.Id ?? http.TraceIdentifier }
        };
    }

    public static ValidationProblemDetails NoEncontrado(HttpContext http, string campo, string mensaje)
        => new(new Dictionary<string, string[]> { [campo] = new[] { mensaje } })
        {
            Title = "Recurso no encontrado.",
            Status = StatusCodes.Status404NotFound,
            Extensions = { ["traceId"] = Activity.Current?.Id ?? http.TraceIdentifier }
        };
    public static ValidationProblemDetails ErrorCampo(HttpContext http, string campo, string mensaje, int status = StatusCodes.Status400BadRequest, string titulo = "Solicitud inválida.")
    => new(new Dictionary<string, string[]> { [campo] = new[] { mensaje } })
    {
        Title = titulo,
        Status = status,
        Extensions = { ["traceId"] = Activity.Current?.Id ?? http.TraceIdentifier }
    };

    public static void ValidarQuery(IQueryCollection query, ModelStateDictionary modelState)
    {
        foreach (var item in query)
        {
            if (!item.Value.Any(string.IsNullOrWhiteSpace)) continue;

            var mensaje = item.Key.Contains("fecha", StringComparison.OrdinalIgnoreCase)
                ? $"El campo {item.Key} debe ser una fecha válida (formato: yyyy-MM-dd)."
                : $"El campo {item.Key} no puede estar vacío ni contener solo espacios.";

            modelState.AddModelError(item.Key, mensaje);
        }
    }

    public static bool EsCampoId(string campo)
        => campo.Equals("id", StringComparison.OrdinalIgnoreCase) ||
           campo.EndsWith("Id", StringComparison.OrdinalIgnoreCase);

    private static string Traducir(string campo, string mensaje)
    {
        if (mensaje.Contains("request body is required", StringComparison.OrdinalIgnoreCase))
            return "El cuerpo de la solicitud es obligatorio.";

        var esErrorTipo = mensaje.Contains("is not valid", StringComparison.OrdinalIgnoreCase) ||
                          mensaje.Contains("could not be converted", StringComparison.OrdinalIgnoreCase);

        if (esErrorTipo && campo.Contains("fecha", StringComparison.OrdinalIgnoreCase))
            return $"El campo {campo} debe ser una fecha válida (formato: yyyy-MM-dd).";

        if (esErrorTipo && EsCampoId(campo))
            return $"El campo {campo} debe ser un número entero positivo.";

        if (esErrorTipo)
            return $"El valor ingresado para {campo} no tiene un formato válido.";

        if (mensaje.Contains("is required", StringComparison.OrdinalIgnoreCase))
            return $"El campo {campo} es obligatorio.";

        return mensaje;
    }
}