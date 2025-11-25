using SmartBook.Domain.Dtos.Clientes.Request;
using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces.Clientes
{
    public interface IClienteRepository
    {
        bool Insertar(Cliente cliente);
        Cliente? ConsultarPorIdentificacion(string identificacion);
        IEnumerable<Cliente> Consultar();
        IEnumerable<Cliente> BuscarPorNombre(string nombre);
        bool ActualizarPorIdentificacion(string identificacion, ActualizarClienteRequest request);
    }
}