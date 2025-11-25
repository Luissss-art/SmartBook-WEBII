using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Services.Autenticacion;
using SmartBook.Domain.Dtos.Autenticacion.Request;
using SmartBook.Domain.Dtos.Autenticacion.Responses;
using SmartBook.Domain.Exceptions;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/Autenticacion")]
    public class AutenticacionController : ControllerBase
    {
        private readonly AutenticacionService _service;

        public AutenticacionController(AutenticacionService service)
        {
            _service = service;
        }

        [HttpPost("IniciarSesion")]
        public ActionResult<LoginResponse> Login(LoginRequest request)
        {
            try
            {
                var response = _service.Login(request);
                return Ok(response);
            }
            catch (BussinesRuleException ex)
            {
                return Unauthorized(ex.Message);
            }
        }

        [HttpPost("VerificarCorreo")]
        public ActionResult VerificarCorreo(VerificarCorreoRequest request)
        {
            bool existe = _service.VerificarCorreo(request);

            if (!existe)
                return NotFound("El correo no está registrado.");

            return Ok("Correo verificado correctamente.");
        }

        
        [HttpPost("RestablecerClave")]
        public ActionResult RestablecerClave(RestablecerClaveRequest request)
        {
            try
            {
                bool actualizado = _service.RestablecerClave(request);

                if (!actualizado)
                    return BadRequest("No se pudo actualizar la contraseña.");

                return Ok("Contraseña actualizada exitosamente.");
            }
            catch (BussinesRuleException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}