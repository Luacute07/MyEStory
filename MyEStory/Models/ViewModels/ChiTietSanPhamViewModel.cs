using System;
using System.Collections.Generic;

namespace MyEStory.Models.ViewModels
{
    public class ChiTietSanPhamViewModel
    {
        // =====================================
        // 1. THONG TIN SAN PHAM
        // =====================================

        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; } = "";

        public string? MoTa { get; set; }

        public int MaDanhMuc { get; set; }

        public string TenDanhMuc { get; set; } = "";

        public string? TenNhaCungCap { get; set; }

        public DateTime NgayTao { get; set; }

        public int SoLuotXem { get; set; }


        // =====================================
        // 2. HINH ANH
        // =====================================

        public string? HinhAnh { get; set; }

        public string? HinhAnhPhu { get; set; }


        // =====================================
        // 3. GIA SAN PHAM
        // =====================================

        public decimal DonGia { get; set; }

        public decimal? GiaKhuyenMai { get; set; }

        public bool CoKhuyenMai =>
            GiaKhuyenMai.HasValue &&
            GiaKhuyenMai.Value >= 0 &&
            GiaKhuyenMai.Value < DonGia;

        public decimal GiaBan =>
            CoKhuyenMai
                ? GiaKhuyenMai!.Value
                : DonGia;

        public decimal TienTietKiem =>
            CoKhuyenMai
                ? DonGia - GiaBan
                : 0;

        public int PhanTramGiam =>
            CoKhuyenMai && DonGia > 0
                ? (int)Math.Round(
                    (DonGia - GiaBan) / DonGia * 100
                )
                : 0;


        // =====================================
        // 4. TON KHO
        // =====================================

        public int SoLuongTon { get; set; }

        public bool ConHang =>
            SoLuongTon > 0;

        public bool SapHetHang =>
            SoLuongTon > 0 &&
            SoLuongTon <= 10;

        public string TrangThaiTonKho =>
            SoLuongTon <= 0
                ? "Hết hàng"
                : SoLuongTon <= 10
                    ? "Sắp hết hàng"
                    : "Còn hàng";


        // =====================================
        // 5. SO LUONG MUA
        // =====================================

        public int SoLuong =>
            ConHang ? 1 : 0;

        public decimal TamTinh =>
            GiaBan * SoLuong;


        // =====================================
        // 6. SAN PHAM LIEN QUAN
        // =====================================

        public List<HomeProductViewModel>
            SanPhamLienQuan
        { get; set; } = new();
        // =====================================
        // THONG TIN SEO
        // =====================================

        public string? Slug { get; set; }

        public string? SeoTitle { get; set; }

        public string? SeoDescription { get; set; }
    }
}