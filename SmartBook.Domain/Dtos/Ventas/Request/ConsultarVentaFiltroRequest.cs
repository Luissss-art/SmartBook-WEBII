namespace SmartBook.Domain.Dtos.Ventas.Request
{
    public record ConsultarVentaFiltroRequest
    {
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public string? ClienteIdentificacion { get; set; }
        public int? LibroId { get; set; }
    }
}