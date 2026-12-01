using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Tests
{
    public class BanVeSeatMapTests
    {
        [Theory]
        [InlineData(12, 920)]
        [InlineData(20, 1200)]
        [InlineData(8, 920)]
        public void TinhChieuRong_DuChoTatCaCot(int soCot, int expected)
        {
            Assert.Equal(expected, SeatMapLogic.TinhChieuRong(soCot));
        }

        [Fact]
        public void ChonBoChonGhe_DoiTrangThai()
        {
            var selected = new HashSet<int>();
            Assert.True(SeatMapLogic.Toggle(selected, 105));
            Assert.Contains(105, selected);

            Assert.False(SeatMapLogic.Toggle(selected, 105));
            Assert.DoesNotContain(105, selected);
        }

        [Fact]
        public void GheDaBan_KhongTheChon()
        {
            var ghe = new Ghe { MaGhe = 55, TrangThai = "Trống" };
            var sold = new HashSet<int> { 55 };

            Assert.False(SeatMapLogic.CoTheChon(ghe, sold));
        }

        [Fact]
        public void GheBaoTri_KhongTheChon()
        {
            var ghe = new Ghe { MaGhe = 56, TrangThai = "Bảo trì" };

            Assert.False(SeatMapLogic.CoTheChon(ghe, new HashSet<int>()));
        }

        [Fact]
        public void GheTrong_ChuaBan_CoTheChon()
        {
            var ghe = new Ghe { MaGhe = 57, TrangThai = "Trống" };

            Assert.True(SeatMapLogic.CoTheChon(ghe, new HashSet<int>()));
        }
    }
}
