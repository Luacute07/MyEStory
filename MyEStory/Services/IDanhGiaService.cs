using System.Collections.Generic;
using System.Threading.Tasks;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services;

public interface IDanhGiaService
{
    // ======================================
    // 1. CHUC NANG KHACH HANG
    // ======================================

    Task<DanhGiaViewModel> LayDanhSachAsync(
        int maSanPham,
        int? maNguoiDung = null,
        int? locSoSao = null,
        string sapXep = "moi-nhat",
        int page = 1,
        int pageSize = 5
    );

    Task<bool> KiemTraDaMuaHangAsync(
        int maNguoiDung,
        int maSanPham
    );

    Task<bool> KiemTraDaDanhGiaAsync(
        int maNguoiDung,
        int maSanPham
    );

    Task<DanhGiaResultViewModel> ThemAsync(
        int maNguoiDung,
        DanhGiaRequestViewModel model
    );

    Task<DanhGiaResultViewModel> CapNhatAsync(
        int maNguoiDung,
        DanhGiaRequestViewModel model
    );

    Task<DanhGiaResultViewModel> XoaAsync(
        int maNguoiDung,
        int maSanPham
    );


    // ======================================
    // 2. THONG KE DANH GIA
    // ======================================

    Task<ThongKeDanhGiaViewModel> LayThongKeAsync(
        int maSanPham
    );

    Task<Dictionary<int, ThongKeDanhGiaViewModel>>
        LayThongKeNhieuSanPhamAsync(
            IEnumerable<int> maSanPhams
        );


    // ======================================
    // 3. CHUC NANG QUAN LY ADMIN
    // ======================================

    Task<QuanLyDanhGiaViewModel> LayDanhSachAdminAsync(
        string? keyword = null,
        int? soSao = null,
        bool? trangThai = null,
        int page = 1,
        int pageSize = 10
    );

    Task<DanhGiaResultViewModel> CapNhatTrangThaiAsync(
        long maDanhGia,
        bool trangThai
    );
}