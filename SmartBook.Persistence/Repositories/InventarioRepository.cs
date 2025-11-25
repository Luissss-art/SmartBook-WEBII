using MySql.Data.MySqlClient;
using SmartBook.Domain.Dtos.Inventarios.Responses;
using SmartBook.Domain.Interfaces.Inventarios;
using System.Data;

namespace SmartBook.Persistence.Repositories.Inventarios
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly string _connectionString;

        
        public InventarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<InventarioResponse?> ObtenerPorLoteAsync(string lote)
        {
            using var conexion = new MySqlConnection(_connectionString);
            await conexion.OpenAsync();

            string sql = @"
                SELECT 
                    l.Nombre AS Libro,
                    i.Lote,
                    i.StockDisponible
                FROM Inventario i
                INNER JOIN Libros l ON l.Id = i.LibroId
                WHERE i.Lote = @Lote;
            ";

            using var cmd = new MySqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@Lote", lote);

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new InventarioResponse(
                reader.GetString("Libro"),
                reader.GetString("Lote"),
                reader.GetInt32("StockDisponible")
            );
        }
    }
}