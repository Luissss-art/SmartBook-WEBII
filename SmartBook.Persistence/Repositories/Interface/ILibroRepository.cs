using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces.Libros
{
    public interface ILibroRepository
    {
        bool Insertar(Libro libro);
        bool Actualizar(Libro libro);
        Libro? ConsultarPorId(int id);
        IEnumerable<Libro> Consultar(string? nombre, string? nivel, string? tipo, string? editorial, int? edicion);
        bool ExisteDuplicado(string nombre, string nivel, string tipo, int edicion);
    }
}