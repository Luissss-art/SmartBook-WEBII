using SmartBook.Domain.Dtos.Ventas.Request;
using SmartBook.Domain.Dtos.Ventas.Responses;
using SmartBook.Domain.Interfaces.Ventas;
using SmartBook.Application.Extensions;   

namespace SmartBook.Application.Services.Ventas
{
    public class VentaService
    {
        private readonly IVentaRepository _repository;

        public VentaService(IVentaRepository repository)
        {
            _repository = repository;
        }

        
        public async Task<int> RegistrarAsync(RegistrarVentaRequest request)
        {
            
            request.Lote = request.Lote?.Sanitize();

        
            if (request.Cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor a cero.");

            if (request.Precio <= 0)
                throw new Exception("El precio debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(request.Lote))
                throw new Exception("El lote es obligatorio.");

            return await _repository.RegistrarVentaAsync(request);
        }

    
        public async Task<VentaResponse?> ObtenerPorIdAsync(int id)
        {
            return await _repository.ObtenerVentaPorIdAsync(id);
        }


        public async Task<IEnumerable<VentaResponse>> ConsultarAsync(ConsultarVentaFiltroRequest request)
        {
            
            request.ClienteIdentificacion = request.ClienteIdentificacion?.Sanitize();

            return await _repository.ConsultarVentasFiltroAsync(request);
        }
    }
}
