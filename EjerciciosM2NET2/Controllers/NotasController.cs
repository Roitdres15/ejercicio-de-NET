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

    // GET api/notas?titulo=&contenido=&fechaInicio=&fechaFin=?
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Nota>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<Nota>>> ObtenerNotas([FromQuery] NotaBusqueda busqueda)
    {
        var filtro = new NotaFiltro
        {
            Titulo = busqueda.Titulo,
            Contenido = busqueda.Contenido,
            FechaInicio = busqueda.FechaInicio,
            FechaFin = busqueda.FechaFin,

        };

        
        var resultado = await _notaService.ObtenerAsync(filtro);
        return Ok(resultado.Items);
    }
    // GET api/notas/categoria/2
    [HttpGet("categoria/{categoriaId:int:min(1)}")]
    [ProducesResponseType(typeof(IEnumerable<Nota>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<Nota>>> ObtenerNotasPorCategoria([FromRoute] int categoriaId)
    {
        var filtro = new NotaFiltro
        {
            CategoriaId = categoriaId,
            TamanoPagina = int.MaxValue   
        };
        
        var resultado = await _notaService.ObtenerAsync(filtro);
        return Ok(resultado.Items);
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
    public async Task<ActionResult<Nota>> CrearNota([FromBody] NotaRequest request)
    {
        var nota = new Nota
        {
            CategoriaId = request.CategoriaId,
            Titulo = request.Titulo,
            Contenido = request.Contenido
        };

        var id = await _notaService.CrearAsync(nota);
        var creada = await _notaService.ObtenerPorIdAsync(id);
        return CreatedAtRoute("ObtenerNotaPorId", new { id }, creada);
    }

    // PUT api/notas/1
    [HttpPut("{id:int:min(1)}")]
    [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Nota>> ActualizarNota([FromRoute] int id, [FromBody] NotaRequest request)
    {
        var nota = new Nota
        {
            Id = id,
            CategoriaId = request.CategoriaId,
            Titulo = request.Titulo,
            Contenido = request.Contenido
        };

        var actualizada = await _notaService.ActualizarAsync(nota);
        if (!actualizada) return NotFound($"No existe la nota con id {id}.");

        return Ok(await _notaService.ObtenerPorIdAsync(id));
    }

    // PATCH api/notas/1/estado   body: { "estado": "I" }

    // PUT api/notas/1/estado
    [HttpPut("{id:int:min(1)}/estado")]
    [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Nota>> CambiarEstado([FromRoute] int id, [FromBody] CambiarEstadoRequest request)
    {
        var cambiada = await _notaService.CambiarEstadoAsync(id, request.Estado);
        if (!cambiada) return NotFound($"No existe la nota con id {id} o ya fue eliminada.");

        return Ok(await _notaService.ObtenerPorIdAsync(id));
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