namespace SmartBook.Domain.Dtos.Usuarios.Responses;

public record UsuarioResponse
{
    public int? Id { get; set; }
    public string? Identificacion { get; set; }
    public string? Nombres { get; set; }
    public string? Correo { get; set; }
    public string? Rol { get; set; }
    public bool? Activo { get; set; }

    public UsuarioResponse(int? id, string? identificacion, string? nombres, string? correo, string? rol, bool? activo)
    {
        Id = id;
        Identificacion = identificacion;
        Nombres = nombres;
        Correo = correo;
        Rol = rol;
        Activo = activo;
    }
}
