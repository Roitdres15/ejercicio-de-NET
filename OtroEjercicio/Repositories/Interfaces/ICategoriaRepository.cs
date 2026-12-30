using OtroEjercicio.DTOs;
using OtroEjercicio.Models;

namespace OtroEjercicio.Repositories.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> ObtenerAsync(string? filtro);
        Task<int> CrearAsync(CategoriaRequestDto dto);
    }
}