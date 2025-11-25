namespace SmartBook.Domain.Dtos.Libros.Request
{
    public class ActualizarLibroRequest
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Nivel { get; set; }
        public string Tipo { get; set; }        
        public string Editorial { get; set; }
        public int Edicion { get; set; }
    }
}
