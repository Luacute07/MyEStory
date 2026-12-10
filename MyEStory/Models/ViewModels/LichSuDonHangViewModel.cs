using System;
using System.Collections.Generic;
using System.Linq;

namespace MyEStory.Models.ViewModels;

// ==========================================
// 1. DANH SACH DON HANG CUA KHACH HANG
// ==========================================

public class LichSuDonHangViewModel
{
    public string? Keyword { get; set; }

    public int? MaTrangThai { get; set; }

    public int TongDonHang { get; set; }

    public int ChoXacNhan { get; set; }

    public int DaXacNhan { get; set; }

    public int DangChuanBi { get; set; }

    public int DangGiaoHang { get; set; }

    public int HoanThanh { get; set; }

    public int DaHuy { get; set; }

    public int TrangHienTai { get; set; } = 1;

    public int KichThuocTrang { get; set; } = 10;

    public int TongKetQua { get; set; }

    public int TongSoTrang =>
        (int)Math.Ceiling(
            (double)TongKetQua /
            Math.Max(1, KichThuocTrang));

    public List<DonHangCuaToiItemViewModel>
        DonHangs
    { get; set; } = new();
}


// ==========================================
// 2. THONG TIN TUNG DON HANG
// ==========================================

public class DonHangCuaToiItemViewModel
{
    public long MaDonHang { get; set; }

    public DateTime NgayDat { get; set; }

    public int MaTrangThai { get; set; }

    public string TenTrangThai { get; set; }
        = string.Empty;

    public decimal TongTienHang { get; set; }

    public decimal PhiVanChuyen { get; set; }

    public decimal TienGiamGia { get; set; }

    public decimal TongThanhToan { get; set; }

    public string PhuongThuc { get; set; }
        = string.Empty;

    public string TrangThaiThanhToan { get; set; }
        = string.Empty;

    public List<SanPhamDaMuaViewModel>
        SanPhams
    { get; set; } = new();

    public int TongSoLuong =>
        SanPhams.Sum(x => x.SoLuong);

    public bool DaThanhToan =>
        TrangThaiThanhToan == "Đã thanh toán";

    public bool DaHuy =>
        MaTrangThai == 6;

    public bool DaHoanThanh =>
        MaTrangThai == 5;

    public bool CoTheThanhToanPayPal =>
        PhuongThuc == "PayPal"
        && TrangThaiThanhToan == "Chờ thanh toán"
        && !DaHuy
        && !DaHoanThanh
        && TongThanhToan > 0;

    public bool CoTheTheoDoi =>
        MaTrangThai >= 1
        && MaTrangThai <= 5;

    public string TrangThaiCss =>
        MaTrangThai switch
        {
            1 => "order-status-pending",
            2 => "order-status-confirmed",
            3 => "order-status-preparing",
            4 => "order-status-shipping",
            5 => "order-status-completed",
            6 => "order-status-cancelled",
            _ => "order-status-default"
        };

    public string ThanhToanCss =>
        TrangThaiThanhToan switch
        {
            "Đã thanh toán" =>
                "order-payment-paid",

            "Chờ thanh toán" =>
                "order-payment-pending",

            "Thất bại" =>
                "order-payment-failed",

            "Đã hoàn tiền" =>
                "order-payment-refunded",

            _ => "order-payment-default"
        };
}


// ==========================================
// 3. SAN PHAM TRONG DON HANG
// ==========================================

public class SanPhamDaMuaViewModel
{
    public int MaSanPham { get; set; }

    public string TenSanPham { get; set; }
        = string.Empty;

    public string? HinhAnh { get; set; }

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public decimal GiamGia { get; set; }

    public decimal GiaBan =>
        DonGia - GiamGia;

    public decimal ThanhTien { get; set; }
    // ==========================================
    // THONG TIN DANH GIA SAN PHAM
    // ==========================================

    public long? MaDanhGia { get; set; }

    public bool DaDanhGia => MaDanhGia.HasValue;

    public bool CoTheDanhGia { get; set; }

    public int SoSaoDanhGia { get; set; } = 5;

    public string? NoiDungDanhGia { get; set; }

    public DateTime? NgayDanhGia { get; set; }

    public bool? TrangThaiDanhGia { get; set; }
}


// ==========================================
// 4. CHI TIET DON HANG
// ==========================================

public class ChiTietDonHangCuaToiViewModel
    : DonHangCuaToiItemViewModel
{
    public string TenNguoiNhan { get; set; }
        = string.Empty;

    public string SoDienThoai { get; set; }
        = string.Empty;

    public string DiaChiGiaoHang { get; set; }
        = string.Empty;

    public string? GhiChu { get; set; }

    public string? MaGiamGia { get; set; }

    public string? MaGiaoDich { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public decimal? SoTienNgoaiTe { get; set; }

    public string? LoaiTienTe { get; set; }

    public decimal? TyGia { get; set; }

    public VanChuyenCuaToiViewModel?
        VanChuyen
    { get; set; }

    public List<TienTrinhDonHangViewModel>
        TienTrinh
    { get; set; } = new();
}


// ==========================================
// 5. THONG TIN VAN CHUYEN
// ==========================================

public class VanChuyenCuaToiViewModel
{
    public string? DonViVanChuyen { get; set; }

    public string? MaVanDon { get; set; }

    public DateTime? NgayGiaoHang { get; set; }

    public DateTime? NgayNhanHang { get; set; }

    public string TrangThai { get; set; }
        = string.Empty;
}


// ==========================================
// 6. TIEN TRINH DON HANG
// ==========================================

public class TienTrinhDonHangViewModel
{
    public int MaTrangThai { get; set; }

    public string TieuDe { get; set; }
        = string.Empty;

    public string MoTa { get; set; }
        = string.Empty;

    public string Icon { get; set; }
        = string.Empty;

    public DateTime? ThoiGian { get; set; }

    public bool DaHoanThanh { get; set; }

    public bool DangThucHien { get; set; }

    public string CssClass =>
        DaHoanThanh
            ? "order-step-completed"
            : DangThucHien
                ? "order-step-active"
                : "order-step-pending";
}