namespace SmartBook.Domain.Entities
{
    public class Ingreso
    {
        public int Id { get; set; } 
        public string NombreLibro { get; set; }
        public string Lote { get; set; }
        public int Unidades { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now; 
    }
}
