using Dapper;
using EjercicioM2NET1.Entidades;
using System.Data;

namespace EjercicioM2NET1.Services;

public interface ICategoriaService
{
    Task<IEnumerable<Categoria>> ObtenerAsync(string? nombre);
}

public class CategoriaService : ICategoriaService
{
    private readonly IDbConnection _db;

    public CategoriaService(IDbConnection db)
    {
        _db = db;
    }

    public Task<IEnumerable<Categoria>> ObtenerAsync(string? nombre)
    {
        return _db.QueryAsync<Categoria>(
            "ObtenerCategorias",
            new { Nombre = nombre },
            commandType: CommandType.StoredProcedure);
    }
}