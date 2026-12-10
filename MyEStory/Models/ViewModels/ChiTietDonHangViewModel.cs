using System;
using System.Collections.Generic;

namespace MyEStory.Models.ViewModels
{
    public class ChiTietDonHangViewModel
    {
        public DonHangViewModel ThongTin { get; set; }
            = new();

        public List<SanPhamDonHangViewModel> SanPhams
        { get; set; } = new();

        public List<ThanhToanDonHangViewModel> ThanhToans
        { get; set; } = new();

        public VanChuyenViewModel? VanChuyen
        { get; set; }

        public string? TenMaGiamGia { get; set; }
    }

    // =====================================
    // SAN PHAM TRONG DON HANG
    // =====================================

    public class SanPhamDonHangViewModel
    {
        public long MaChiTiet { get; set; }

        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; }
            = string.Empty;

        public string? HinhAnh { get; set; }

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }

        public decimal GiamGia { get; set; }

        public decimal? ThanhTien { get; set; }
    }

    // =====================================
    // GIAO DICH THANH TOAN
    // =====================================

    public class ThanhToanDonHangViewModel
    {
        public long MaThanhToan { get; set; }

        public string PhuongThuc { get; set; }
            = string.Empty;

        public decimal SoTien { get; set; }

        public string? MaGiaoDich { get; set; }

        public string TrangThai { get; set; }
            = string.Empty;

        public DateTime? NgayThanhToan { get; set; }
    }
}