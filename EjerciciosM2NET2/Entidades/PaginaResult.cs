namespace EjercicioM2NET1.Entidades
{
    public class PaginaResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int Pagina { get; set; }
        public int TamanoPagina { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPaginas => TamanoPagina == 0 ? 0 : (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina);
    }
}
