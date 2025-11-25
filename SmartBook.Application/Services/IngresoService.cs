using SmartBook.Domain.Dtos.Ingresos.Request;
using SmartBook.Domain.Dtos.Ingresos.Responses;
using SmartBook.Persistence.Repositories.Interface;
using SmartBook.Application.Extensions;

namespace SmartBook.Application.Services.Ingresos
{
    public class IngresoService
    {
        private readonly IIngresoRepository _repository;

        public IngresoService(IIngresoRepository repository)
        {
            _repository = repository;
        }
        public async Task<int> RegistrarAsync(RegistrarIngresoRequest request)
        {
            return await _repository.RegistrarIngresoAsync(request);
        }

        public async Task<IngresoResponse?> ObtenerPorIdAsync(int id)
        {
            return await _repository.ObtenerIngresoPorIdAsync(id);
        }

        public async Task<IEnumerable<IngresoResponse>> ConsultarAsync(ConsultarIngresoFiltroRequest request)
        {
            request.Lote = request.Lote?.Sanitize();

            return await _repository.ConsultarIngresosFiltroAsync(request);
        }
    }
}