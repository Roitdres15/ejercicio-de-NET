using EjercicioM3NET1.Data;
using EjercicioM3NET1.DTOs;
using EjercicioM3NET1.Models;
using GestionNotas.Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EjercicioM3NET1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotaController : ControllerBase
    {
        private readonly INotaData  _notadata;
        public NotaController(INotaData _notaData)
        {
            _notadata = _notaData;
        }

        [HttpGet]
        [ProducesResponseType(typeof(RespuestaPaginadaDto<Nota>), StatusCodes.Status200OK)]
        public async Task<ActionResult<RespuestaPaginadaDto<Nota>>> ObtenerNotas([FromQuery] NotaFiltroDto filtro)
        {
            var resultado = await _notadata.ObtenerAsync(filtro);
            return Ok(resultado);
        }

        // GET api/notas/categoria/3
        [HttpGet("categoria/{categoriaId:int:min(1)}")]
        [ProducesResponseType(typeof(RespuestaPaginadaDto<Nota>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RespuestaPaginadaDto<Nota>>> ObtenerNotasPorCategoria(
            [FromRoute] int categoriaId,
            [FromQuery] NotaFiltroDto filtro)
        {
            filtro.CategoriaId = categoriaId;
            var resultado = await _notadata.ObtenerAsync(filtro);
            return Ok(resultado);
        }
        // GET api/notas/1
        [HttpGet("{id:int:min(1)}", Name = "ObtenerNotaPorId")]
        [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Nota>> ObtenerNotaPorId([FromRoute] int id)
        {
            var nota = await _notadata.ObtenerPorIdAsync(id);
            if (nota is null) return NotFound($"No existe la nota con id {id}.");
            return Ok(nota);
        }
    }
}
