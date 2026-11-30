using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace RapPhim.Tests
{
    /// <summary>
    /// Builds a throw-away SQL Server database (QLRapPhim_Test_xxxx) from the team script RapPhim_Database.sql,
    /// and drops it afterwards. Never touches the real QLRapPhim database.
    /// Server comes from env RAPPHIM_TEST_SQL (a connection string without Database), default: local default instance
    /// with Windows authentication. When SQL Server is not reachable, SQL tests are skipped (see <see cref="SqlFactAttribute"/>).
    /// </summary>
    public sealed class SqlTestDatabase : IDisposable
    {
        public static readonly string ServerConnection =
            Environment.GetEnvironmentVariable("RAPPHIM_TEST_SQL")
            ?? "Server=.;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;";

        private static readonly Lazy<bool> _reachable = new(() =>
        {
            try
            {
                using var conn = new SqlConnection(ServerConnection);
                conn.Open();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        });

        public static bool ServerReachable => _reachable.Value;

        public bool Available { get; }
        public string DbName { get; }
        public string ConnectionString { get; }

        public SqlTestDatabase()
        {
            DbName = "QLRapPhim_Test_" + Guid.NewGuid().ToString("N")[..8];
            ConnectionString = new SqlConnectionStringBuilder(ServerConnection) { InitialCatalog = DbName }.ConnectionString;

            if (!ServerReachable) return;

            string script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "RapPhim_Database.sql"));
            script = script.Replace("QLRapPhim", DbName);

            using var conn = new SqlConnection(ServerConnection);
            conn.Open();
            foreach (var batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(batch)) continue;
                using var cmd = new SqlCommand(batch, conn) { CommandTimeout = 60 };
                cmd.ExecuteNonQuery();
            }
            Available = true;
        }

        public void Dispose()
        {
            if (!Available) return;
            try
            {
                SqlConnection.ClearAllPools();
                using var conn = new SqlConnection(ServerConnection);
                conn.Open();
                using var cmd = new SqlCommand(
                    $"IF DB_ID(N'{DbName}') IS NOT NULL BEGIN ALTER DATABASE [{DbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{DbName}]; END",
                    conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                // Best effort cleanup of the temporary test database.
            }
        }
    }

    /// <summary>A [Fact] that is skipped (not failed) when SQL Server is not reachable on this machine.</summary>
    public sealed class SqlFactAttribute : FactAttribute
    {
        public SqlFactAttribute()
        {
            if (!SqlTestDatabase.ServerReachable)
                Skip = "SQL Server not reachable. Set RAPPHIM_TEST_SQL to run SQL integration tests.";
        }
    }
}
