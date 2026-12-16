using System.ComponentModel.DataAnnotations;

namespace EjercicioM2NET1.Entidades;

public class NotaFiltro : IValidatableObject
{
    public int? CategoriaId { get; set; }
    public string? Titulo { get; set; }
    public string? Contenido { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }

    [RegularExpression("^[AIN]$", ErrorMessage = "El estado debe ser 'A', 'I' o 'N'.")]
    public string? Estado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La página debe ser mayor o igual a 1.")]
    public int Pagina { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int TamanoPagina { get; set; } = 10;

    // Validación que involucra dos campos a la vez
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaInicio.HasValue && FechaFin.HasValue && FechaInicio > FechaFin)
        {
            yield return new ValidationResult(
                "La fecha de inicio no puede ser mayor que la fecha fin.",
                new[] { nameof(FechaInicio), nameof(FechaFin) });
        }
    }
}