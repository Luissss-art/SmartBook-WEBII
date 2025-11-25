using SmartBook.Application.Extensions;
using SmartBook.Domain.Dtos.Inventarios.Responses;
using SmartBook.Domain.Interfaces.Inventarios;

namespace SmartBook.Application.Services.Inventarios
{
    public class InventarioService
    {
        private readonly IInventarioRepository _repo;

        
        public InventarioService(IInventarioRepository repo)
        {
            _repo = repo;
        }
   
        public async Task<InventarioResponse?> ObtenerPorLoteAsync(string lote)
        {
            lote = lote?.Sanitize();   

            return await _repo.ObtenerPorLoteAsync(lote);
        }
    }
}