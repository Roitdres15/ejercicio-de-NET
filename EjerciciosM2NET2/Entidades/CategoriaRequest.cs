using System.ComponentModel.DataAnnotations;

namespace EjercicioM2NET1.Entidades;

public class CategoriaRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(255, ErrorMessage = "El nombre no puede superar los 255 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}