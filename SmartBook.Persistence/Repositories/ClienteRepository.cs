using MySql.Data.MySqlClient;
using SmartBook.Domain.Dtos.Clientes.Request;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces.Clientes;

namespace SmartBook.Persistence.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly string _connectionString;
        private string Sql = string.Empty;

        public ClienteRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        
        public bool Insertar(Cliente cliente)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            cliente.FechaCreacion = DateTime.Now;
            cliente.FechaActualizacion = DateTime.Now;

            Sql = @"INSERT INTO Clientes 
                    (Identificacion, Nombres, Email, Celular, FechaNacimiento, FechaCreacion, FechaActualizacion)
                    VALUES (@Identificacion, @Nombres, @Email, @Celular, @FechaNacimiento, @FechaCreacion, @FechaActualizacion)";

            using var cmd = new MySqlCommand(Sql, conexion);
            cmd.Parameters.AddWithValue("@Identificacion", cliente.Identificacion);
            cmd.Parameters.AddWithValue("@Nombres", cliente.Nombres);
            cmd.Parameters.AddWithValue("@Email", cliente.Email);
            cmd.Parameters.AddWithValue("@Celular", cliente.Celular);
            cmd.Parameters.AddWithValue("@FechaNacimiento", cliente.FechaNacimiento);
            cmd.Parameters.AddWithValue("@FechaCreacion", cliente.FechaCreacion);
            cmd.Parameters.AddWithValue("@FechaActualizacion", cliente.FechaActualizacion);

            return cmd.ExecuteNonQuery() > 0;
        }

      
        public Cliente? ConsultarPorIdentificacion(string identificacion)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"SELECT * FROM Clientes WHERE Identificacion = @Identificacion";

            using var cmd = new MySqlCommand(Sql, conexion);
            cmd.Parameters.AddWithValue("@Identificacion", identificacion);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            return MapCliente(reader);
        }

        
        public IEnumerable<Cliente> Consultar()
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = "SELECT * FROM Clientes";

            using var cmd = new MySqlCommand(Sql, conexion);
            using var reader = cmd.ExecuteReader();

            var lista = new List<Cliente>();

            while (reader.Read())
                lista.Add(MapCliente(reader));

            return lista;
        }

        
        public IEnumerable<Cliente> BuscarPorNombre(string nombre)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"SELECT * FROM Clientes
                    WHERE LOWER(Nombres) LIKE CONCAT('%', LOWER(@Nombre), '%')";

            using var cmd = new MySqlCommand(Sql, conexion);
            cmd.Parameters.AddWithValue("@Nombre", nombre);

            using var reader = cmd.ExecuteReader();

            var lista = new List<Cliente>();

            while (reader.Read())
                lista.Add(MapCliente(reader));

            return lista;
        }

   
        public bool ActualizarPorIdentificacion(string identificacion, ActualizarClienteRequest request)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"UPDATE Clientes SET
                        Nombres = @Nombres,
                        Email = @Email,
                        Celular = @Celular,
                        FechaNacimiento = @FechaNacimiento,
                        FechaActualizacion = @FechaActualizacion
                    WHERE Identificacion = @Identificacion";

            using var cmd = new MySqlCommand(Sql, conexion);
            cmd.Parameters.AddWithValue("@Nombres", request.Nombres);
            cmd.Parameters.AddWithValue("@Email", request.Email);
            cmd.Parameters.AddWithValue("@Celular", request.Celular);
            cmd.Parameters.AddWithValue("@FechaNacimiento", request.FechaNacimiento);
            cmd.Parameters.AddWithValue("@FechaActualizacion", DateTime.Now);
            cmd.Parameters.AddWithValue("@Identificacion", identificacion);

            return cmd.ExecuteNonQuery() > 0;
        }

     
        private Cliente MapCliente(MySqlDataReader reader)
        {
            return new Cliente
            {
                Id = reader.GetInt32("Id"),
                Identificacion = reader.GetString("Identificacion"),
                Nombres = reader.GetString("Nombres"),
                Email = reader.GetString("Email"),
                Celular = reader.GetString("Celular"),
                FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("FechaNacimiento"))
                    ? null
                    : reader.GetDateTime("FechaNacimiento"),
                FechaCreacion = reader.GetDateTime("FechaCreacion"),
                FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                    ? null
                    : reader.GetDateTime("FechaActualizacion")
            };
        }
    }
}