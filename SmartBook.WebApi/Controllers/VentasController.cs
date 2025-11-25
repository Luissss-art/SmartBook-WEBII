using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartBook.Application.Services.Ventas;
using SmartBook.Domain.Dtos.Ventas.Request;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Vendedor")]   
    public class VentasController : ControllerBase
    {
        private readonly VentaService _service;

      
        public VentasController(VentaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] RegistrarVentaRequest request)
        {
            int id = await _service.RegistrarAsync(request);
            return Ok(new { mensaje = "Venta registrada correctamente", id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var venta = await _service.ObtenerPorIdAsync(id);

            if (venta == null)
                return NotFound("Venta no encontrada");

            return Ok(venta);
        }

        [HttpGet]
        public async Task<IActionResult> Consultar([FromQuery] ConsultarVentaFiltroRequest request)
        {
            var ventas = await _service.ConsultarAsync(request);
            return Ok(ventas);
        }
    }
}