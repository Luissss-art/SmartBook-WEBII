using SmartBook.Domain.Dtos.Clientes.Request;
using SmartBook.Domain.Dtos.Clientes.Responses;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces.Clientes;
using SmartBook.Application.Extensions;   

namespace SmartBook.Application.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public ClienteResponse Crear(CrearClienteRequest request)
        {         
            request.Identificacion = request.Identificacion?.Sanitize();
            request.Nombres = request.Nombres?.Sanitize();
            request.Email = request.Email?.Sanitize();
            request.Celular = request.Celular?.Sanitize();

            if (!request.EsEdadValida())
                throw new BussinesRuleException("El cliente debe ser mayor de 14 años.");

            if (string.IsNullOrWhiteSpace(request.Identificacion) ||
                string.IsNullOrWhiteSpace(request.Nombres) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Celular))
                throw new BussinesRuleException("Todos los campos del cliente son obligatorios.");

            if (request.Celular.Length != 10 || !request.Celular.All(char.IsDigit))
                throw new BussinesRuleException("El número de celular debe tener 10 dígitos.");

            var duplicado = _clienteRepository.Consultar()
                .FirstOrDefault(x =>
                    x.Identificacion == request.Identificacion ||
                    x.Email == request.Email ||
                    x.Celular == request.Celular);

            if (duplicado != null)
                throw new BussinesRuleException("Identificación, Email o Celular ya están registrados.");

            var cliente = new Cliente
            {
                Identificacion = request.Identificacion.Trim(),
                Nombres = request.Nombres.Trim(),
                Email = request.Email.Trim(),
                Celular = request.Celular.Trim(),
                FechaNacimiento = request.FechaNacimiento
            };

            if (!_clienteRepository.Insertar(cliente))
                throw new BussinesRuleException("Error registrando el cliente.");

            return new ClienteResponse(
                cliente.Identificacion,
                cliente.Nombres,
                cliente.Email,
                cliente.Celular,
                cliente.FechaNacimiento
            );
        }
        public ClienteResponse? ConsultarPorIdentificacion(string identificacion)
        {
            identificacion = identificacion?.Sanitize();

            var cliente = _clienteRepository.ConsultarPorIdentificacion(identificacion);
            if (cliente == null) return null;

            return new ClienteResponse(
                cliente.Identificacion,
                cliente.Nombres,
                cliente.Email,
                cliente.Celular,
                cliente.FechaNacimiento
            );
        }
                        
        public IEnumerable<ClienteResponse> BuscarPorNombre(string nombre)
        {
            nombre = nombre?.Sanitize();

            return _clienteRepository.BuscarPorNombre(nombre)
                .Select(c => new ClienteResponse(
                    c.Identificacion,
                    c.Nombres,
                    c.Email,
                    c.Celular,
                    c.FechaNacimiento
                ));
        }

        public IEnumerable<ClienteResponse> Consultar()
        {
            return _clienteRepository.Consultar()
                .Select(c => new ClienteResponse(
                    c.Identificacion,
                    c.Nombres,
                    c.Email,
                    c.Celular,
                    c.FechaNacimiento
                ));
        }

        public bool ActualizarPorIdentificacion(string identificacion, ActualizarClienteRequest request)
        {
            identificacion = identificacion?.Sanitize();
            request.Nombres = request.Nombres?.Sanitize();
            request.Email = request.Email?.Sanitize();
            request.Celular = request.Celular?.Sanitize();

            if (string.IsNullOrWhiteSpace(request.Nombres) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Celular))
                throw new BussinesRuleException("Todos los campos son obligatorios para actualizar.");

            if (request.Celular.Length != 10 || !request.Celular.All(char.IsDigit))
                throw new BussinesRuleException("El número de celular debe tener 10 dígitos numéricos.");

            return _clienteRepository.ActualizarPorIdentificacion(identificacion, request);
        }
    }
}