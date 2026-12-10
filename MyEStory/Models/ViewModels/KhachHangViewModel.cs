namespace MyEStory.Models.ViewModels;

public class KhachHangViewModel
{
    public int MaNguoiDung { get; set; }

    public string HoTen { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? SoDienThoai { get; set; }

    public string? GioiTinh { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? AnhDaiDien { get; set; }

    public bool TrangThai { get; set; }

    public DateTime NgayTao { get; set; }

    public int SoLuongDonHang { get; set; }

    public decimal TongGiaTriDonHang { get; set; }

    public string TenTrangThai =>
        TrangThai ? "Đang hoạt động" : "Bị khóa";
}