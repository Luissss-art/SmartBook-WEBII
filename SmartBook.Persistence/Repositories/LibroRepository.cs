using MySql.Data.MySqlClient;
using SmartBook.Domain.Entities;
using System.Data;
using SmartBook.Domain.Enums;
using SmartBook.Domain.Interfaces.Libros;

namespace SmartBook.Persistence.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly string _connectionString;

        public LibroRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool Insertar(Libro libro)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();

            string sql = @"
                INSERT INTO Libros
                (Nombre, Nivel, Stock, Tipo, Editorial, Edicion, FechaCreacion, FechaActualizacion)
                VALUES (@Nombre, @Nivel, @Stock, @Tipo, @Editorial, @Edicion, NOW(), NULL);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Nombre", libro.Nombre);
            cmd.Parameters.AddWithValue("@Nivel", libro.Nivel);
            cmd.Parameters.AddWithValue("@Stock", libro.Stock);
            cmd.Parameters.AddWithValue("@Tipo", libro.Tipo.ToString());
            cmd.Parameters.AddWithValue("@Editorial", libro.Editorial);
            cmd.Parameters.AddWithValue("@Edicion", libro.Edicion);

            var result = cmd.ExecuteScalar();

            if (result == null) return false;

            libro.Id = Convert.ToInt32(result);
            return true;
        }

        public bool ExisteDuplicado(string nombre, string nivel, string tipo, int edicion)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();

            string sql = @"
                SELECT COUNT(*)
                FROM Libros
                WHERE Nombre=@Nombre
                AND Nivel=@Nivel
                AND Tipo=@Tipo
                AND Edicion=@Edicion";

            using var cmd = new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Nivel", nivel);
            cmd.Parameters.AddWithValue("@Tipo", tipo);
            cmd.Parameters.AddWithValue("@Edicion", edicion);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public Libro? ConsultarPorId(int id)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();

            string sql = @"SELECT * FROM Libros WHERE Id=@Id";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            return MapLibro(reader);
        }

        public IEnumerable<Libro> Consultar(string? nombre, string? nivel, string? tipo, string? editorial, int? edicion)
        {
            var lista = new List<Libro>();

            using var con = new MySqlConnection(_connectionString);
            con.Open();

            string sql = "SELECT * FROM Libros WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(nombre)) sql += " AND Nombre LIKE @Nombre";
            if (!string.IsNullOrWhiteSpace(nivel)) sql += " AND Nivel=@Nivel";
            if (!string.IsNullOrWhiteSpace(tipo)) sql += " AND Tipo=@Tipo";
            if (!string.IsNullOrWhiteSpace(editorial)) sql += " AND Editorial=@Editorial";
            if (edicion.HasValue) sql += " AND Edicion=@Edicion";

            using var cmd = new MySqlCommand(sql, con);

            if (!string.IsNullOrWhiteSpace(nombre))
                cmd.Parameters.AddWithValue("@Nombre", "%" + nombre + "%");

            if (!string.IsNullOrWhiteSpace(nivel))
                cmd.Parameters.AddWithValue("@Nivel", nivel);

            if (!string.IsNullOrWhiteSpace(tipo))
                cmd.Parameters.AddWithValue("@Tipo", tipo);

            if (!string.IsNullOrWhiteSpace(editorial))
                cmd.Parameters.AddWithValue("@Editorial", editorial);

            if (edicion.HasValue)
                cmd.Parameters.AddWithValue("@Edicion", edicion.Value);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                lista.Add(MapLibro(reader));

            return lista;
        }

        public bool Actualizar(Libro libro)
        {
            using var con = new MySqlConnection(_connectionString);
            con.Open();

            string sql = @"
                UPDATE Libros SET
                    Nombre=@Nombre,
                    Nivel=@Nivel,
                    Tipo=@Tipo,
                    Editorial=@Editorial,
                    Edicion=@Edicion,
                    FechaActualizacion = NOW()
                WHERE Id=@Id";

            using var cmd = new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Id", libro.Id);
            cmd.Parameters.AddWithValue("@Nombre", libro.Nombre);
            cmd.Parameters.AddWithValue("@Nivel", libro.Nivel);
            cmd.Parameters.AddWithValue("@Tipo", libro.Tipo.ToString());
            cmd.Parameters.AddWithValue("@Editorial", libro.Editorial);
            cmd.Parameters.AddWithValue("@Edicion", libro.Edicion);

            return cmd.ExecuteNonQuery() > 0;
        }

        private Libro MapLibro(MySqlDataReader r)
        {
            return new Libro
            {
                Id = r.GetInt32("Id"),
                Nombre = r.GetString("Nombre"),
                Nivel = r.GetString("Nivel"),
                Stock = r.GetInt32("Stock"),
                Tipo = Enum.Parse<TipoLibro>(r.GetString("Tipo")),
                Editorial = r.GetString("Editorial"),
                Edicion = r.GetInt32("Edicion"),
                FechaCreacion = r.GetDateTime("FechaCreacion"),
                FechaActualizacion = r.IsDBNull("FechaActualizacion")
                    ? null
                    : r.GetDateTime("FechaActualizacion")
            };
        }
    }
}