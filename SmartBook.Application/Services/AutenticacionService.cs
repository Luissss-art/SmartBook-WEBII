using Microsoft.Extensions.Configuration;
using SmartBook.Application.Seguridad;
using SmartBook.Domain.Dtos.Autenticacion.Request;
using SmartBook.Domain.Dtos.Autenticacion.Responses;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces.Autenticacion;

namespace SmartBook.Application.Services.Autenticacion
{
    public class AutenticacionService
    {
        private readonly IAutenticacionRepository _repo;
        private readonly JwtHelper _jwt;

        public AutenticacionService(
            IAutenticacionRepository repo,
            IConfiguration config)
        {
            _repo = repo;
            _jwt = new JwtHelper(config);
        }

        public LoginResponse Login(LoginRequest request)
        {
            var usuario = _repo.BuscarPorCredenciales(request.Usuario.Trim())
                ?? throw new BussinesRuleException("Credenciales incorrectas.");

            if (!HashHelper.VerificarPassword(request.Contrasena.Trim(), usuario.Contrasena))
                throw new BussinesRuleException("Credenciales incorrectas.");

            if (!usuario.Activo)
                throw new BussinesRuleException("El usuario está inactivo.");


            string token = _jwt.GenerarToken(usuario.Identificacion, usuario.Rol);

            return new LoginResponse(
                token,
                DateTime.UtcNow.AddHours(1),
                usuario.Rol,
                usuario.Identificacion,
                "Inicio de sesión exitoso."
            );
        }

        public bool VerificarCorreo(VerificarCorreoRequest request)
            => _repo.CorreoExiste(request.Correo.Trim());

        public bool RestablecerClave(RestablecerClaveRequest request)
        {
            if (request.NuevaContrasena.Trim().Length < 8)
                throw new BussinesRuleException("La contraseña debe tener mínimo 8 caracteres.");

            return _repo.ActualizarContrasena(
                request.Correo.Trim(),
                HashHelper.HashPassword(request.NuevaContrasena.Trim())
            );
        }
    }
}