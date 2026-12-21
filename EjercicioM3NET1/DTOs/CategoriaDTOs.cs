using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace EjercicioM3NET1.DTOs;

public class CategoriaRequestDto : IValidatableObject
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(255, ErrorMessage = "El nombre no puede superar los 255 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(Nombre) &&
            !Regex.IsMatch(Nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ]+( [a-zA-ZáéíóúÁÉÍÓÚüÜñÑ]+)*$"))
        {
            yield return new ValidationResult(
                "El nombre solo puede contener letras y un espacio entre palabras.",
                new[] { nameof(Nombre) });
        }
    }
}

    public class CambiarEstadoDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^[AI]$", ErrorMessage = "El estado solo puede ser 'A' o 'I'.")]
    public string Estado { get; set; } = string.Empty;
}

public class CategoriaResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}