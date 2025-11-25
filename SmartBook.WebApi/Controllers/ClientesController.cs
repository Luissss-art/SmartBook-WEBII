using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Clientes.Request;
using SmartBook.Domain.Exceptions;

namespace SmartBook.WebApi.Controllers
{
    [Route("api/Clientes")]
    [ApiController]
    [Authorize(Roles = "Admin,Vendedor")]   
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _clienteService;

        public ClientesController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpPost]
        public ActionResult Crear(CrearClienteRequest request)
        {
            try
            {
                var clienteCreado = _clienteService.Crear(request);
                return Created(string.Empty, clienteCreado);
            }
            catch (BussinesRuleException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{identificacion}")]
        public ActionResult ConsultarPorIdentificacion(string identificacion)
        {
            var cliente = _clienteService.ConsultarPorIdentificacion(identificacion);

            if (cliente == null)
                return NotFound("No existe cliente con esa identificación.");

            return Ok(cliente);
        }

        [HttpGet]
        public ActionResult ConsultarPorNombre([FromQuery] string? nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return Ok(_clienteService.Consultar());

            var clientes = _clienteService.BuscarPorNombre(nombre);

            if (!clientes.Any())
                return NotFound("No se encontraron clientes con ese nombre.");

            return Ok(clientes);
        }

        [HttpPut("{identificacion}")]
        public ActionResult Actualizar(string identificacion, ActualizarClienteRequest request)
        {
            try
            {
                var actualizado = _clienteService.ActualizarPorIdentificacion(identificacion, request);

                if (!actualizado)
                    return NotFound("No se pudo actualizar el cliente.");

                return NoContent();
            }
            catch (BussinesRuleException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}