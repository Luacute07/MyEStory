using System;
using System.Collections.Generic;

namespace MyEStory.Models.ViewModels
{
    // ==========================================
    // 1. VIEWMODEL DANH SACH DANH GIA
    // ==========================================

    public class AdminDanhGiaViewModel
    {
        // BO LOC

        public string? Keyword { get; set; }

        public int? SoSao { get; set; }

        public bool? TrangThai { get; set; }

        public DateTime? TuNgay { get; set; }

        public DateTime? DenNgay { get; set; }

        public string SapXep { get; set; } = "moi-nhat";


        // THONG KE

        public int TongDanhGia { get; set; }

        public int DangHienThi { get; set; }

        public int DaBiAn { get; set; }

        public double DiemTrungBinh { get; set; }

        public int Tong5Sao { get; set; }

        public int Tong4Sao { get; set; }

        public int Tong3Sao { get; set; }

        public int Tong2Sao { get; set; }

        public int Tong1Sao { get; set; }


        // PHAN TRANG

        public int TrangHienTai { get; set; } = 1;

        public int KichThuocTrang { get; set; } = 10;

        public int TongKetQua { get; set; }

        public int TongSoTrang =>
            KichThuocTrang > 0
                ? (int)Math.Ceiling(
                    TongKetQua / (double)KichThuocTrang)
                : 0;


        // THONG BAO

        public string? ThongBao { get; set; }


        // DANH SACH

        public List<AdminDanhGiaItemViewModel> DanhGias
        {
            get; set;
        } = new();
    }


    // ==========================================
    // 2. THONG TIN MOT DANH GIA
    // ==========================================

    public class AdminDanhGiaItemViewModel
    {
        public long MaDanhGia { get; set; }

        public int MaNguoiDung { get; set; }

        public string HoTen { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? AnhDaiDien { get; set; }

        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; } = string.Empty;

        public string? HinhAnh { get; set; }

        public int SoSao { get; set; }

        public string? NoiDung { get; set; }

        public DateTime NgayDanhGia { get; set; }

        public bool TrangThai { get; set; }


        // THUOC TINH HO TRO GIAO DIEN

        public string TenTrangThai =>
            TrangThai
                ? "Đang hiển thị"
                : "Đã bị ẩn";

        public string TrangThaiCss =>
            TrangThai
                ? "success"
                : "danger";

        public bool CoNoiDung =>
            !string.IsNullOrWhiteSpace(NoiDung);

        public string NoiDungRutGon =>
            string.IsNullOrWhiteSpace(NoiDung)
                ? "Không có nhận xét"
                : NoiDung.Length > 100
                    ? NoiDung.Substring(0, 100) + "..."
                    : NoiDung;
    }


    // ==========================================
    // 3. CHI TIET DANH GIA
    // ==========================================

    public class AdminDanhGiaDetailsViewModel
        : AdminDanhGiaItemViewModel
    {
        public string? SoDienThoai { get; set; }

        public bool TrangThaiNguoiDung { get; set; }

        public bool TrangThaiSanPham { get; set; }

        public bool DaMuaHang { get; set; }

        public int TongDanhGiaSanPham { get; set; }

        public double DiemTrungBinhSanPham { get; set; }

        public int TongDanhGiaKhachHang { get; set; }
    }


    // ==========================================
    // 4. KET QUA CAP NHAT TRANG THAI
    // ==========================================

    public class AdminDanhGiaResultViewModel
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public long MaDanhGia { get; set; }

        public int MaSanPham { get; set; }

        public bool TrangThai { get; set; }

        public string TenTrangThai =>
            TrangThai
                ? "Đang hiển thị"
                : "Đã bị ẩn";
    }
}