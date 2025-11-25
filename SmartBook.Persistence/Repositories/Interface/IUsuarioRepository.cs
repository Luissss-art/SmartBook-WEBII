using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces.Usuarios
{
    public interface IUsuarioRepository
    {
        bool Insertar(Usuario usuario);
        IEnumerable<Usuario> Consultar(string? nombres, string? rol);
        Usuario? ConsultarPorIdentificacion(string identificacion);
        bool Actualizar(Usuario usuario);
        Usuario? BuscarPorCredenciales(string usuarioLogin);
        bool CorreoExiste(string correo);
        bool ActualizarContrasena(string correo, string nuevaContrasenaHash);
    }
}