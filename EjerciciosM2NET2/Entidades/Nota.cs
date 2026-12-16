using System.ComponentModel.DataAnnotations;

namespace EjercicioM2NET1.Entidades;

public class Nota
{
    public int Id { get; set; }
    public int CategoriaId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public string Estado { get; set; } = "A";
}