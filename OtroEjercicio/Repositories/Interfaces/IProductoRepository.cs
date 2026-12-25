using Dapper;
using OtroEjercicio.DTOs;
using OtroEjercicio.Models;
using Microsoft.Data.SqlClient;
using OtroEjercicio.Models;
using System.Data;

namespace OtroEjercicio.Repositories.Interdaces
{
    public interface IProductoRepository
    {

        Task<IEnumerable<Producto>> ObtenerAsync(string? filtro);
        Task<Producto?> ObtenerPorIdAsync(int id);
     // Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);
        Task<int> CrearAsync(ProductoRequestDto dto);
        Task<bool> ActualizarAsync(int id, ProductoRequestDto dto); 
  //    Task<bool> CambiarEstadoAsync(int id, string estado);
        Task<bool> EliminarAsync(int id);
    }
}
