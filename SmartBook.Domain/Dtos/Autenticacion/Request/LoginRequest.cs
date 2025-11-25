namespace SmartBook.Domain.Dtos.Autenticacion.Request
{
    public record LoginRequest
    {
        public string Usuario { get; init; } = string.Empty;
        public string Contrasena { get; init; } = string.Empty;

        public LoginRequest() { }

        public LoginRequest(string usuario, string contrasena)
        {
            Usuario = usuario;
            Contrasena = contrasena;
        }
    }
}
