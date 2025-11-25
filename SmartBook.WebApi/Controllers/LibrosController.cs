using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Libros.Request;
using SmartBook.Domain.Exceptions;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/libros")]
    [Authorize(Roles = "Admin,Vendedor")]   
    public class LibrosController : ControllerBase
    {
        private readonly LibroService _service;

        public LibrosController(LibroService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] CrearLibroRequest request)
        {
            try
            {
                var libroCreado = _service.CrearLibro(request);
                return Created(string.Empty, libroCreado);
            }
            catch (BussinesRuleException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult ConsultarPorId(int id)
        {
            try
            {
                var libro = _service.ConsultarPorId(id);
                return Ok(libro);
            }
            catch (BussinesRuleException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Consultar([FromQuery] LibroFiltroRequest request)
        {
            var libros = _service.Consultar(request);
            return Ok(libros);
        }

        [HttpPut]
        public IActionResult Actualizar([FromBody] ActualizarLibroRequest request)
        {
            try
            {
                var actualizado = _service.ActualizarLibro(request);

                if (!actualizado)
                    return BadRequest("No se pudo actualizar el libro.");

                return NoContent();
            }
            catch (BussinesRuleException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}