using System;

namespace MyEStory.Models.ViewModels
{
    public class DonHangViewModel
    {
        // THONG TIN DON HANG

        public long MaDonHang { get; set; }

        public DateTime NgayDat { get; set; }

        public int MaTrangThai { get; set; }

        public string TenTrangThai { get; set; }
            = string.Empty;

        // THONG TIN KHACH HANG

        public int MaNguoiDung { get; set; }

        public string HoTen { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string? AnhDaiDien { get; set; }

        // THONG TIN NHAN HANG

        public string TenNguoiNhan { get; set; }
            = string.Empty;

        public string SoDienThoai { get; set; }
            = string.Empty;

        public string DiaChiGiaoHang { get; set; }
            = string.Empty;

        // THONG TIN SAN PHAM

        public int SoLoaiSanPham { get; set; }

        public int TongSoLuong { get; set; }

        // THONG TIN GIA TRI DON HANG

        public decimal TongTienHang { get; set; }

        public decimal PhiVanChuyen { get; set; }

        public decimal TienGiamGia { get; set; }

        public decimal? TongThanhToan { get; set; }

        // THONG TIN THANH TOAN

        public string? PhuongThucThanhToan { get; set; }

        public string? TrangThaiThanhToan { get; set; }

        // THONG TIN VAN CHUYEN

        public string? DonViVanChuyen { get; set; }

        public string? MaVanDon { get; set; }

        public string? TrangThaiVanChuyen { get; set; }

        // GHI CHU

        public string? GhiChu { get; set; }
    }
}