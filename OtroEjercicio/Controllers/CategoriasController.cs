using Microsoft.AspNetCore.Mvc;
using OtroEjercicio.DTOs;
using OtroEjercicio.Repositories.Interfaces;

namespace OtroEjercicio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _repo;

        public CategoriasController(ICategoriaRepository repo)
        {
            _repo = repo;
        }

        // GET api/categorias
        // GET api/categorias?nombre=Elec
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoriaResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> Obtener([FromQuery] string? nombre)
        {
            var categorias = await _repo.ObtenerAsync(nombre);

            var respuesta = categorias.Select(c => new CategoriaResponseDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Estado = c.Estado
            });

            return Ok(respuesta);
        }

        // POST api/categorias
        [HttpPost]
        [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CategoriaResponseDto>> Crear([FromBody] CategoriaRequestDto request)
        {
            var id = await _repo.CrearAsync(request);

            var creada = new CategoriaResponseDto
            {
                Id = id,
                Nombre = request.Nombre,
                Estado = "A"
            };

            return StatusCode(StatusCodes.Status201Created, creada);
        }
    }
}