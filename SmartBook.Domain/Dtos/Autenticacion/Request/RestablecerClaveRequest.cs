namespace SmartBook.Domain.Dtos.Autenticacion.Request
{
    public record RestablecerClaveRequest
    {
        public string Correo { get; init; } = string.Empty;
        public string NuevaContrasena { get; init; } = string.Empty;

        public RestablecerClaveRequest() { }

        public RestablecerClaveRequest(string correo, string nuevaContrasena)
        {
            Correo = correo;
            NuevaContrasena = nuevaContrasena;
        }
    }
}
