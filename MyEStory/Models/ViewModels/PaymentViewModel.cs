namespace MyEStory.Models.ViewModels;

public class PaymentViewModel
{
    public long MaDonHang { get; set; }

    public long MaThanhToan { get; set; }

    public string TenNguoiNhan { get; set; } = string.Empty;

    public string PhuongThuc { get; set; } = string.Empty;

    public decimal TongTienHang { get; set; }

    public decimal PhiVanChuyen { get; set; }

    public decimal TienGiamGia { get; set; }

    public decimal TongThanhToan { get; set; }

    public decimal SoTienUsd { get; set; }

    public decimal TyGia { get; set; }

    public string LoaiTienTe { get; set; } = "USD";

    public string TrangThaiThanhToan { get; set; }
        = string.Empty;

    public string TrangThaiDonHang { get; set; }
        = string.Empty;

    public string? PayPalOrderId { get; set; }

    public string? MaGiaoDich { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public bool DaThanhToan =>
        TrangThaiThanhToan == "Đã thanh toán";

    public bool DaHuy { get; set; }
}