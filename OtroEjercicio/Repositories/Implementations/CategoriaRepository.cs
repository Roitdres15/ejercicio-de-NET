using Dapper;
using OtroEjercicio.DTOs;
using OtroEjercicio.Models;
using OtroEjercicio.Repositories.Interfaces;
using System.Data;

namespace OtroEjercicio.Repositories.Implementations
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly IDbConnection _db;

        public CategoriaRepository(IDbConnection db)
        {
            _db = db;
        }

        public Task<IEnumerable<Categoria>> ObtenerAsync(string? filtro)
        {
            return _db.QueryAsync<Categoria>(
                "ListarCategorias",
                new { Nombre = filtro },
                commandType: CommandType.StoredProcedure);
        }

        public Task<int> CrearAsync(CategoriaRequestDto dto)
        {
            return _db.ExecuteScalarAsync<int>(
                "RegistrarCategoria",
                new { dto.Nombre },
                commandType: CommandType.StoredProcedure);
        }
    }
}