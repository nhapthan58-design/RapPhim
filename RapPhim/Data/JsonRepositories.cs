using System.Text.Json;
using RapPhim.Models;

namespace RapPhim.Data
{
    public interface IRepository<T>
    {
        bool HasData();
        List<T> LoadAll();
        void SaveAll(IEnumerable<T> items);
    }

    public class JsonRepositoryBase<T> : IRepository<T>
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
        private readonly string _filePath;

        public JsonRepositoryBase(string fileName)
        {
            string baseDir = Environment.GetEnvironmentVariable("RAPPHIM_DATA_DIR")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RapPhim");
            _filePath = Path.Combine(baseDir, fileName);
        }

        public string FilePath => _filePath;

        public bool HasData() => File.Exists(_filePath);

        public List<T> LoadAll()
        {
            if (!File.Exists(_filePath)) return new List<T>();

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<T>>(json, Options) ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }

        public void SaveAll(IEnumerable<T> items)
        {
            try
            {
                string? dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                string tmp = _filePath + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(items, Options));
                File.Move(tmp, _filePath, overwrite: true);
            }
            catch
            {
                // Ignore persistence errors in read-only / test environments
            }
        }
    }

    public class JsonPhimRepository : JsonRepositoryBase<Phim>
    {
        public JsonPhimRepository() : base("phim.json") { }
    }

    public class JsonPhongChieuRepository : JsonRepositoryBase<PhongChieu>
    {
        public JsonPhongChieuRepository() : base("phongchieu.json") { }
    }

    public class JsonGheRepository : JsonRepositoryBase<Ghe>
    {
        public JsonGheRepository() : base("ghe.json") { }
    }
}
