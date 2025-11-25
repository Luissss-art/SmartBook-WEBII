using MySql.Data.MySqlClient;
using SmartBook.Domain.Dtos.Ingresos.Request;
using SmartBook.Domain.Dtos.Ingresos.Responses;
using SmartBook.Persistence.Repositories.Interface;
using System.Data;

namespace SmartBook.Persistence.Repositories.Ingresos
{
    public class IngresoRepository : IIngresoRepository
    {
        private readonly string _connectionString;

        public IngresoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> RegistrarIngresoAsync(RegistrarIngresoRequest request)
        {
            using var conexion = new MySqlConnection(_connectionString);
            await conexion.OpenAsync();

            using var cmd = new MySqlCommand("SpRegistrarIngreso", conexion);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_LibroId", request.LibroId);
            cmd.Parameters.AddWithValue("@p_Unidades", request.Unidades);
            cmd.Parameters.AddWithValue("@p_ValorCompra", request.ValorCompra);
            cmd.Parameters.AddWithValue("@p_ValorVentaPublico", request.ValorVentaPublico);

            cmd.Parameters.Add("@p_Lote", MySqlDbType.VarChar, 10).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@p_IngresoId", MySqlDbType.Int32).Direction = ParameterDirection.Output;

            await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(cmd.Parameters["@p_IngresoId"].Value);
        }

        public async Task<IngresoResponse?> ObtenerIngresoPorIdAsync(int id)
        {
            using var conexion = new MySqlConnection(_connectionString);
            await conexion.OpenAsync();

            string sql = @"
                SELECT 
                    i.Id,
                    i.Fecha,
                    l.Nombre AS Libro,
                    i.Lote,
                    i.Unidades,
                    i.ValorCompra,
                    i.ValorVentaPublico
                FROM Ingresos i
                INNER JOIN Libros l ON l.Id = i.LibroId
                WHERE i.Id = @Id";

            using var cmd = new MySqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new IngresoResponse(
                reader.GetInt32("Id"),
                reader.GetDateTime("Fecha"),
                reader.GetString("Libro"),
                reader.GetString("Lote"),
                reader.GetInt32("Unidades"),
                reader.GetDecimal("ValorCompra"),
                reader.GetDecimal("ValorVentaPublico")
            );
        }

        public async Task<IEnumerable<IngresoResponse>> ConsultarIngresosFiltroAsync(ConsultarIngresoFiltroRequest request)
        {
            var lista = new List<IngresoResponse>();

            using var conexion = new MySqlConnection(_connectionString);
            await conexion.OpenAsync();

            string sql = @"
                SELECT 
                    i.Id,
                    i.Fecha,
                    l.Nombre AS Libro,
                    i.Lote,
                    i.Unidades,
                    i.ValorCompra,
                    i.ValorVentaPublico
                FROM Ingresos i
                INNER JOIN Libros l ON l.Id = i.LibroId
                WHERE (@Desde IS NULL OR i.Fecha >= @Desde)
                  AND (@Hasta IS NULL OR i.Fecha <= @Hasta)
                  AND (@Lote IS NULL OR i.Lote = @Lote)
                  AND (@LibroId IS NULL OR i.LibroId = @LibroId)
                ORDER BY i.Fecha DESC";

            using var cmd = new MySqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@Desde", request.Desde);
            cmd.Parameters.AddWithValue("@Hasta", request.Hasta);
            cmd.Parameters.AddWithValue("@Lote", request.Lote);
            cmd.Parameters.AddWithValue("@LibroId", request.LibroId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new IngresoResponse(
                    reader.GetInt32("Id"),
                    reader.GetDateTime("Fecha"),
                    reader.GetString("Libro"),
                    reader.GetString("Lote"),
                    reader.GetInt32("Unidades"),
                    reader.GetDecimal("ValorCompra"),
                    reader.GetDecimal("ValorVentaPublico")
                ));
            }

            return lista;
        }
    }
}