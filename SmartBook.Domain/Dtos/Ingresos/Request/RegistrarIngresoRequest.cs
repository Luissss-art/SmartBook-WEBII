namespace SmartBook.Domain.Dtos.Ingresos.Request
{
    public record RegistrarIngresoRequest
    {
        public int LibroId { get; set; }
        public int Unidades { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
    }
}
