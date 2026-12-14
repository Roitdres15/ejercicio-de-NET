using Microsoft.AspNetCore.Mvc;

namespace EjercicioM2NET1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
     
        private static readonly List<Libro> _libros = new()
    {
        new Libro { Id = 1, Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez", AñoPublicacion = 1967 },
        new Libro { Id = 2, Titulo = "El amor en los tiempos del cólera", Autor = "Gabriel García Márquez", AñoPublicacion = 1985 },
        new Libro { Id = 3, Titulo = "La ciudad y los perros", Autor = "Mario Vargas Llosa", AñoPublicacion = 1963 },
        new Libro { Id = 4, Titulo = "Rayuela", Autor = "Julio Cortázar", AñoPublicacion = 1963 }
    };
        private static int _siguienteId = 5;

        // GET api/libros  o  api/libros?autor=garcía
        [HttpGet]
        [Route("api/libros")]
        public ActionResult<IEnumerable<Libro>> ObtenerTodosLosLibros([FromQuery] string? autor)
        {
            IEnumerable<Libro> resultado = _libros;

            if (!string.IsNullOrWhiteSpace(autor))
            {
                resultado = resultado.Where(l =>
                    l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(resultado.ToList());
        }

        // GET api/libros/1
        [HttpGet]
        [Route("api/libros/{id}")]
        public ActionResult<Libro> ObtenerLibroPorId([FromRoute] int id)
        {
            var libro = _libros.FirstOrDefault(l => l.Id == id);
            if (libro is null) return NotFound();
            return Ok(libro);
        }

        // POST api/libros
        [HttpPost]
        [Route("api/libros")]
        public ActionResult<Libro> CrearLibro([FromBody] Libro libro)
        {
            libro.Id = _siguienteId++;
            _libros.Add(libro);
            return CreatedAtAction(nameof(ObtenerLibroPorId), new { id = libro.Id }, libro);
        }

        // PUT api/libros/1
        [HttpPut]
        [Route("api/libros/{id}")]
        public ActionResult<Libro> ActualizarLibro([FromRoute] int id, [FromBody] Libro libroActualizado)
        {
            var libro = _libros.FirstOrDefault(l => l.Id == id);
            if (libro is null) return NotFound();

            libro.Titulo = libroActualizado.Titulo;
            libro.Autor = libroActualizado.Autor;
            libro.AñoPublicacion = libroActualizado.AñoPublicacion;

            return Ok(libro);
        }

        // DELETE api/libros/1
        [HttpDelete]
        [Route("api/libros/{id}")]
        public IActionResult EliminarLibro([FromRoute] int id)
        {
            var libro = _libros.FirstOrDefault(l => l.Id == id);
            if (libro is null) return NotFound();

            _libros.Remove(libro);
            return NoContent();
        }
    }
}
