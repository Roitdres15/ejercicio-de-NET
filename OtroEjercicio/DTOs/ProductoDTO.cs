using System.ComponentModel.DataAnnotations;

namespace OtroEjercicio.DTOs
{
    public class ProductoRequestDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "El CategoriaId debe ser un número entero positivo.")]
        public int CategoriaId { get; set; }

        [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor que 0 y no superior a 99999999.99.")]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser igual o mayor que 0")]
        public int Stock { get; set; }
    }

    public class ProductoResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}