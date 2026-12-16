using EjercicioM2NET1.Entidades;
using EjercicioM2NET1.Services;
using Microsoft.AspNetCore.Mvc;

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
}