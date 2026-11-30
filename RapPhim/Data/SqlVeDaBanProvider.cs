using System.Data;
using Microsoft.Data.SqlClient;

namespace RapPhim.Data
{
    public sealed class SqlVeDaBanProvider : IVeDaBanProvider
    {
        private readonly string _connectionString;

        public SqlVeDaBanProvider(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int DemVeDaBan(int maLichChieu)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Ve WHERE MaLichChieu = @id AND TrangThai = N'Đã bán';", conn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = maLichChieu;
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
