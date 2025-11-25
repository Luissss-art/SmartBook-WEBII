namespace SmartBook.Domain.Entities;

public class Venta
{
    public int Id { get; set; }
    public string NumeroReciboPago { get; set; } = null!;
    public DateTime Fecha { get; set; }
    public int ClienteId { get; set; }
    public int UsuarioId { get; set; }
    public string? Observaciones { get; set; }
}


