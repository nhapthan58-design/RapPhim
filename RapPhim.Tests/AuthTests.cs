using RapPhim.Models;
using RapPhim.Services;
using Xunit;

namespace RapPhim.Tests
{
    /// <summary>
    /// Tests for the login module: MatKhauHelper (hashing), XacThucService (demo-mode login)
    /// and PhienDangNhap (current user / roles).
    /// The SQL path of XacThucService needs a real database, so it is not covered here.
    /// </summary>

    // PhienDangNhap is global static state, so its tests must never run in parallel with other tests.
    [CollectionDefinition(PhienDangNhapCollection.Name, DisableParallelization = true)]
    public class PhienDangNhapCollection
    {
        public const string Name = "PhienDangNhap (shared static state)";
    }

    // ---------------------------------------------------------------------------------
    // MatKhauHelper
    // ---------------------------------------------------------------------------------
    public class MatKhauHelperTests
    {
        private const string HASH_123456 = "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92";
        private const string HASH_ADMIN123 = "240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9";

        [Theory]
        [InlineData("123456", HASH_123456)]
        [InlineData("admin123", HASH_ADMIN123)]
        public void Bam_ReturnsKnownSha256UpperHex(string input, string expected)
        {
            Assert.Equal(expected, MatKhauHelper.Bam(input));
        }

        [Fact]
        public void Bam_IsDeterministicAnd64HexChars()
        {
            string a = MatKhauHelper.Bam("abc12345");
            string b = MatKhauHelper.Bam("abc12345");

            Assert.Equal(a, b);
            Assert.Equal(64, a.Length);
            Assert.True(MatKhauHelper.LaDaBam(a));
        }

        [Fact]
        public void Bam_DifferentPasswords_GiveDifferentHashes()
        {
            Assert.NotEqual(MatKhauHelper.Bam("abc12345"), MatKhauHelper.Bam("abc12346"));
        }

        [Theory]
        [InlineData(null, false)]
        [InlineData("", false)]
        [InlineData("123456", false)]
        [InlineData("admin123", false)]
        [InlineData(HASH_123456, true)]
        public void LaDaBam_RecognizesHashes(string? value, bool expected)
        {
            Assert.Equal(expected, MatKhauHelper.LaDaBam(value));
        }

        [Fact]
        public void LaDaBam_RejectsWrongLengthAndNonHex()
        {
            Assert.False(MatKhauHelper.LaDaBam(new string('A', 63)));
            Assert.False(MatKhauHelper.LaDaBam(new string('A', 65)));
            Assert.False(MatKhauHelper.LaDaBam(new string('G', 64)));   // 'G' is not a hex digit
            Assert.True(MatKhauHelper.LaDaBam(new string('a', 64)));    // lower-case hex is accepted
        }

        [Fact]
        public void Khop_HashedStored_CorrectPassword_ReturnsTrue()
        {
            Assert.True(MatKhauHelper.Khop(HASH_123456, "123456"));
        }

        [Fact]
        public void Khop_HashedStored_AcceptsLowerCaseHash()
        {
            Assert.True(MatKhauHelper.Khop(HASH_123456.ToLowerInvariant(), "123456"));
        }

        [Fact]
        public void Khop_HashedStored_WrongPassword_ReturnsFalse()
        {
            Assert.False(MatKhauHelper.Khop(HASH_123456, "654321"));
            Assert.False(MatKhauHelper.Khop(HASH_123456, ""));
        }

        [Fact]
        public void Khop_HashedStored_CannotLoginWithTheHashItself()
        {
            // Pass-the-hash protection: typing the stored hash as the password must NOT work.
            Assert.False(MatKhauHelper.Khop(HASH_123456, HASH_123456));
        }

        [Fact]
        public void Khop_PlainTextStored_ComparesDirectly()
        {
            Assert.True(MatKhauHelper.Khop("admin123", "admin123"));
            Assert.False(MatKhauHelper.Khop("admin123", "Admin123"));   // case-sensitive
            Assert.False(MatKhauHelper.Khop("admin123", "admin1234"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Khop_NullOrEmptyStored_ReturnsFalse(string? stored)
        {
            Assert.False(MatKhauHelper.Khop(stored, "anything"));
            Assert.False(MatKhauHelper.Khop(stored, ""));
        }
    }

    // ---------------------------------------------------------------------------------
    // XacThucService (demo mode: no connection string -> built-in accounts)
    // ---------------------------------------------------------------------------------
    public class XacThucServiceDemoTests
    {
        [Fact]
        public void DangNhap_Admin_CorrectPassword_ReturnsManagerWithId1()
        {
            var tk = XacThucService.DangNhap("admin", "admin123", null, out string loi);

            Assert.NotNull(tk);
            Assert.Equal("", loi);
            Assert.Equal(1, tk!.MaNhanVien);
            Assert.Equal("admin", tk.TenDangNhap);
            Assert.Equal(PhienDangNhap.VAI_TRO_QUAN_LY, tk.VaiTro);
            Assert.Equal(PhienDangNhap.TRANG_THAI_HOAT_DONG, tk.TrangThai);
        }

        [Theory]
        [InlineData("staff1", 2)]
        [InlineData("staff2", 3)]
        public void DangNhap_Staff_CorrectPassword_ReturnsStaffWithMatchingId(string ten, int maNhanVien)
        {
            var tk = XacThucService.DangNhap(ten, "123456", null, out string loi);

            Assert.NotNull(tk);
            Assert.Equal("", loi);
            Assert.Equal(maNhanVien, tk!.MaNhanVien);
            Assert.Equal(PhienDangNhap.VAI_TRO_NHAN_VIEN, tk.VaiTro);
        }

        [Theory]
        [InlineData("admin", "sai123")]
        [InlineData("admin", "ADMIN123")]     // password is case-sensitive
        [InlineData("admin", "")]
        [InlineData("staff1", "admin123")]
        [InlineData("khongtontai", "123456")]
        [InlineData("", "admin123")]
        public void DangNhap_WrongCredentials_ReturnsNullWithMessage(string ten, string matKhau)
        {
            var tk = XacThucService.DangNhap(ten, matKhau, null, out string loi);

            Assert.Null(tk);
            Assert.Equal("Incorrect username or password.", loi);
        }

        [Fact]
        public void DangNhap_UsernameIsCaseInsensitiveAndTrimmed()
        {
            var tk = XacThucService.DangNhap("  ADMIN  ", "admin123", null, out string loi);

            Assert.NotNull(tk);
            Assert.Equal("", loi);
            Assert.Equal("admin", tk!.TenDangNhap);
        }

        [Fact]
        public void DangNhap_EmptyConnectionString_AlsoUsesDemoMode()
        {
            var tk = XacThucService.DangNhap("admin", "admin123", "   ", out _);

            Assert.NotNull(tk);
        }

        [Fact]
        public void DangNhap_OldSampleName_nhanvien1_IsNoLongerADemoAccount()
        {
            // The team database now uses staff1/staff2; the demo accounts must mirror it exactly.
            var tk = XacThucService.DangNhap("nhanvien1", "123456", null, out string loi);

            Assert.Null(tk);
            Assert.NotEqual("", loi);
        }
    }

    // ---------------------------------------------------------------------------------
    // PhienDangNhap (current user)
    // ---------------------------------------------------------------------------------
    [Collection(PhienDangNhapCollection.Name)]
    public class PhienDangNhapTests : IDisposable
    {
        public PhienDangNhapTests() => PhienDangNhap.DangXuat();

        public void Dispose() => PhienDangNhap.DangXuat();

        private static TaiKhoan TaoTaiKhoan(int ma, string ten, string hoTen, string vaiTro) =>
            new TaiKhoan { MaNhanVien = ma, TenDangNhap = ten, HoTen = hoTen, VaiTro = vaiTro };

        [Fact]
        public void NotLoggedIn_HasSafeDefaults()
        {
            Assert.False(PhienDangNhap.DaDangNhap);
            Assert.False(PhienDangNhap.LaQuanLy);
            Assert.Null(PhienDangNhap.NguoiDung);
            Assert.Equal(0, PhienDangNhap.MaNhanVien);
            Assert.Equal("", PhienDangNhap.HoTen);
        }

        [Fact]
        public void Manager_IsRecognized()
        {
            PhienDangNhap.DatNguoiDung(TaoTaiKhoan(1, "admin", "Manager", PhienDangNhap.VAI_TRO_QUAN_LY));

            Assert.True(PhienDangNhap.DaDangNhap);
            Assert.True(PhienDangNhap.LaQuanLy);
            Assert.Equal(1, PhienDangNhap.MaNhanVien);
            Assert.Equal("Manager", PhienDangNhap.HoTen);
        }

        [Fact]
        public void Staff_IsNotManager()
        {
            PhienDangNhap.DatNguoiDung(TaoTaiKhoan(2, "staff1", "Staff One", PhienDangNhap.VAI_TRO_NHAN_VIEN));

            Assert.True(PhienDangNhap.DaDangNhap);
            Assert.False(PhienDangNhap.LaQuanLy);
            Assert.Equal(2, PhienDangNhap.MaNhanVien);
        }

        [Fact]
        public void RoleCheck_IsCaseInsensitive()
        {
            PhienDangNhap.DatNguoiDung(TaoTaiKhoan(1, "admin", "Manager", "quanly"));

            Assert.True(PhienDangNhap.LaQuanLy);
        }

        [Fact]
        public void DangXuat_ClearsTheSession()
        {
            PhienDangNhap.DatNguoiDung(TaoTaiKhoan(1, "admin", "Manager", PhienDangNhap.VAI_TRO_QUAN_LY));

            PhienDangNhap.DangXuat();

            Assert.False(PhienDangNhap.DaDangNhap);
            Assert.False(PhienDangNhap.LaQuanLy);
            Assert.Equal(0, PhienDangNhap.MaNhanVien);
        }

        [Fact]
        public void YeuCauQuanLy_Manager_ReturnsTrueWithoutDialog()
        {
            PhienDangNhap.DatNguoiDung(TaoTaiKhoan(1, "admin", "Manager", PhienDangNhap.VAI_TRO_QUAN_LY));

            Assert.True(PhienDangNhap.YeuCauQuanLy());
        }

        // NOTE: the "not a Manager" path of YeuCauQuanLy() shows a MessageBox, which would block an automated
        // test run, so it is intentionally not tested here (it is checked manually in the app).
    }
}
