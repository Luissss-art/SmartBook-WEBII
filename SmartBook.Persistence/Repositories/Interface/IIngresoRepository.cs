using SmartBook.Domain.Dtos.Ingresos.Request;
using SmartBook.Domain.Dtos.Ingresos.Responses;

namespace SmartBook.Persistence.Repositories.Interface
{
    public interface IIngresoRepository
    {
        Task<int> RegistrarIngresoAsync(RegistrarIngresoRequest request);
        Task<IngresoResponse?> ObtenerIngresoPorIdAsync(int id);
        Task<IEnumerable<IngresoResponse>> ConsultarIngresosFiltroAsync(ConsultarIngresoFiltroRequest request);
    }
}