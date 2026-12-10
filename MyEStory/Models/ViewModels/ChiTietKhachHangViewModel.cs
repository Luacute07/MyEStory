namespace MyEStory.Models.ViewModels;

public class ChiTietKhachHangViewModel
{
    public KhachHangViewModel ThongTin { get; set; } = new();

    public DiaChiKhachHangViewModel? DiaChi { get; set; }

    public List<DonHangKhachHangViewModel> DonHangs
    {
        get;
        set;
    } = new();

    public int SoLuongDanhGia { get; set; }

    public int SoLuongYeuThich { get; set; }

    public int SoLuongMaGiamGia { get; set; }
}

// ==========================================
// DIA CHI KHACH HANG
// ==========================================

public class DiaChiKhachHangViewModel
{
    public int MaDiaChi { get; set; }

    public string TenNguoiNhan { get; set; } = string.Empty;

    public string SoDienThoai { get; set; } = string.Empty;

    public string TinhThanh { get; set; } = string.Empty;

    public string PhuongXa { get; set; } = string.Empty;

    public string DiaChiChiTiet { get; set; } = string.Empty;

    public bool MacDinh { get; set; }

    public string DiaChiDayDu =>
        $"{DiaChiChiTiet}, {PhuongXa}, {TinhThanh}";
}

// ==========================================
// LICH SU DON HANG
// ==========================================

public class DonHangKhachHangViewModel
{
    public long MaDonHang { get; set; }

    public int MaTrangThai { get; set; }

    public DateTime NgayDat { get; set; }

    public string TenNguoiNhan { get; set; } = string.Empty;

    public decimal TongTienHang { get; set; }

    public decimal PhiVanChuyen { get; set; }

    public decimal TienGiamGia { get; set; }

    public decimal? TongThanhToan { get; set; }
}