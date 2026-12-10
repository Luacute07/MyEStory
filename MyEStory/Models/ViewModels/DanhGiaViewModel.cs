using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MyEStory.Models.ViewModels;

// ==========================================
// 1. VIEWMODEL TONG HOP DANH GIA SAN PHAM
// ==========================================

public class DanhGiaViewModel
{
    public int MaSanPham { get; set; }

    public string TenSanPham { get; set; } = string.Empty;

    public double DiemTrungBinh { get; set; }

    public int TongDanhGia { get; set; }

    public int Tong5Sao { get; set; }

    public int Tong4Sao { get; set; }

    public int Tong3Sao { get; set; }

    public int Tong2Sao { get; set; }

    public int Tong1Sao { get; set; }

    public bool DaDangNhap { get; set; }

    public bool DaMuaHang { get; set; }

    public bool DaDanhGia { get; set; }

    public bool CoTheDanhGia { get; set; }

    public string? ThongBao { get; set; }

    public int? LocSoSao { get; set; }

    public string SapXep { get; set; } = "moi-nhat";

    public int TrangHienTai { get; set; } = 1;

    public int KichThuocTrang { get; set; } = 5;

    public int TongKetQua { get; set; }

    public int TongSoTrang =>
        (int)Math.Ceiling(
            (double)TongKetQua /
            Math.Max(1, KichThuocTrang)
        );

    public List<DanhGiaItemViewModel> DanhGias
    { get; set; } = new();

    public DanhGiaItemViewModel? DanhGiaCuaToi
    { get; set; }

    public bool CoDanhGia => TongDanhGia > 0;

    // Tinh ty le phan tram tung muc sao

    public double TyLe5Sao => TinhTyLe(Tong5Sao);

    public double TyLe4Sao => TinhTyLe(Tong4Sao);

    public double TyLe3Sao => TinhTyLe(Tong3Sao);

    public double TyLe2Sao => TinhTyLe(Tong2Sao);

    public double TyLe1Sao => TinhTyLe(Tong1Sao);

    private double TinhTyLe(int soLuong)
    {
        return TongDanhGia == 0
            ? 0
            : Math.Round(
                (double)soLuong / TongDanhGia * 100,
                1
            );
    }
}


// ==========================================
// 2. VIEWMODEL CHI TIET MOT DANH GIA
// ==========================================

public class DanhGiaItemViewModel
{
    public long MaDanhGia { get; set; }

    public int MaNguoiDung { get; set; }

    public int MaSanPham { get; set; }

    public string HoTen { get; set; } = string.Empty;

    public string? AnhDaiDien { get; set; }

    public int SoSao { get; set; }

    public string? NoiDung { get; set; }

    public DateTime NgayDanhGia { get; set; }

    public bool TrangThai { get; set; }

    public bool DaMuaHang { get; set; }

    public bool LaDanhGiaCuaToi { get; set; }

    public bool CoNoiDung =>
        !string.IsNullOrWhiteSpace(NoiDung);

    public string TenTrangThai =>
        TrangThai ? "Đang hiển thị" : "Đã ẩn";

    public string NoiDungSoSao => SoSao switch
    {
        5 => "Rất hài lòng",
        4 => "Hài lòng",
        3 => "Bình thường",
        2 => "Không hài lòng",
        1 => "Rất không hài lòng",
        _ => "Chưa đánh giá"
    };
}


// ==========================================
// 3. VIEWMODEL THEM VA SUA DANH GIA
// ==========================================

public class DanhGiaRequestViewModel
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Sản phẩm không hợp lệ.")]
    public int MaSanPham { get; set; }

    [Range(1, 5,
        ErrorMessage = "Vui lòng chọn từ 1 đến 5 sao.")]
    public int SoSao { get; set; }

    [StringLength(2000,
        ErrorMessage = "Nội dung không được vượt quá 2000 ký tự.")]
    public string? NoiDung { get; set; }
}


// ==========================================
// 4. VIEWMODEL KET QUA XU LY AJAX
// ==========================================

public class DanhGiaResultViewModel
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public long? MaDanhGia { get; set; }

    public int MaSanPham { get; set; }

    public double DiemTrungBinh { get; set; }

    public int TongDanhGia { get; set; }

    public bool DaDanhGia { get; set; }

    public bool CoTheDanhGia { get; set; }
}


// ==========================================
// 5. VIEWMODEL THONG KE DANH GIA
// ==========================================

public class ThongKeDanhGiaViewModel
{
    public int MaSanPham { get; set; }

    public double DiemTrungBinh { get; set; }

    public int TongDanhGia { get; set; }

    public int Tong5Sao { get; set; }

    public int Tong4Sao { get; set; }

    public int Tong3Sao { get; set; }

    public int Tong2Sao { get; set; }

    public int Tong1Sao { get; set; }
}


// ==========================================
// 6. VIEWMODEL QUAN LY DANH GIA ADMIN
// ==========================================

public class QuanLyDanhGiaViewModel
{
    public string? Keyword { get; set; }

    public int? SoSao { get; set; }

    public bool? TrangThai { get; set; }

    public int TongDanhGia { get; set; }

    public int TongDangHienThi { get; set; }

    public int TongDaAn { get; set; }

    public double DiemTrungBinh { get; set; }

    public int TrangHienTai { get; set; } = 1;

    public int KichThuocTrang { get; set; } = 10;

    public int TongKetQua { get; set; }

    public int TongSoTrang =>
        (int)Math.Ceiling(
            (double)TongKetQua /
            Math.Max(1, KichThuocTrang)
        );

    public List<QuanLyDanhGiaItemViewModel> DanhGias
    { get; set; } = new();
}

public class QuanLyDanhGiaItemViewModel
    : DanhGiaItemViewModel
{
    public string TenSanPham { get; set; } = string.Empty;

    public string? HinhAnhSanPham { get; set; }
}