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
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaData _categoriadata;

        public CategoriaController(ICategoriaData categoriaData)
        {
            _categoriadata = categoriaData;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Categoria>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<Categoria>>> ObtenerCategorias([FromQuery] string? nombre)
        {
            if (Request.Query.ContainsKey("nombre") && string.IsNullOrWhiteSpace(Request.Query["nombre"]))
            {
                ModelState.AddModelError(nameof(nombre), "Debe ingresar un nombre válido para filtrar.");
                return ValidationProblem(ModelState);
            }

            return Ok(await _categoriadata.ObtenerAsync(nombre));
        }




        [HttpGet("{id:int}", Name = "ObtenerCategoriaPorId")]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Categoria>> ObtenerCategoriaPorId([FromRoute] int id)
        {
            if (id < 1)
            {
                ModelState.AddModelError(nameof(id), "El id debe ser un número entero mayor o igual a 1.");
                return ValidationProblem(ModelState);
            }

            var categoria = await _categoriadata.ObtenerPorIdAsync(id);
            if (categoria is null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Categoría no encontrada",
                    Detail = $"No existe la categoría con id {id}."
                });
            }

            return Ok(categoria);
        }

        // POST api/categorias
        [HttpPost]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Categoria>> CrearCategoria([FromBody] CategoriaRequestDto request)
        {
            /*if (TextoHelper.TieneEspaciosInvalidos(request.Nombre))
                return BadRequest("El nombre no puede tener espacios al inicio, al final ni espacios repetidos.");*/
            var id = await _categoriadata.CrearAsync(request.Nombre);
            var creada = await _categoriadata.ObtenerPorIdAsync(id);
            return CreatedAtRoute("ObtenerCategoriaPorId", new { id }, creada);
        }

        // PUT api/categorias/1
        [HttpPut("{id:int:min(1)}")]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Categoria>> ActualizarCategoria([FromRoute] int id, [FromBody] CategoriaRequestDto request)
        {
            var actualizada = await _categoriadata.ActualizarAsync(id, request.Nombre);
            if (!actualizada) return NotFound($"No existe la categoría con id {id}.");

            return Ok(await _categoriadata.ObtenerPorIdAsync(id));
        }

        // PUT api/categorias/1/estado
        [HttpPut("{id:int:min(1)}/estado")]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Categoria>> CambiarEstado([FromRoute] int id, [FromBody] CambiarEstadoDto request)
        {
            var cambiada = await _categoriadata.CambiarEstadoAsync(id, request.Estado);
            if (!cambiada) return NotFound($"No existe la categoría con id {id} o ya fue eliminada.");

            return Ok(await _categoriadata.ObtenerPorIdAsync(id));
        }

        // PUT api/Categoria/1/eliminar  (eliminación lógica, devuelve el objeto eliminado)
        [HttpPut("{id:int:min(1)}/eliminar")]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Categoria>> EliminarCategoria([FromRoute] int id)
        {
            var eliminada = await _categoriadata.EliminarAsync(id);
            if (eliminada is null)
                return NotFound($"No existe la categoría con id {id} o ya fue eliminada.");

            return Ok(eliminada);
        }
    }
}
