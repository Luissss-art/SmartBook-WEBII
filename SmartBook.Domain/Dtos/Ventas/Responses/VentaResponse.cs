namespace SmartBook.Domain.Dtos.Ventas.Responses
{
    public record VentaResponse(
        int Id,
        DateTime Fecha,
        string Recibo,
        string Cliente,
        string Usuario,
        string Libro,
        string Lote,
        int Cantidad,
        decimal Precio
    );
}