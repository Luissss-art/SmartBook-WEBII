namespace SmartBook.Domain.Dtos.Clientes.Request
{
    public record ActualizarClienteRequest
    {
        public string Nombres { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public DateTime? FechaNacimiento { get; set; }
    }
}

