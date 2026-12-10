using MyEStory.Models.ViewModels;

namespace MyEStory.Services;

public interface ILichSuDonHangService
{
    // ==========================================
    // 1. LAY DANH SACH DON HANG CUA KHACH HANG
    // ==========================================

    Task<LichSuDonHangViewModel> LayDanhSachAsync(
        int maNguoiDung,
        string? keyword = null,
        int? maTrangThai = null,
        int page = 1,
        int pageSize = 10);


    // ==========================================
    // 2. LAY CHI TIET DON HANG
    // ==========================================

    Task<ChiTietDonHangCuaToiViewModel?>
        LayChiTietAsync(
            int maNguoiDung,
            long maDonHang);


    // ==========================================
    // 3. DEM SO DON HANG CHUA HOAN THANH
    // ==========================================

    Task<int> DemDonHangDangXuLyAsync(
        int maNguoiDung);


    // ==========================================
    // 4. KIEM TRA QUYEN SO HUU DON HANG
    // ==========================================

    Task<bool> KiemTraQuyenSoHuuAsync(
        int maNguoiDung,
        long maDonHang);
}