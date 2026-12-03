using System.Security.Cryptography;
using System.Text;

namespace RapPhim.Services
{
    /// <summary>Hashes and verifies passwords (SHA256, 64-character HEX string; fits in MatKhau nvarchar(510)).</summary>
    public static class MatKhauHelper
    {
        public static string Bam(string matKhau) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(matKhau)));

        /// <summary>True if the stored value looks like a SHA256 hash (64 HEX characters).</summary>
        public static bool LaDaBam(string? giaTri)
        {
            if (giaTri == null || giaTri.Length != 64) return false;
            foreach (char c in giaTri)
                if (!Uri.IsHexDigit(c)) return false;
            return true;
        }

        /// <summary>
        /// Compares the entered password with the stored value.
        /// - Stored as a hash: compares the hash of the entered password.
        /// - Still plain text (old sample data from the SQL script): compares directly, then it is upgraded to a hash after login.
        /// Note: the hash string itself can never be used as a password.
        /// </summary>
        public static bool Khop(string? daLuu, string matKhauNhap)
        {
            if (string.IsNullOrEmpty(daLuu)) return false;
            if (LaDaBam(daLuu))
                return string.Equals(daLuu, Bam(matKhauNhap), StringComparison.OrdinalIgnoreCase);
            return string.Equals(daLuu, matKhauNhap, StringComparison.Ordinal);
        }
    }
}
