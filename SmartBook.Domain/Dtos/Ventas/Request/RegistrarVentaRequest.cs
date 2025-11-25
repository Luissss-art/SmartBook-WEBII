public record RegistrarVentaRequest
{
    public int ClienteId { get; set; }
    public int UsuarioId { get; set; }
    public string NumeroReciboPago { get; set; } = string.Empty;
    public int LibroId { get; set; }
    public string Lote { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
}