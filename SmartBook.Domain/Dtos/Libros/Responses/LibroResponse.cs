namespace SmartBook.Domain.Dtos.Libros.Responses
{
    public record LibroResponse
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Nivel { get; set; }
        public int Stock { get; set; }
        public string Tipo { get; set; }
        public string Editorial { get; set; }
        public int Edicion { get; set; }

        public LibroResponse() { }

        public LibroResponse(
            int id,
            string nombre,
            string nivel,
            int stock,
            string tipo,
            string editorial,
            int edicion)
        {
            Id = id;
            Nombre = nombre;
            Nivel = nivel;
            Stock = stock;
            Tipo = tipo;
            Editorial = editorial;
            Edicion = edicion;
        }
    }
}
