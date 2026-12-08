namespace RapPhim.Data
{
    /// <summary>
    /// Single composition root for storage &amp; provider configuration of the Showtime module.
    /// If a SQL Server connection string is configured, the module uses the team database (RapPhim_Database.sql);
    /// otherwise it falls back to local JSON files + sample catalog so the app still runs on any machine.
    ///
    /// Connection string sources (first one found wins):
    ///   1. Environment variable RAPPHIM_CONN
    ///   2. File %AppData%\RapPhim\connection.txt (first non-empty line; lives outside the git repo)
    /// Never commit a connection string or password to GitHub.
    /// </summary>
    public static class CauHinhLuuTru
    {
        public const string ENV_CONNECTION = "RAPPHIM_CONN";
        public const string TEN_FILE_CONNECTION = "connection.txt";

        /// <summary>Connection string for the local default SQL Server instance with Windows authentication.</summary>
        public const string MAU_CONNECTION_LOCAL =
            "Server=.;Database=QLRapPhim;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;";

        /// <summary>Resolve the connection string using the real environment and file system.</summary>
        public static string? LayConnectionString() =>
            LayConnectionString(Environment.GetEnvironmentVariable, DuongDanFileConnection(), File.Exists, File.ReadAllLines);

        /// <summary>Pure overload (testable): resolve the connection string from injected sources.</summary>
        public static string? LayConnectionString(
            Func<string, string?> getEnv,
            string duongDanFile,
            Func<string, bool> fileExists,
            Func<string, string[]> readLines)
        {
            string? fromEnv = getEnv(ENV_CONNECTION);
            if (!string.IsNullOrWhiteSpace(fromEnv)) return fromEnv.Trim();

            try
            {
                if (fileExists(duongDanFile))
                {
                    string? line = readLines(duongDanFile).FirstOrDefault(l => !string.IsNullOrWhiteSpace(l));
                    if (!string.IsNullOrWhiteSpace(line)) return line.Trim();
                }
            }
            catch (Exception)
            {
                // Unreadable file: behave as "not configured" instead of crashing the app.
            }
            return null;
        }

        private static string DuongDanFileConnection()
        {
            string baseDir = Environment.GetEnvironmentVariable("RAPPHIM_DATA_DIR")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RapPhim");
            return Path.Combine(baseDir, TEN_FILE_CONNECTION);
        }

        /// <summary>True when a SQL connection string is configured.</summary>
        public static bool DangDungSql => !string.IsNullOrWhiteSpace(LayConnectionString());

        /// <summary>
        /// Creates the showtime repository: SQL Server when configured, otherwise JSON file.
        /// </summary>
        public static ILichChieuRepository TaoRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn)
                ? new JsonLichChieuRepository()
                : new SqlLichChieuRepository(conn);
        }

        /// <summary>
        /// Creates the read-only movie &amp; room catalog provider: SQL Phim/PhongChieu tables when configured,
        /// otherwise the built-in sample catalog.
        /// </summary>
        public static IDanhMucProvider TaoDanhMucProvider()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn)
                ? new MauDanhMucProvider()
                : new SqlDanhMucProvider(conn);
        }

        /// <summary>
        /// Creates the sold-ticket counter provider.
        /// Khi Khôi lưu ghế 'Đã bán' thì đổi sang provider đếm ghế đã bán theo suất.
        /// </summary>
        public static IVeDaBanProvider CreateSoldTicketCounterProvider()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn) ? new BoDemVeDaBanProvider() : new SqlSoldTicketCounterProvider(conn);
        }


        /// <summary>Movie repository: SQL Server when configured, otherwise JSON file.</summary>
        public static IRepository<RapPhim.Models.Phim> TaoPhimRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn)
                ? new JsonPhimRepository()
                : new SqlPhimRepository(conn);
        }

        /// <summary>Screening room repository: SQL Server when configured, otherwise JSON file.</summary>
        public static IRepository<RapPhim.Models.PhongChieu> TaoPhongChieuRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn)
                ? new JsonPhongChieuRepository()
                : new SqlPhongChieuRepository(conn);
        }

        /// <summary>Seat layout uses the same active storage mode as ticket sales: SQL or JSON.</summary>
        public static IRepository<RapPhim.Models.Ghe> TaoGheRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn)
                ? new JsonGheRepository()
                : new SqlGheRepository(conn);
        }

        /// <summary>Revenue statistics use SQL when configured and the shared ticket-sales JSON store otherwise.</summary>
        public static IThongKeRepository TaoThongKeRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn) ? new JsonThongKeRepository() : new SqlThongKeRepository(conn);
        }

        public static ITicketSalesRepository CreateTicketSalesRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn) ? new JsonTicketSalesRepository() : new SqlTicketSalesRepository(conn);
        }
    }
}
