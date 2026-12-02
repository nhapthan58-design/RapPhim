namespace RapPhim.Data
{
    public static class CauHinhLuuTru
    {
        public const string ENV_CONNECTION = "RAPPHIM_CONN";
        public const string TEN_FILE_CONNECTION = "connection.txt";

        public const string MAU_CONNECTION_LOCAL =
            "Server=.;Database=QLRapPhim;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;";

        public static string? LayConnectionString() =>
            LayConnectionString(Environment.GetEnvironmentVariable, DuongDanFileConnection(), File.Exists, File.ReadAllLines);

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
            }
            return null;
        }

        private static string DuongDanFileConnection()
        {
            string baseDir = Environment.GetEnvironmentVariable("RAPPHIM_DATA_DIR")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RapPhim");
            return Path.Combine(baseDir, TEN_FILE_CONNECTION);
        }

        public static bool DangDungSql => !string.IsNullOrWhiteSpace(LayConnectionString());

        public static ILichChieuRepository TaoRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn)
                ? new JsonLichChieuRepository()
                : new SqlLichChieuRepository(conn);
        }

        public static IDanhMucProvider TaoDanhMucProvider()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn)
                ? new MauDanhMucProvider()
                : new SqlDanhMucProvider(conn);
        }

        public static IVeDaBanProvider CreateSoldTicketCounterProvider()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn) ? new BoDemVeDaBanProvider() : new SqlSoldTicketCounterProvider(conn);
        }


        public static IRepository<RapPhim.Models.Ghe> TaoGheRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn)
                ? new JsonGheRepository()
                : new SqlGheRepository(conn);
        }

        public static ITicketSalesRepository CreateTicketSalesRepository()
        {
            string? conn = LayConnectionString();
            return string.IsNullOrWhiteSpace(conn) ? new JsonTicketSalesRepository() : new SqlTicketSalesRepository(conn);
        }
    }
}
