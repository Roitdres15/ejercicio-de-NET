using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtroEjercicio.DTOs;
using OtroEjercicio.Models;
using OtroEjercicio.Repositories.Interdaces;
using OtroEjercicio.Repositories.Interfaces;
using OtroEjercicio.Utils;
namespace OtroEjercicio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _repo;
        private readonly ICategoriaRepository _categoriaRepo;

        public ProductosController(IProductoRepository repo, ICategoriaRepository categoriaRepo)
        {
            _repo = repo;
            _categoriaRepo = categoriaRepo;
        }

        // GET: api/productos?nombre=teclado
       
        [HttpGet]
        //[Authorize]
        [ProducesResponseType(typeof(IEnumerable<ProductoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<ProductoResponseDto>>> Obtener([FromQuery] string? nombre)
        {
            var productos = await _repo.ObtenerAsync(nombre);

            var respuesta = productos.Select(p => new ProductoResponseDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                CategoriaId = p.CategoriaId,  
                Categoria = p.Categoria,
                Precio = p.Precio,
                Stock = p.Stock
            });

            return Ok(respuesta);
        }

        // GET api/Productos/5
        [HttpGet("{id}", Name = "ObtenerProductoPorId")]
        [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductoResponseDto>> ObtenerPorId([FromRoute] int id)
        {
            var producto = await _repo.ObtenerPorIdAsync(id);
            if (producto is null)
                return NotFound(ValidacionGlobal.NoEncontrado(HttpContext, nameof(id), $"No existe el producto con id {id}."));

            return Ok(new ProductoResponseDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                CategoriaId = producto.CategoriaId,
                Categoria = producto.Categoria,
                Precio = producto.Precio,
                Stock = producto.Stock
            });
        }

        // POST api/Productos
        [HttpPost]
        [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ProductoResponseDto>> Crear([FromBody] ProductoRequestDto request)
        {
            var categorias = await _categoriaRepo.ObtenerAsync(null);
            if (!categorias.Any(c => c.Id == request.CategoriaId && c.Estado == "A"))
                return BadRequest(ValidacionGlobal.ErrorCampo(
                    HttpContext, nameof(request.CategoriaId), "La categoría indicada no existe o está inactiva."));

            var id = await _repo.CrearAsync(request);
            var creado = await _repo.ObtenerPorIdAsync(id);

            return CreatedAtRoute("ObtenerProductoPorId", new { id }, new ProductoResponseDto
            {
                Id = creado!.Id,
                Nombre = creado.Nombre,
                CategoriaId = creado.CategoriaId,
                Categoria = creado.Categoria,
                Precio = creado.Precio,
                Stock = creado.Stock
            });
        }

        // PUT api/productos/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Producto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Producto>> ActualizarProducto([FromRoute] int id, [FromBody] ProductoRequestDto request)
        {
            var categorias = await _categoriaRepo.ObtenerAsync(null);
            if (!categorias.Any(c => c.Id == request.CategoriaId && c.Estado == "A"))
                return BadRequest(ValidacionGlobal.ErrorCampo(
                    HttpContext, nameof(request.CategoriaId), "La categoría indicada no existe o está inactiva."));

            var actualizado = await _repo.ActualizarAsync(id, request);
            if (!actualizado)
                return NotFound(ValidacionGlobal.NoEncontrado(
                    HttpContext, nameof(id), $"No existe el producto con id {id} o ya fue eliminado."));

            return Ok(await _repo.ObtenerPorIdAsync(id));
        }

        // PUT api/productos/{id}/eliminar
        [HttpPut("{id}/eliminar")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EliminarProducto([FromRoute] int id)
        {
            var eliminado = await _repo.EliminarAsync(id);
            if (!eliminado)
                return NotFound(ValidacionGlobal.NoEncontrado(
                    HttpContext, nameof(id), $"No existe el producto con id {id} o ya fue eliminado."));

            return Ok(new { status = 200, mensaje = $"El producto con id {id} fue eliminado correctamente." });
        }
    }
}