using System;
using System.Collections.Generic;

namespace MyEStory.Models.ViewModels;

public class ThongKeDoanhThuViewModel
{
    // 1. KHOANG THOI GIAN

    public DateTime TuNgay { get; set; }

    public DateTime DenNgay { get; set; }


    // 2. THONG KE DOANH THU

    public decimal TongDoanhThu { get; set; }

    public decimal DoanhThuHomNay { get; set; }

    public decimal DoanhThuThangNay { get; set; }

    public decimal TongGiaTriDonHang { get; set; }


    // 3. THONG KE DON HANG

    public int TongDonHang { get; set; }

    public int DonHoanThanh { get; set; }

    public int DonDaHuy { get; set; }

    public int DonDangXuLy { get; set; }

    public int TongKhachHangDatHang { get; set; }


    // 4. THONG KE SAN PHAM

    public long TongSanPhamDaBan { get; set; }


    // 5. TY LE HOAN THANH

    public decimal TyLeHoanThanh =>
        TongDonHang == 0
            ? 0
            : Math.Round(
                (decimal)DonHoanThanh
                / TongDonHang * 100,
                2
            );


    // 6. DU LIEU BIEU DO DOANH THU

    public List<DoanhThuTheoNgayViewModel>
        DoanhThuTheoNgay
    { get; set; } = new();


    // 7. DU LIEU TRANG THAI DON HANG

    public List<ThongKeTrangThaiViewModel>
        ThongKeTrangThai
    { get; set; } = new();


    // 8. DU LIEU THANH TOAN

    public List<ThongKeThanhToanViewModel>
        ThongKeThanhToan
    { get; set; } = new();


    // 9. TOP SAN PHAM BAN CHAY

    public List<SanPhamBanChayViewModel>
        TopSanPham
    { get; set; } = new();
}


// =========================================
// DOANH THU THEO NGAY
// =========================================

public class DoanhThuTheoNgayViewModel
{
    public DateTime Ngay { get; set; }

    public decimal DoanhThu { get; set; }

    public int SoDonHang { get; set; }
}


// =========================================
// THONG KE TRANG THAI DON HANG
// =========================================

public class ThongKeTrangThaiViewModel
{
    public int MaTrangThai { get; set; }

    public string TenTrangThai { get; set; }
        = string.Empty;

    public int SoLuong { get; set; }
}


// =========================================
// THONG KE PHUONG THUC THANH TOAN
// =========================================

public class ThongKeThanhToanViewModel
{
    public string PhuongThuc { get; set; }
        = string.Empty;

    public int SoGiaoDich { get; set; }

    public decimal DoanhThu { get; set; }
}


// =========================================
// SAN PHAM BAN CHAY
// =========================================

public class SanPhamBanChayViewModel
{
    public int MaSanPham { get; set; }

    public string TenSanPham { get; set; }
        = string.Empty;

    public string? HinhAnh { get; set; }

    public string TenDanhMuc { get; set; }
        = string.Empty;

    public long SoLuongDaBan { get; set; }

    public decimal GiaTriBanHang { get; set; }
}