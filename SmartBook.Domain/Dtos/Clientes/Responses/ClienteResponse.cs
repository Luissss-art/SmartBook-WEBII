namespace SmartBook.Domain.Dtos.Clientes.Responses;
public record ClienteResponse
{
    public string? Identificacion { get; set; }
    public string? Nombres { get; set; }
    public string? Email { get; set; }
    public string? Celular { get; set; }
    public DateTime? FechaNacimiento { get; set; }

    public ClienteResponse(string? identificacion, string? nombres, string? email, string? celular, DateTime? fechaNacimiento)
    {
        Identificacion = identificacion;
        Nombres = nombres;
        Email = email;
        Celular = celular;
        FechaNacimiento = fechaNacimiento;
    }
}

