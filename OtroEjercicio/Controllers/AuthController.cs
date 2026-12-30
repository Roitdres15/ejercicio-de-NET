using Microsoft.AspNetCore.Mvc;
using OtroEjercicio.DTOs;
using OtroEjercicio.Repositories.Interdaces;
using OtroEjercicio.Servicio;
using OtroEjercicio.Utils;

namespace OtroEjercicio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _repo;
        private readonly JwtServicio _jwtServicio;

        public AuthController(IUsuarioRepository repo,JwtServicio jwtServicio)
        {
            _repo = repo;
            
           _jwtServicio = jwtServicio;
        }

        // POST api/auth/registro
        [HttpPost("registro")]
        [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<UsuarioResponseDto>> Registro([FromBody] RegistroUsuarioRequestDto request)
        {
            // Genera el hash con salt automático incluido
            var contrasenaHash = BCrypt.Net.BCrypt.HashPassword(request.Contrasena);

            var id = await _repo.RegistrarAsync(request.NombreUsuario, contrasenaHash);

            var respuesta = new UsuarioResponseDto
            {
                Id = id,
                NombreUsuario = request.NombreUsuario,
                Estado = "A",
                FechaCreacion = DateTime.Now
            };

            return StatusCode(StatusCodes.Status201Created, respuesta);
        }

        // POST api/auth/login
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            var usuario = await _repo.ObtenerPorNombreAsync(request.NombreUsuario);

            // Verificación segura: mismo mensaje genérico si no existe o si falla la contraseña
            if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Contrasena, usuario.ContrasenaHash))
            {
                return Unauthorized(ValidacionGlobal.ErrorCampo(
                    HttpContext,
                    "Credenciales",
                    "Usuario o contraseña incorrectos.",
                    StatusCodes.Status401Unauthorized,
                    "No autorizado."));
            }

            // Aquí es donde luego reemplazas por el token JWT real
            var respuesta = new LoginResponseDto
            {
                Token = _jwtServicio.GenerarToken(usuario),
                NombreUsuario = usuario.NombreUsuario
            };

            return Ok(respuesta);
        }
    }
}