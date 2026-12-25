using Dapper;
using OtroEjercicio.DTOs;
using OtroEjercicio.Models;
using OtroEjercicio.Repositories.Interdaces;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OtroEjercicio.Repositories.Implementations
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly IDbConnection _db;

        public ProductoRepository(IDbConnection db)
        {
            _db = db;
        }

        public Task<IEnumerable<Producto>> ObtenerAsync(string? filtro)
        {
            return _db.QueryAsync<Producto>(
                "ListarProductos",
                new { Nombre = filtro },
                commandType: CommandType.StoredProcedure);
        }

        public Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return _db.QuerySingleOrDefaultAsync<Producto>(
                "ConsultarProducto",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }

        public  Task<int> CrearAsync(ProductoRequestDto dto)
        {
            return _db.ExecuteScalarAsync<int>(
                "RegistrarProducto",
                new
                {
                    dto.Nombre,
                    dto.CategoriaId,
                    dto.Precio,
                    dto.Stock
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> ActualizarAsync(int id, ProductoRequestDto dto)
        {
            var filas = await _db.ExecuteScalarAsync<int>(
                "ActualizarProducto",
                new
                {
                    Id = id,
                    dto.Nombre,
                    dto.CategoriaId,
                    dto.Precio,
                    dto.Stock
                },
                commandType: CommandType.StoredProcedure);

            return filas > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var filas = await _db.ExecuteAsync(
                "EliminarProducto",
                new { Id = id },
                commandType: CommandType.StoredProcedure);

            return filas > 0;
        }


    }
}
