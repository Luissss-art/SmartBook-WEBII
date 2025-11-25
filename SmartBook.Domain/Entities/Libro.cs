using SmartBook.Domain.Entities;
using SmartBook.Domain.Enums;

public class Libro : EntidadBase
{
    public string Nombre { get; set; }
    public string Nivel { get; set; }
    public int Stock { get; set; }
    public TipoLibro Tipo { get; set; }
    public string Editorial { get; set; }
    public int Edicion { get; set; }
}
