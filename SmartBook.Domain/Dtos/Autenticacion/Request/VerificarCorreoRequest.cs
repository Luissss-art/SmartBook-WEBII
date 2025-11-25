namespace SmartBook.Domain.Dtos.Autenticacion.Request
{
    public record VerificarCorreoRequest
    {
        public string Correo { get; init; } = string.Empty;

        public VerificarCorreoRequest() { }

        public VerificarCorreoRequest(string correo)
        {
            Correo = correo;
        }
    }
}
