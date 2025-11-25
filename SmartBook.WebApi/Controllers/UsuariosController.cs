using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Usuarios.Request;
using SmartBook.Domain.Dtos.Usuarios.Responses;

namespace SmartBook.WebApi.Controllers
{
    [Route("api/Usuarios")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;

        public UsuariosController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost]
        public async Task<ActionResult> Crear(CrearUsuarioRequest request)
        {
            var usuarioCreado = await _usuarioService.Crear(request);
            return Created(string.Empty, usuarioCreado);
        }

        [HttpGet]
        public ActionResult<IEnumerable<UsuarioResponse>> Consultar(
            [FromQuery] string? nombres,
            [FromQuery] string? rol)
        {
            var usuarios = _usuarioService.Consultar(nombres, rol);
            return Ok(usuarios);
        }

        [HttpGet("{identificacion}")]
        public ActionResult<UsuarioResponse> ConsultarPorIdentificacion(string identificacion)
        {
            var usuario = _usuarioService.ConsultarPorIdentificacion(identificacion);

            if (usuario is null)
                return NotFound("Usuario no encontrado.");

            return Ok(usuario);
        }

        [HttpPut]
        public ActionResult Actualizar(ActualizarUsuarioRequest request)
        {
            var actualizado = _usuarioService.Actualizar(request);

            if (!actualizado)
                return NotFound("No se pudo actualizar el usuario.");

            return NoContent();
        }
    }
}