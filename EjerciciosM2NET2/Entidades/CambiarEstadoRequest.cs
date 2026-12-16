using System.ComponentModel.DataAnnotations;

namespace EjercicioM2NET1.Entidades
    ;

public class CambiarEstadoRequest
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^[AI]$", ErrorMessage = "El estado debe ser 'A' (activo) o 'I' (inactivo).")]
    public string Estado { get; set; } = string.Empty;
}