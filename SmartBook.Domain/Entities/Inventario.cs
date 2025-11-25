namespace SmartBook.Domain.Entities
{
    public class Inventario
    {
        public int Id { get; set; }
        public int LibroId { get; set; }
        public string Lote { get; set; } = string.Empty;
        public int StockDisponible { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int Anio { get; set; }
        public int Consecutivo { get; set; }
    }
}