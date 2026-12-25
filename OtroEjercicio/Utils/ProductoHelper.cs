using Microsoft.AspNetCore.Mvc;
using OtroEjercicio.DTOs;

namespace OtroEjercicio.Utils
{
    public static class ProductoHelper
    {
        public static void LimpiarDatos(ProductoRequestDto dto)
        {
            dto.Nombre = dto.Nombre.Trim();

        }

        public static ProblemDetails CrearError(int status, string title, string detail, string path)
        {
            return new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = path
            };
        }
    }
}