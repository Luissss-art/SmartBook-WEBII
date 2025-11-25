using SmartBook.Domain.Dtos.Ventas.Request;
using SmartBook.Domain.Dtos.Ventas.Responses;

namespace SmartBook.Domain.Interfaces.Ventas
{
    public interface IVentaRepository
    {
        Task<int> RegistrarVentaAsync(RegistrarVentaRequest request);
        Task<VentaResponse?> ObtenerVentaPorIdAsync(int id);
        Task<IEnumerable<VentaResponse>> ConsultarVentasFiltroAsync(ConsultarVentaFiltroRequest request);
    }
}