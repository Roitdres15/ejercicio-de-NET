using EjercicioM3NET1.Data;
using EjercicioM3NET1.DTOs;
using EjercicioM3NET1.Models;
using EjercicioM3NET1.Utils;
using GestionNotas.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace EjercicioM3NET1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaData _categoriadata;

    public CategoriaController(ICategoriaData categoriaData)
    {
        _categoriadata = categoriaData;
    }

    // GET api/Categoria?nombre=Estu
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Categoria>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<Categoria>>> ObtenerCategorias([FromQuery] string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return Ok(Array.Empty<Categoria>());

        return Ok(await _categoriadata.ObtenerAsync(nombre));
    }
    // GET api/Categoria/1
    [HttpGet("{id}", Name = "ObtenerCategoriaPorId")]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Categoria>> ObtenerCategoriaPorId([FromRoute] int id)
    {
        var categoria = await _categoriadata.ObtenerPorIdAsync(id);
        if (categoria is null)
            return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe la categoría con id {id}."));

        return Ok(categoria);
    }

    // POST api/Categoria
    [HttpPost]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Categoria>> CrearCategoria([FromBody] CategoriaRequestDto request)
    {
        try
        {
            var id = await _categoriadata.CrearAsync(request.Nombre);
            var creada = await _categoriadata.ObtenerPorIdAsync(id);
            return CreatedAtRoute("ObtenerCategoriaPorId", new { id }, creada);
        }
        catch (SqlException ex) when (ex.Number == 50001)
        {
            return Conflict(CrearConflicto(ex.Message));
        }
    }

    // PUT api/Categoria/1
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Categoria>> ActualizarCategoria([FromRoute] int id, [FromBody] CategoriaRequestDto request)
    {
        try
        {
            var actualizada = await _categoriadata.ActualizarAsync(id, request.Nombre);
            if (!actualizada)
                return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe la categoría con id {id}."));

            return Ok(await _categoriadata.ObtenerPorIdAsync(id));
        }
        catch (SqlException ex) when (ex.Number == 50001)
        {
            return Conflict(CrearConflicto(ex.Message));
        }
    }

    // PUT api/Categoria/1/estado
    [HttpPut("{id}/estado")]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Categoria>> CambiarEstado([FromRoute] int id, [FromBody] CambiarEstadoDto request)
    {
        var cambiada = await _categoriadata.CambiarEstadoAsync(id, request.Estado);
        if (!cambiada)
            return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe la categoría con id {id} o ya fue eliminada."));

        return Ok(await _categoriadata.ObtenerPorIdAsync(id));
    }

    // PUT api/Categoria/1/eliminar
    [HttpPut("{id}/eliminar")]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Categoria>> EliminarCategoria([FromRoute] int id)
    {
        var eliminada = await _categoriadata.EliminarAsync(id);
        if (eliminada is null)
            return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe la categoría con id {id} o ya fue eliminada."));

        return Ok(eliminada);
    }

    private ValidationProblemDetails CrearConflicto(string mensaje)
        => new(new Dictionary<string, string[]> { ["Nombre"] = new[] { mensaje } })
        {
            Title = "Registro duplicado.",
            Status = StatusCodes.Status409Conflict,
            Extensions = { ["traceId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        };
}