using MySql.Data.MySqlClient;
using SmartBook.Domain.Dtos.Ventas.Request;
using SmartBook.Domain.Dtos.Ventas.Responses;
using SmartBook.Domain.Interfaces.Ventas;
using System.Data;

namespace SmartBook.Persistence.Repositories.Ventas
{
    public class VentaRepository : IVentaRepository
    {
        private readonly string _connectionString;

        public VentaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> RegistrarVentaAsync(RegistrarVentaRequest request)
        {
            using var conexion = new MySqlConnection(_connectionString);
            await conexion.OpenAsync();

            using var cmd = new MySqlCommand("SpRegistrarVenta", conexion);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_ClienteId", request.ClienteId);
            cmd.Parameters.AddWithValue("@p_UsuarioId", request.UsuarioId);
            cmd.Parameters.AddWithValue("@p_NumeroRecibo", request.NumeroReciboPago);
            cmd.Parameters.AddWithValue("@p_LibroId", request.LibroId);
            cmd.Parameters.AddWithValue("@p_Lote", request.Lote);
            cmd.Parameters.AddWithValue("@p_Cantidad", request.Cantidad);
            cmd.Parameters.AddWithValue("@p_Precio", request.Precio);

            cmd.Parameters.Add("@p_VentaId", MySqlDbType.Int32).Direction = ParameterDirection.Output;

            await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(cmd.Parameters["@p_VentaId"].Value);
        }

        public async Task<VentaResponse?> ObtenerVentaPorIdAsync(int id)
        {
            using var conexion = new MySqlConnection(_connectionString);
            await conexion.OpenAsync();

            string sql = @"
                SELECT 
                    v.Id,
                    v.Fecha,
                    v.NumeroReciboPago AS Recibo,
                    c.Nombres AS Cliente,
                    u.Nombres AS Usuario,
                    l.Nombre AS Libro,
                    dv.Lote,
                    dv.Cantidad,
                    dv.Precio
                FROM Ventas v
                INNER JOIN Clientes c ON c.Id = v.ClienteId
                INNER JOIN Usuarios u ON u.Id = v.UsuarioId
                INNER JOIN DetalleVentas dv ON dv.VentaId = v.Id
                INNER JOIN Libros l ON l.Id = dv.LibroId
                WHERE v.Id = @Id;
            ";

            using var cmd = new MySqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync()) return null;

            return new VentaResponse(
                reader.GetInt32("Id"),
                reader.GetDateTime("Fecha"),
                reader.GetString("Recibo"),
                reader.GetString("Cliente"),
                reader.GetString("Usuario"),
                reader.GetString("Libro"),
                reader.GetString("Lote"),
                reader.GetInt32("Cantidad"),
                reader.GetDecimal("Precio")
            );
        }

        public async Task<IEnumerable<VentaResponse>> ConsultarVentasFiltroAsync(ConsultarVentaFiltroRequest request)
        {
            var lista = new List<VentaResponse>();

            using var conexion = new MySqlConnection(_connectionString);
            await conexion.OpenAsync();

            string sql = @"
                SELECT 
                    v.Id,
                    v.Fecha,
                    v.NumeroReciboPago AS Recibo,
                    c.Nombres AS Cliente,
                    u.Nombres AS Usuario,
                    l.Nombre AS Libro,
                    dv.Lote,
                    dv.Cantidad,
                    dv.Precio
                FROM Ventas v
                INNER JOIN Clientes c ON c.Id = v.ClienteId
                INNER JOIN Usuarios u ON u.Id = v.UsuarioId
                INNER JOIN DetalleVentas dv ON dv.VentaId = v.Id
                INNER JOIN Libros l ON l.Id = dv.LibroId
                WHERE (@Desde IS NULL OR v.Fecha >= @Desde)
                  AND (@Hasta IS NULL OR v.Fecha <= @Hasta)
                  AND (@ClienteIdentificacion IS NULL OR c.Identificacion = @ClienteIdentificacion)
                  AND (@LibroId IS NULL OR dv.LibroId = @LibroId)
                ORDER BY v.Fecha DESC;
            ";

            using var cmd = new MySqlCommand(sql, conexion);

            cmd.Parameters.AddWithValue("@Desde", request.Desde);
            cmd.Parameters.AddWithValue("@Hasta", request.Hasta);
            cmd.Parameters.AddWithValue("@ClienteIdentificacion", request.ClienteIdentificacion);
            cmd.Parameters.AddWithValue("@LibroId", request.LibroId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new VentaResponse(
                    reader.GetInt32("Id"),
                    reader.GetDateTime("Fecha"),
                    reader.GetString("Recibo"),
                    reader.GetString("Cliente"),
                    reader.GetString("Usuario"),
                    reader.GetString("Libro"),
                    reader.GetString("Lote"),
                    reader.GetInt32("Cantidad"),
                    reader.GetDecimal("Precio")
                ));
            }

            return lista;
        }
    }
}