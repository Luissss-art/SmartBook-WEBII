namespace SmartBook.Domain.Dtos.Ingresos.Responses
{
    public record IngresoResponse(
        int Id,
        DateTime Fecha,
        string Libro,           
        string Lote,
        int Unidades,
        decimal ValorCompra,
        decimal ValorVentaPublico
    );
}
