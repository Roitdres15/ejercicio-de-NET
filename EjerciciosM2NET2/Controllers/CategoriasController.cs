using EjercicioM2NET1.Entidades;
using EjercicioM2NET1.Services;
using EjercicioM2NET1.Utils;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EjercicioM2NET1.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Categoria>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Categoria>>> ObtenerCategorias([FromQuery] string? nombre)
    {
        return Ok(await _categoriaService.ObtenerAsync(nombre));
    }

    [HttpGet("{id:int:min(1)}", Name = "ObtenerCategoriaPorId")]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Categoria>> ObtenerCategoriaPorId([FromRoute] int id)
    {
        var categoria = await _categoriaService.ObtenerPorIdAsync(id);
        if (categoria is null) return NotFound($"No existe la categoría con id {id}.");
        return Ok(categoria);
    }


    // POST api/categorias
    [HttpPost]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Categoria>> CrearCategoria([FromBody] CategoriaRequest request)
    {
        if (TextoHelper.TieneEspaciosInvalidos(request.Nombre))
            return BadRequest("El nombre no puede tener espacios al inicio, al final ni espacios repetidos.");
        var id = await _categoriaService.CrearAsync(request.Nombre);
        var creada = await _categoriaService.ObtenerPorIdAsync(id);
        return CreatedAtRoute("ObtenerCategoriaPorId", new { id }, creada);
    }

    // PUT api/categorias/1
    [HttpPut("{id:int:min(1)}")]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Categoria>> ActualizarCategoria([FromRoute] int id, [FromBody] CategoriaRequest request)
    {
        var actualizada = await _categoriaService.ActualizarAsync(id, request.Nombre);
        if (!actualizada) return NotFound($"No existe la categoría con id {id}.");

        return Ok(await _categoriaService.ObtenerPorIdAsync(id));
    }

    // PUT api/categorias/1/estado
    [HttpPut("{id:int:min(1)}/estado")]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Categoria>> CambiarEstado([FromRoute] int id, [FromBody] CambiarEstadoRequest request)
    {
        var cambiada = await _categoriaService.CambiarEstadoAsync(id, request.Estado);
        if (!cambiada) return NotFound($"No existe la categoría con id {id} o ya fue eliminada.");

        return Ok(await _categoriaService.ObtenerPorIdAsync(id));
    }

    // DELETE api/categorias/1  (eliminación lógica, devuelve el objeto eliminado)
    [HttpDelete("{id:int:min(1)}")]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Categoria>> EliminarCategoria([FromRoute] int id)
    {
        var eliminada = await _categoriaService.EliminarAsync(id);
        if (eliminada is null) return NotFound($"No existe la categoría con id {id} o ya fue eliminada.");
        return Ok(eliminada);
    }
}