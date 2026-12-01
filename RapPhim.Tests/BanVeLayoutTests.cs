using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Tests;

public class BanVeLayoutTests
{
    [Theory]
    [InlineData(10, 920)]
    [InlineData(12, 920)]
    [InlineData(20, 1200)]
    public void TinhChieuRongSoDo_KhongCatGhe(int soCot, int expected)
    {
        Assert.Equal(expected, BanVeLayoutService.TinhChieuRongSoDo(soCot));
    }

    [Fact]
    public void DoiTrangThaiChon_ChonRoiBoChon()
    {
        var selected = new HashSet<int>();
        Assert.True(BanVeLayoutService.DoiTrangThaiChon(selected, 15));
        Assert.Contains(15, selected);
        Assert.False(BanVeLayoutService.DoiTrangThaiChon(selected, 15));
        Assert.DoesNotContain(15, selected);
    }

    [Fact]
    public void CoTheChonGhe_GheTrongVaChuaBan_ChoPhepChon()
    {
        var ghe = new Ghe { TrangThai = "Trống" };
        Assert.True(BanVeLayoutService.CoTheChonGhe(ghe, daBan: false));
    }

    [Fact]
    public void CoTheChonGhe_GheDaBan_KhongChoPhepChon()
    {
        var ghe = new Ghe { TrangThai = "Trống" };
        Assert.False(BanVeLayoutService.CoTheChonGhe(ghe, daBan: true));
    }

    [Fact]
    public void CoTheChonGhe_GheBaoTri_KhongChoPhepChon()
    {
        var ghe = new Ghe { TrangThai = "Bảo trì" };
        Assert.False(BanVeLayoutService.CoTheChonGhe(ghe, daBan: false));
    }
}
