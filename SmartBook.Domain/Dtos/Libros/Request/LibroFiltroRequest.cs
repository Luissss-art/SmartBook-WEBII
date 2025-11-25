namespace SmartBook.Domain.Dtos.Libros.Request
{
    public record LibroFiltroRequest
    {
        public string? Nombre { get; set; }
        public string? Nivel { get; set; }
        public string? Tipo { get; set; }
        public string? Editorial { get; set; }
        public int? Edicion { get; set; }
    }
}
