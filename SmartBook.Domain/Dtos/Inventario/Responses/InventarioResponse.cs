namespace SmartBook.Domain.Dtos.Inventarios.Responses
{
    public record InventarioResponse(
        string Libro,
        string Lote,
        int StockDisponible
    );
}