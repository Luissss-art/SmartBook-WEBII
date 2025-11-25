using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartBook.Application.Services.Ingresos;
using SmartBook.Domain.Dtos.Ingresos.Request;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Vendedor")]
    public class IngresosController : ControllerBase
    {
        private readonly IngresoService _service;

        public IngresosController(IngresoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] RegistrarIngresoRequest request)
        {
            int id = await _service.RegistrarAsync(request);
            return Ok(new { mensaje = "Ingreso registrado correctamente.", id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var ingreso = await _service.ObtenerPorIdAsync(id);

            if (ingreso is null)
                return NotFound("Ingreso no encontrado.");

            return Ok(ingreso);
        }

        [HttpGet]
        public async Task<IActionResult> Consultar([FromQuery] ConsultarIngresoFiltroRequest request)
        {
            var lista = await _service.ConsultarAsync(request);
            return Ok(lista);
        }
    }
}