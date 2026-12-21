using EjercicioM3NET1.Data;
using EjercicioM3NET1.DTOs;
using EjercicioM3NET1.Models;
using EjercicioM3NET1.Utils;
using Microsoft.AspNetCore.Mvc;

namespace EjercicioM3NET1.Controllers;

[ApiController]
[Route("api/notas")]
public class NotaController : ControllerBase
{
    private readonly INotaData _notaData;

    public NotaController(INotaData notaData)
    {
        _notaData = notaData;
    }

    // GET api/notas?titulo=dapper&fechaInicio=2026-12-01
    [HttpGet]
    [ProducesResponseType(typeof(RespuestaPaginadaDto<Nota>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RespuestaPaginadaDto<Nota>>> ObtenerNotas([FromQuery] NotaFiltroDto filtro)
    {
        return Ok(await _notaData.ObtenerAsync(filtro));
    }

    // GET api/notas/categoria/1
    [HttpGet("categoria/{categoriaId}")]
    [ProducesResponseType(typeof(RespuestaPaginadaDto<Nota>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RespuestaPaginadaDto<Nota>>> ObtenerNotasPorCategoria(
        [FromRoute] int categoriaId,
        [FromQuery] NotaFiltroDto filtro)
    {
        return Ok(await _notaData.ObtenerAsync(filtro, categoriaId));
    }

    // GET api/notas/1
    [HttpGet("{id}", Name = "ObtenerNotaPorId")]
    [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Nota>> ObtenerNotaPorId([FromRoute] int id)
    {
        var nota = await _notaData.ObtenerPorIdAsync(id);
        if (nota is null)
            return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe la nota con id {id}."));

        return Ok(nota);
    }

    // POST api/notas
    [HttpPost]
    [ProducesResponseType(typeof(Nota), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Nota>> CrearNota([FromBody] NotaRequestDto request)
    {
        var id = await _notaData.CrearAsync(request);
        var creada = await _notaData.ObtenerPorIdAsync(id);
        return CreatedAtRoute("ObtenerNotaPorId", new { id }, creada);
    }

    // PUT api/notas/1
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Nota>> ActualizarNota([FromRoute] int id, [FromBody] NotaRequestDto request)
    {
        var actualizada = await _notaData.ActualizarAsync(id, request);
        if (!actualizada)
            return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe la nota con id {id} o ya fue eliminada."));

        return Ok(await _notaData.ObtenerPorIdAsync(id));
    }

    // PUT api/notas/1/estado
    [HttpPut("{id}/estado")]
    [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Nota>> CambiarEstado([FromRoute] int id, [FromBody] CambiarEstadoDto request)
    {
        var cambiada = await _notaData.CambiarEstadoAsync(id, request.Estado);
        if (!cambiada)
            return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe la nota con id {id} o ya fue eliminada."));

        return Ok(await _notaData.ObtenerPorIdAsync(id));
    }

    // PUT api/notas/1/eliminar
    [HttpPut("{id}/eliminar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarNota([FromRoute] int id)
    {
        var eliminada = await _notaData.EliminarAsync(id);
        if (!eliminada)
            return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe la nota con id {id} o ya fue eliminada."));

        return Ok(new { status = 200, mensaje = $"La nota con id {id} fue eliminada correctamente." });
    }
}