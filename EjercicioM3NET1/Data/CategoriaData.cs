using Dapper;
using EjercicioM3NET1.DTOs;
using EjercicioM3NET1.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GestionNotas.Api.Data;


public interface ICategoriaData
{
    Task<IEnumerable<Categoria>> ObtenerAsync(string? nombre);
    Task<Categoria?> ObtenerPorIdAsync(int id);
    Task<int> CrearAsync(string nombre);
    Task<bool> ActualizarAsync(int id, string nombre);
    Task<bool> CambiarEstadoAsync(int id, string estado);
    Task<Categoria?> EliminarAsync(int id);
}

public class CategoriaData :ICategoriaData
{
    private readonly IDbConnection _db;
    public CategoriaData(IDbConnection db)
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
    public Task<Categoria?> ObtenerPorIdAsync(int id)
    {
        return _db.QuerySingleOrDefaultAsync<Categoria>(
            "ObtenerCategoriaPorId",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public Task<int> CrearAsync(string nombre)
    {
        return _db.ExecuteScalarAsync<int>(
            "CrearCategoria",
            new { Nombre = nombre },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ActualizarAsync(int id, string nombre)
    {
        var filas = await _db.ExecuteAsync(
            "ActualizarCategoria",
            new { Id = id, Nombre = nombre },
            commandType: CommandType.StoredProcedure);
        return filas > 0;
    }

    public async Task<bool> CambiarEstadoAsync(int id, string estado)
    {
        var filas = await _db.ExecuteAsync(
            "CambiarEstadoCategoria",
            new { Id = id, Estado = estado },
            commandType: CommandType.StoredProcedure);
        return filas > 0;
    }


    public Task<Categoria?> EliminarAsync(int id)
    {
        return _db.QuerySingleOrDefaultAsync<Categoria>(
            "EliminarCategoria",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }
}