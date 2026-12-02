using System.Data;
using Microsoft.Data.SqlClient;

namespace RapPhim.Data
{
    public sealed class SqlSoldTicketCounterProvider : IVeDaBanProvider
    {
        private readonly string _connectionString;

        public SqlSoldTicketCounterProvider(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int DemVeDaBan(int showtimeId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT COUNT(1) FROM Ve WHERE MaLichChieu = @id AND TrangThai = N'\u0110\u00e3 b\u00e1n';", connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = showtimeId;
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}
