using MySql.Data.MySqlClient;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces.Autenticacion;
using System.Data;

namespace SmartBook.Persistence.Repositories.Autenticacion
{
    public class AutenticacionRepository : IAutenticacionRepository
    {
        private readonly string _connectionString;

        
        public AutenticacionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        
        public Usuario? BuscarPorCredenciales(string usuarioLogin)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            const string sql = @"
                SELECT *
                FROM Usuarios
                WHERE Correo = @Usuario OR Identificacion = @Usuario
            ";

            using var cmd = new MySqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@Usuario", usuarioLogin);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new Usuario
            {
                Id = reader.GetInt32("Id"),
                Identificacion = reader.GetString("Identificacion"),
                Contrasena = reader.GetString("Contrasena"),
                Nombres = reader.GetString("Nombres"),
                Correo = reader.GetString("Correo"),
                Rol = reader.GetString("Rol"),
                Activo = reader.GetBoolean("Activo"),
                FechaCreacion = reader.GetDateTime("FechaCreacion"),
                FechaActualizacion = reader.IsDBNull("FechaActualizacion")
                    ? null
                    : reader.GetDateTime("FechaActualizacion")
            };
        }

       
        public bool CorreoExiste(string correo)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            const string sql = "SELECT COUNT(*) FROM Usuarios WHERE Correo = @Correo";

            using var cmd = new MySqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@Correo", correo);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        
        public bool ActualizarContrasena(string correo, string nuevaContrasenaHash)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            const string sql = @"
                UPDATE Usuarios SET
                    Contrasena = @Contrasena,
                    FechaActualizacion = NOW()
                WHERE Correo = @Correo
            ";

            using var cmd = new MySqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@Contrasena", nuevaContrasenaHash);
            cmd.Parameters.AddWithValue("@Correo", correo);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}