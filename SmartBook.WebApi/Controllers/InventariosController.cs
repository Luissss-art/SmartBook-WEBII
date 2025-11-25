using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartBook.Application.Services.Inventarios;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Vendedor")]  
    public class InventariosController : ControllerBase
    {
        private readonly InventarioService _service;

        public InventariosController(InventarioService service)
        {
            _service = service;
        }

        [HttpGet("{lote}")]
        public async Task<IActionResult> ObtenerPorLote(string lote)
        {
            var inventario = await _service.ObtenerPorLoteAsync(lote);

            if (inventario is null)
                return NotFound($"No existe inventario con el lote {lote}");

            return Ok(inventario);
        }
    }
}
