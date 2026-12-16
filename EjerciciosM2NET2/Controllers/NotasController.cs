using EjercicioM2NET1.Entidades;
using EjercicioM2NET1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EjercicioM2NET1.Controllers;

[ApiController]
[Route("api/notas")]
public class NotasController : ControllerBase
{
    private readonly INotaService _notaService;

    public NotasController(INotaService notaService)
    {
        _notaService = notaService;
    }

    // GET api/notas?titulo=&contenido=&fechaInicio=&fechaFin=&categoriaId=&estado=&pagina=1&tamanoPagina=10
    [HttpGet]
    [ProducesResponseType(typeof(PaginaResult<Nota>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginaResult<Nota>>> ObtenerNotas([FromQuery] NotaFiltro filtro)
    {
        return Ok(await _notaService.ObtenerAsync(filtro));
    }

    // GET api/notas/categoria/2
    [HttpGet("categoria/{categoriaId:int:min(1)}")]
    [ProducesResponseType(typeof(PaginaResult<Nota>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginaResult<Nota>>> ObtenerNotasPorCategoria(
        [FromRoute] int categoriaId, [FromQuery] NotaFiltro filtro)
    {
        filtro.CategoriaId = categoriaId;
        return Ok(await _notaService.ObtenerAsync(filtro));
    }

    // GET api/notas/1
    [HttpGet("{id:int:min(1)}", Name = "ObtenerNotaPorId")]
    [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Nota>> ObtenerNotaPorId([FromRoute] int id)
    {
        var nota = await _notaService.ObtenerPorIdAsync(id);
        if (nota is null) return NotFound($"No existe la nota con id {id}.");
        return Ok(nota);
    }

    // POST api/notas
    [HttpPost]
    [ProducesResponseType(typeof(Nota), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Nota>> CrearNota([FromBody] Nota nota)
    {
        var id = await _notaService.CrearAsync(nota);
        var creada = await _notaService.ObtenerPorIdAsync(id);
        return CreatedAtRoute("ObtenerNotaPorId", new { id }, creada);
    }

    // PUT api/notas/1
    [HttpPut("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActualizarNota([FromRoute] int id, [FromBody] Nota nota)
    {
        if (nota.Id != 0 && nota.Id != id)
            return BadRequest("El id de la ruta no coincide con el id de la nota.");

        nota.Id = id;
        var actualizada = await _notaService.ActualizarAsync(nota);
        if (!actualizada) return NotFound($"No existe la nota con id {id}.");

        return NoContent();
    }

    // PATCH api/notas/1/estado   body: { "estado": "I" }
    [HttpPatch("{id:int:min(1)}/estado")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarEstado([FromRoute] int id, [FromBody] CambiarEstadoRequest request)
    {
        var cambiada = await _notaService.CambiarEstadoAsync(id, request.Estado);
        if (!cambiada) return NotFound($"No existe la nota con id {id} o ya fue eliminada.");

        return NoContent();
    }

    // DELETE api/notas/1  (eliminación lógica: Estado = 'N')
    [HttpDelete("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarNota([FromRoute] int id)
    {
        var eliminada = await _notaService.EliminarAsync(id);
        if (!eliminada) return NotFound($"No existe la nota con id {id} o ya fue eliminada.");

        return NoContent();
    }
}