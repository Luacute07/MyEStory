using System;
using System.Collections.Generic;
using MyEStory.Models.Entities;

namespace MyEStory.Models.ViewModels
{
    public class DanhSachSanPhamViewModel
    {
        // =====================================
        // 1. DU LIEU HIEN THI
        // =====================================

        public List<HomeProductViewModel> SanPhams
        {
            get;
            set;
        } = new();

        public List<DanhMuc> DanhMucs
        {
            get;
            set;
        } = new();


        // =====================================
        // 2. TIM KIEM VA BO LOC
        // =====================================

        public string? Keyword { get; set; }

        public int? MaDanhMuc { get; set; }

        public decimal? GiaTu { get; set; }

        public decimal? GiaDen { get; set; }

        public bool ConHang { get; set; }

        public bool KhuyenMai { get; set; }

        public string SapXep { get; set; } = "moinhat";


        // =====================================
        // 3. PHAN TRANG
        // =====================================

        public int TrangHienTai { get; set; } = 1;

        public int KichThuocTrang { get; set; } = 12;

        public int TongSanPham { get; set; }

        public int TongSoTrang =>
            (int)Math.Ceiling(
                (double)TongSanPham / KichThuocTrang
            );

        public bool CoTrangTruoc =>
            TrangHienTai > 1;

        public bool CoTrangSau =>
            TrangHienTai < TongSoTrang;

        public int SanPhamBatDau =>
            TongSanPham == 0
                ? 0
                : (TrangHienTai - 1) *
                  KichThuocTrang + 1;

        public int SanPhamKetThuc =>
            Math.Min(
                TrangHienTai * KichThuocTrang,
                TongSanPham
            );


        // =====================================
        // 4. THONG TIN BO LOC
        // =====================================

        public string? TenDanhMucDangChon
        {
            get;
            set;
        }

        public string? ThongBao { get; set; }

        public bool DangLoc =>
            !string.IsNullOrWhiteSpace(Keyword) ||
            MaDanhMuc.HasValue ||
            GiaTu.HasValue ||
            GiaDen.HasValue ||
            ConHang ||
            KhuyenMai;
    }
}