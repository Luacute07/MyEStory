using System;
using System.Collections.Generic;
using System.Linq;

namespace MyEStory.Models.ViewModels;

// ==========================================
// 1. DANH SACH SAN PHAM YEU THICH
// ==========================================

public class YeuThichViewModel
{
    public string? Keyword { get; set; }

    public string SapXep { get; set; } = "moi-nhat";

    public int TrangHienTai { get; set; } = 1;

    public int KichThuocTrang { get; set; } = 12;

    public int TongYeuThich { get; set; }

    public int TongKetQua { get; set; }

    public int TongConHang { get; set; }

    public int TongHetHang { get; set; }

    public int TongNgungBan { get; set; }

    public int TongKhuyenMai { get; set; }

    public int TongSoTrang =>
        (int)Math.Ceiling(
            (double)TongKetQua /
            Math.Max(1, KichThuocTrang));

    public List<SanPhamYeuThichItemViewModel>
        SanPhams
    { get; set; } = new();

    public bool CoSanPham =>
        SanPhams.Count > 0;
}


// ==========================================
// 2. THONG TIN SAN PHAM YEU THICH
// ==========================================

public class SanPhamYeuThichItemViewModel
{
    public long MaYeuThich { get; set; }

    public int MaSanPham { get; set; }

    public int MaDanhMuc { get; set; }

    public string TenSanPham { get; set; }
        = string.Empty;

    public string TenDanhMuc { get; set; }
        = string.Empty;

    public string? HinhAnh { get; set; }

    public decimal DonGia { get; set; }

    public decimal? GiaKhuyenMai { get; set; }

    public int SoLuongTon { get; set; }

    public int SoLuotXem { get; set; }

    public bool TrangThaiSanPham { get; set; }

    public bool TrangThaiDanhMuc { get; set; }

    public DateTime NgayThem { get; set; }

    // KIEM TRA SAN PHAM DANG BAN

    public bool DangBan =>
        TrangThaiSanPham
        && TrangThaiDanhMuc;

    // KIEM TRA KHUYEN MAI

    public bool CoKhuyenMai =>
        GiaKhuyenMai.HasValue
        && GiaKhuyenMai.Value >= 0
        && GiaKhuyenMai.Value < DonGia;

    // GIA BAN THUC TE

    public decimal GiaBan =>
        CoKhuyenMai
            ? GiaKhuyenMai!.Value
            : DonGia;

    // PHAN TRAM GIAM GIA

    public int PhanTramGiam =>
        CoKhuyenMai && DonGia > 0
            ? (int)Math.Round(
                (DonGia - GiaBan)
                / DonGia * 100)
            : 0;

    // SO TIEN TIET KIEM

    public decimal TienTietKiem =>
        DonGia - GiaBan;

    // KIEM TRA TON KHO

    public bool ConHang =>
        DangBan && SoLuongTon > 0;

    public bool SapHetHang =>
        DangBan
        && SoLuongTon > 0
        && SoLuongTon <= 10;

    // CHO PHEP THEM VAO GIO HANG

    public bool CoTheMua =>
        ConHang;

    // TRANG THAI HIEN THI

    public string TenTrangThai =>
        !DangBan
            ? "Ngừng kinh doanh"
            : SoLuongTon <= 0
                ? "Hết hàng"
                : SapHetHang
                    ? "Sắp hết hàng"
                    : "Còn hàng";

    // CSS TRANG THAI

    public string TrangThaiCss =>
        !DangBan
            ? "wishlist-status-inactive"
            : SoLuongTon <= 0
                ? "wishlist-status-out"
                : SapHetHang
                    ? "wishlist-status-low"
                    : "wishlist-status-available";
}


// ==========================================
// 3. KET QUA THEM / XOA YEU THICH
// ==========================================

public class YeuThichResultViewModel
{
    public bool Success { get; set; }

    public string Message { get; set; }
        = string.Empty;

    public int MaSanPham { get; set; }

    public bool DaYeuThich { get; set; }

    public int TongYeuThich { get; set; }
}


// ==========================================
// 4. YEU CAU THEM / XOA YEU THICH
// ==========================================

public class YeuThichRequestViewModel
{
    public int MaSanPham { get; set; }

    public bool DaYeuThich { get; set; }
}