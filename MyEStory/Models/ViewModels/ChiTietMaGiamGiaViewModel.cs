using System;
using System.Collections.Generic;

namespace MyEStory.Models.ViewModels;

public class ChiTietMaGiamGiaViewModel
{
    public MaGiamGiaViewModel ThongTin { get; set; }
        = new();

    public List<LichSuMaGiamGiaViewModel> LichSu { get; set; }
        = new();

    public decimal TongTienDaGiam { get; set; }
}

public class LichSuMaGiamGiaViewModel
{
    public long MaSuDung { get; set; }

    public int MaNguoiDung { get; set; }

    public string HoTen { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public long MaDonHang { get; set; }

    public DateTime NgaySuDung { get; set; }

    public decimal TienGiamGia { get; set; }

    public decimal? TongThanhToan { get; set; }
}