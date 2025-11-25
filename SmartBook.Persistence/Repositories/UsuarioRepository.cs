using MySql.Data.MySqlClient;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces.Usuarios;
using System.Data;

namespace SmartBook.Persistence.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _connectionString;
        private string Sql { get; set; } = string.Empty;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool Insertar(Usuario usuario)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"INSERT INTO Usuarios 
                    (Identificacion, Contrasena, Nombres, Correo, Rol, Activo, FechaCreacion)
                    VALUES (@Identificacion, @Contrasena, @Nombres, @Correo, @Rol, @Activo, NOW());
                    SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(Sql, conexion);

            cmd.Parameters.AddWithValue("@Identificacion", usuario.Identificacion);
            cmd.Parameters.AddWithValue("@Contrasena", usuario.Contrasena);
            cmd.Parameters.AddWithValue("@Nombres", usuario.Nombres);
            cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
            cmd.Parameters.AddWithValue("@Rol", usuario.Rol);
            cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

            var result = cmd.ExecuteScalar();

            if (result == null)
                return false;

            usuario.Id = Convert.ToInt32(result);
            return true;
        }

        public IEnumerable<Usuario> Consultar(string? nombres, string? rol)
        {
            var usuarios = new List<Usuario>();

            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"SELECT * FROM Usuarios WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(nombres))
                Sql += " AND Nombres LIKE @Nombres";

            if (!string.IsNullOrWhiteSpace(rol))
                Sql += " AND Rol = @Rol";

            using var cmd = new MySqlCommand(Sql, conexion);

            if (!string.IsNullOrWhiteSpace(nombres))
                cmd.Parameters.AddWithValue("@Nombres", "%" + nombres + "%");

            if (!string.IsNullOrWhiteSpace(rol))
                cmd.Parameters.AddWithValue("@Rol", rol);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                usuarios.Add(MapUsuario(reader));

            return usuarios;
        }

        public Usuario? ConsultarPorIdentificacion(string identificacion)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"SELECT * FROM Usuarios WHERE Identificacion = @Identificacion";

            using var cmd = new MySqlCommand(Sql, conexion);
            cmd.Parameters.AddWithValue("@Identificacion", identificacion);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapUsuario(reader);
        }

        public bool Actualizar(Usuario usuario)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"UPDATE Usuarios SET
                        Nombres = @Nombres,
                        Correo = @Correo,
                        Rol = @Rol,
                        Activo = @Activo,
                        FechaActualizacion = NOW()
                    WHERE Identificacion = @Identificacion";

            using var cmd = new MySqlCommand(Sql, conexion);

            cmd.Parameters.AddWithValue("@Nombres", usuario.Nombres);
            cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
            cmd.Parameters.AddWithValue("@Rol", usuario.Rol);
            cmd.Parameters.AddWithValue("@Activo", usuario.Activo);
            cmd.Parameters.AddWithValue("@Identificacion", usuario.Identificacion);

            return cmd.ExecuteNonQuery() > 0;
        }

        public Usuario? BuscarPorCredenciales(string usuarioLogin)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"SELECT * FROM Usuarios 
                    WHERE Correo = @Usuario OR Identificacion = @Usuario";

            using var cmd = new MySqlCommand(Sql, conexion);
            cmd.Parameters.AddWithValue("@Usuario", usuarioLogin);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapUsuario(reader);
        }

        public bool CorreoExiste(string correo)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = "SELECT COUNT(*) FROM Usuarios WHERE Correo = @Correo";

            using var cmd = new MySqlCommand(Sql, conexion);
            cmd.Parameters.AddWithValue("@Correo", correo);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool ActualizarContrasena(string correo, string nuevaContrasenaHash)
        {
            using var conexion = new MySqlConnection(_connectionString);
            conexion.Open();

            Sql = @"UPDATE Usuarios SET
                        Contrasena = @Contrasena,
                        FechaActualizacion = NOW()
                    WHERE Correo = @Correo";

            using var cmd = new MySqlCommand(Sql, conexion);

            cmd.Parameters.AddWithValue("@Contrasena", nuevaContrasenaHash);
            cmd.Parameters.AddWithValue("@Correo", correo);

            return cmd.ExecuteNonQuery() > 0;
        }
        private Usuario MapUsuario(MySqlDataReader reader)
        {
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
    }
}