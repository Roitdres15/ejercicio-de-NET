namespace OtroEjercicio.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Estado { get; set; } = null!;
    }
}
