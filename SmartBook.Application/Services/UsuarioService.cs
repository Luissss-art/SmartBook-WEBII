using SmartBook.Domain.Dtos.Usuarios.Request;
using SmartBook.Domain.Dtos.Usuarios.Responses;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces.Usuarios;
using SmartBook.Application.Seguridad;
using SmartBook.Application.Extensions;
using SmartBook.Application.Services; 
using System.Security.Cryptography;

namespace SmartBook.Application.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly EmailService _emailService;

        public UsuarioService(IUsuarioRepository usuarioRepository, EmailService emailService)
        {
            _usuarioRepository = usuarioRepository;
            _emailService = emailService;
        }

        private string QuitarAcentos(string texto)
        {
            return new string(
                texto.Normalize(System.Text.NormalizationForm.FormD)
                .Where(c => System.Globalization.CharUnicodeInfo
                    .GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                .ToArray()
            );
        }

        
        public async Task<UsuarioResponse> Crear(CrearUsuarioRequest request)
        {
            
            request.Identificacion = request.Identificacion?.Sanitize();
            request.Nombres = request.Nombres?.Sanitize();
            request.Correo = request.Correo?.Sanitize();
            request.Rol = request.Rol?.Sanitize();
            request.Contrasena = request.Contrasena?.Sanitize();

            
            if (request.Contrasena.Length < 8)
                throw new BussinesRuleException("La contraseña debe tener mínimo 8 caracteres.");

            if (!request.Correo.EndsWith("@cecar.edu.co"))
                throw new BussinesRuleException("Solo se permiten correos institucionales.");

            if (request.Rol != "Admin" && request.Rol != "Vendedor")
                throw new BussinesRuleException("El rol debe ser Admin o Vendedor.");

            if (_usuarioRepository.ConsultarPorIdentificacion(request.Identificacion) != null)
                throw new BussinesRuleException("La identificación ya está registrada.");

            if (_usuarioRepository.CorreoExiste(request.Correo))
                throw new BussinesRuleException("El correo ya está registrado.");

            
            var usuario = new Usuario
            {
                Identificacion = request.Identificacion.Trim(),
                Contrasena = HashHelper.HashPassword(request.Contrasena.Trim()),
                Nombres = QuitarAcentos(request.Nombres.Trim()),
                Correo = request.Correo.Trim(),
                Rol = request.Rol.Trim(),
                Activo = true
            };

            bool creado = _usuarioRepository.Insertar(usuario);

            if (!creado)
                throw new BussinesRuleException("No se pudo crear el usuario.");

            
            await _emailService.EnviarCorreoBienvenida(
                usuario.Correo,
                usuario.Nombres,
                ""
            );

            
            return new UsuarioResponse(
                usuario.Id,
                usuario.Identificacion,
                usuario.Nombres,
                usuario.Correo,
                usuario.Rol,
                usuario.Activo
            );
        }

        public IEnumerable<UsuarioResponse> Consultar(string? nombres, string? rol)
        {
            nombres = nombres?.Sanitize();
            rol = rol?.Sanitize();

            var usuarios = _usuarioRepository.Consultar(nombres, rol);

            return usuarios.Select(u => new UsuarioResponse(
                u.Id,
                u.Identificacion,
                u.Nombres,
                u.Correo,
                u.Rol,
                u.Activo
            ));
        }

        public UsuarioResponse? ConsultarPorIdentificacion(string identificacion)
        {
            identificacion = identificacion?.Sanitize();

            var usuario = _usuarioRepository.ConsultarPorIdentificacion(identificacion);

            if (usuario is null)
                return null;

            return new UsuarioResponse(
                usuario.Id,
                usuario.Identificacion,
                usuario.Nombres,
                usuario.Correo,
                usuario.Rol,
                usuario.Activo
            );
        }

        public bool Actualizar(ActualizarUsuarioRequest request)
        {
            request.Identificacion = request.Identificacion?.Sanitize();
            request.Nombres = request.Nombres?.Sanitize();
            request.Correo = request.Correo?.Sanitize();
            request.Rol = request.Rol?.Sanitize();

            var usuario = new Usuario
            {
                Identificacion = request.Identificacion.Trim(),
                Nombres = QuitarAcentos(request.Nombres.Trim()),
                Correo = request.Correo.Trim(),
                Rol = request.Rol.Trim(),
                Activo = request.Activo
            };

            return _usuarioRepository.Actualizar(usuario);
        }
    }
}