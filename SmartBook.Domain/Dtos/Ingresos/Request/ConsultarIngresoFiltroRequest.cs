namespace SmartBook.Domain.Dtos.Ingresos.Request
{
    public record ConsultarIngresoFiltroRequest
    {
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public string? Lote { get; set; }
        public int? LibroId { get; set; }
    }
}
