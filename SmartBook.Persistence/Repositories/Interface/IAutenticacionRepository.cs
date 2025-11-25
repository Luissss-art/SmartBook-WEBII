using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces.Autenticacion
{
    public interface IAutenticacionRepository
    {
        Usuario? BuscarPorCredenciales(string usuarioLogin);
        bool CorreoExiste(string correo);
        bool ActualizarContrasena(string correo, string nuevaContrasenaHash);
    }
}