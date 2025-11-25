namespace SmartBook.Domain.Dtos.Usuarios.Request;

public record CrearUsuarioRequest
{
    public string Identificacion { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}
