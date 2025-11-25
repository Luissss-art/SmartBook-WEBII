namespace SmartBook.Domain.Entities
{
    public class DetalleVentas
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public int LibroId { get; set; }
        public string Lote { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}