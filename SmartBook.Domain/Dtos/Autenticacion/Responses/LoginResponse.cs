namespace SmartBook.Domain.Dtos.Autenticacion.Responses
{
    public record LoginResponse
    {
        public string Token { get; init; } = string.Empty;
        public DateTime Expira { get; init; }
        public string Rol { get; init; } = string.Empty;
        public string Identificacion { get; init; } = string.Empty;
        public string Mensaje { get; init; } = string.Empty;

        public LoginResponse() { }

        public LoginResponse(string token, DateTime expira, string rol, string identificacion, string mensaje)
        {
            Token = token;
            Expira = expira;
            Rol = rol;
            Identificacion = identificacion;
            Mensaje = mensaje;
        }
    }
}

