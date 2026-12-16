using Dapper;
using EjercicioM2NET1.Entidades;

using System.Data;

namespace EjercicioM2NET1.Services;

public interface INotaService
{
    Task<PaginaResult<Nota>> ObtenerAsync(NotaFiltro filtro);
    Task<Nota?> ObtenerPorIdAsync(int id);
    Task<int> CrearAsync(Nota nota);
    Task<bool> ActualizarAsync(Nota nota);
    Task<bool> CambiarEstadoAsync(int id, string estado);
    Task<bool> EliminarAsync(int id);
}

public class NotaService : INotaService
{
    private readonly IDbConnection _db;

    public NotaService(IDbConnection db)
    {
        _db = db;
    }

    // Fila que devuelve el SP: una Nota + el total de registros
    private sealed class NotaFila : Nota
    {
        public int TotalRegistros { get; set; }
    }

    public async Task<PaginaResult<Nota>> ObtenerAsync(NotaFiltro filtro)
    {
        var filas = (await _db.QueryAsync<NotaFila>(
            "ObtenerNotas",
            new
            {
                filtro.CategoriaId,
                filtro.FechaInicio,
                filtro.FechaFin,
                filtro.Titulo,
                filtro.Contenido,
                filtro.Estado,
                filtro.Pagina,
                filtro.TamanoPagina
            },
            commandType: CommandType.StoredProcedure)).ToList();

        return new PaginaResult<Nota>
        {
            Items = filas,
            Pagina = filtro.Pagina,
            TamanoPagina = filtro.TamanoPagina,
            TotalRegistros = filas.Count == 0 ? 0 : filas[0].TotalRegistros
        };
    }

    public Task<Nota?> ObtenerPorIdAsync(int id)
    {
        return _db.QuerySingleOrDefaultAsync<Nota>(
            "ObtenerNotaPorId",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public Task<int> CrearAsync(Nota nota)
    {
        return _db.ExecuteScalarAsync<int>(
            "CrearNota",
            new { nota.CategoriaId, nota.Titulo, nota.Contenido },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ActualizarAsync(Nota nota)
    {
        var filas = await _db.ExecuteAsync(
            "ActualizarNota",
            new { nota.Id, nota.CategoriaId, nota.Titulo, nota.Contenido },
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