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
            var resultado = await _notadata.ObtenerAsync(filtro, categoriaId);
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

        // POST api/notas
        [HttpPost]
        [ProducesResponseType(typeof(Nota), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Nota>> CrearNota([FromBody] NotaRequestDto request)
        {
            var id = await _notadata.CrearAsync(request);
            var creada = await _notadata.ObtenerPorIdAsync(id);
            return CreatedAtRoute("ObtenerNotaPorId", new { id }, creada);
        }

        // PUT api/notas/1
        [HttpPut("{id:int:min(1)}")]
        [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Nota>> ActualizarNota([FromRoute] int id, [FromBody] NotaRequestDto request)
        {
            var actualizada = await _notadata.ActualizarAsync(id, request);
            if (!actualizada)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nota no encontrada",
                    Detail = $"No existe la nota con id {id} o ya fue eliminada."
                });
            }

            return Ok(await _notadata.ObtenerPorIdAsync(id));
        }

        // PUT api/notas/1/estado
        [HttpPut("{id:int:min(1)}/estado")]
        [ProducesResponseType(typeof(Nota), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Nota>> CambiarEstado([FromRoute] int id, [FromBody] CambiarEstadoDto request)
        {
            var cambiada = await _notadata.CambiarEstadoAsync(id, request.Estado);
            if (!cambiada)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nota no encontrada",
                    Detail = $"No existe la nota con id {id} o ya fue eliminada."
                });
            }

            return Ok(await _notadata.ObtenerPorIdAsync(id));
        }

        // PUT api/notas/1/eliminar
        [HttpPut("{id:int:min(1)}/eliminar")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> EliminarNota([FromRoute] int id)
        {
            var eliminada = await _notadata.EliminarAsync(id);
            if (!eliminada)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nota no encontrada",
                    Detail = $"No existe la nota con id {id} o ya fue eliminada."
                });
            }

            return Ok(new { status = 200, mensaje = $"La nota con id {id} fue eliminada correctamente." });
        }
    }
}
