using System.Data;
using Dapper;
using EjercicioM3NET1.DTOs;
using EjercicioM3NET1.Models;

namespace EjercicioM3NET1.Data;

public interface INotaData
{
    Task<RespuestaPaginadaDto<Nota>> ObtenerAsync(NotaFiltroDto filtro, int? categoriaId = null);
    Task<Nota?> ObtenerPorIdAsync(int id);
    Task<int> CrearAsync(NotaRequestDto request);
    Task<bool> ActualizarAsync(int id, NotaRequestDto request);
    Task<bool> CambiarEstadoAsync(int id, string estado);
    Task<bool> EliminarAsync(int id);
}

public class NotaData : INotaData
{
    private readonly IDbConnection _db;

    public NotaData(IDbConnection db)
    {
        _db = db;
    }

    public async Task<RespuestaPaginadaDto<Nota>> ObtenerAsync(NotaFiltroDto filtro, int? categoriaId = null)
    {
        var resultados = (await _db.QueryAsync<NotaConTotalDto>(
            "ObtenerNotas",
            new
            {
                CategoriaId = categoriaId,
                filtro.FechaInicio,
                filtro.FechaFin,
                filtro.Titulo,
                filtro.Contenido,
                Estado = (string?)null,
                //filtro.Pagina,
                //filtro.TamanoPagina
            },
            commandType: CommandType.StoredProcedure)).ToList();

        var total = resultados.FirstOrDefault()?.TotalRegistros ?? 0;

        return new RespuestaPaginadaDto<Nota>
        {
            Items = resultados,
            //Pagina = filtro.Pagina,
            //TamanoPagina = filtro.TamanoPagina,
            TotalRegistros = total
        };
    }

    public Task<Nota?> ObtenerPorIdAsync(int id)
    {
        return _db.QuerySingleOrDefaultAsync<Nota>(
            "ObtenerNotaPorId",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public Task<int> CrearAsync(NotaRequestDto request)
    {
        return _db.ExecuteScalarAsync<int>(
            "CrearNota",
            new
            {
                request.CategoriaId,
                request.Titulo,
                request.Contenido
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ActualizarAsync(int id, NotaRequestDto request)
    {
        var filas = await _db.ExecuteAsync(
            "ActualizarNota",
            new
            {
                Id = id,
                request.CategoriaId,
                request.Titulo,
                request.Contenido
            },
            commandType: CommandType.StoredProcedure);
        return filas > 0;
    }

    public async Task<bool> CambiarEstadoAsync(int id, string estado)
    {
        var filas = await _db.ExecuteAsync(
            "CambiarEstadoNota",
            new { Id = id, Estado = estado },
            commandType: CommandType.StoredProcedure);
        return filas > 0;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var filas = await _db.ExecuteAsync(
            "EliminarNota",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
        return filas > 0;
    }
}