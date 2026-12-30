using System.ComponentModel.DataAnnotations;

namespace OtroEjercicio.DTOs
{
    public class CategoriaRequestDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(40, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 40 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El nombre no puede contener números ni símbolos.")]
        public string Nombre { get; set; } = string.Empty;
    }

    public class CategoriaResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }
}