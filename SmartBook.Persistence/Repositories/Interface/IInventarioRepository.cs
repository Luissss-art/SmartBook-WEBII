using SmartBook.Domain.Dtos.Inventarios.Responses;

namespace SmartBook.Domain.Interfaces.Inventarios
{
    public interface IInventarioRepository
    {
        Task<InventarioResponse?> ObtenerPorLoteAsync(string lote);
    }
}