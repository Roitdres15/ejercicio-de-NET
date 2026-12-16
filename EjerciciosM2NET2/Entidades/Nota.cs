using System.ComponentModel.DataAnnotations;

namespace EjercicioM2NET1.Entidades;

public class Nota
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La categoría es obligatoria.")]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(255, ErrorMessage = "El título no puede superar los 255 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El contenido es obligatorio.")]
    public string Contenido { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    // A = Activo, I = Inactivo, N = Eliminado (se maneja solo desde la base de datos)
    public string Estado { get; set; } = "A";
}