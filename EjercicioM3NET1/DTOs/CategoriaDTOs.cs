using System.ComponentModel.DataAnnotations;

namespace EjercicioM3NET1.DTOs;

public class CategoriaRequestDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(255, ErrorMessage = "El nombre no puede superar los 255 caracteres.")]
    [RegularExpression(
        @"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ]+( [a-zA-ZáéíóúÁÉÍÓÚüÜñÑ]+)*$",
        ErrorMessage = "El nombre solo puede contener letras y un espacio entre palabras.")]
    public string Nombre { get; set; } = string.Empty;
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