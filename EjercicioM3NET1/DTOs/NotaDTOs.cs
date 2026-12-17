using System.ComponentModel.DataAnnotations;
using EjercicioM3NET1.Models;

namespace EjercicioM3NET1.DTOs;

public class NotaRequestDto
{
    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "El CategoriaId debe ser mayor a 0.")]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(255, ErrorMessage = "El título no puede superar los 255 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El contenido es obligatorio.")]
    public string Contenido { get; set; } = string.Empty;
}

public class NotaFiltroDto
{
    public int? CategoriaId { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string? Titulo { get; set; }
    public string? Contenido { get; set; }
    public string? Estado { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La página debe ser mayor o igual a 1.")]
    public int Pagina { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int TamanoPagina { get; set; } = 10;
}

public class NotaConTotalDto : Nota
{
    public int TotalRegistros { get; set; }
}

public class RespuestaPaginadaDto<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int Pagina { get; set; }
    public int TamanoPagina { get; set; }
    public int TotalRegistros { get; set; }
}