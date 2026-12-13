using System.ComponentModel.DataAnnotations;

namespace MyEStory.Models.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên người nhận.")]
    [StringLength(100)]
    [Display(Name = "Tên người nhận")]
    public string TenNguoiNhan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"^0[0-9]{9}$",
        ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")]
    [Display(Name = "Số điện thoại")]
    public string SoDienThoai { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành phố.")]
    [StringLength(100)]
    public string TinhThanh { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập phường/xã.")]
    [StringLength(100)]
    public string PhuongXa { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ chi tiết.")]
    [StringLength(255)]
    public string DiaChiChiTiet { get; set; } = string.Empty;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [StringLength(50)]
    public string? MaGiamGia { get; set; }

    [Required]
    [RegularExpression("^(COD|PayPal|VNPay)$",
        ErrorMessage = "Phương thức thanh toán không hợp lệ.")]
    public string PhuongThucThanhToan { get; set; } = "COD";

    public bool LuuDiaChi { get; set; }

    public string CheckoutToken { get; set; } = string.Empty;

    public List<CheckoutItemViewModel> Items { get; set; } = new();

    public decimal TongTienGoc =>
        Items.Sum(x => x.DonGia * x.SoLuong);

    public decimal TongTienHang =>
        Items.Sum(x => x.ThanhTien);

    public decimal TienTietKiem =>
        TongTienGoc - TongTienHang;

    public decimal PhiVanChuyen { get; set; }

    public decimal TienGiamGia { get; set; }

    public decimal TongThanhToan =>
        Math.Max(0, TongTienHang + PhiVanChuyen - TienGiamGia);

    public int TongSoLuong =>
        Items.Sum(x => x.SoLuong);

    public bool CoTheDatHang =>
        Items.Count > 0;

    public string? ThongBaoVoucher { get; set; }
}


// ======================================
// SAN PHAM DAT HANG
// ======================================

public class CheckoutItemViewModel
{
    public int MaSanPham { get; set; }

    public string TenSanPham { get; set; } = string.Empty;

    public string? HinhAnh { get; set; }

    public int SoLuong { get; set; }

    public int SoLuongTon { get; set; }

    public decimal DonGia { get; set; }

    public decimal GiaBan { get; set; }

    public decimal GiamGia =>
        DonGia - GiaBan;

    public decimal ThanhTien =>
        GiaBan * SoLuong;
}


// ======================================
// KET QUA KIEM TRA VOUCHER
// ======================================

public class VoucherResultViewModel
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public int? MaVoucher { get; set; }

    public decimal TienGiamGia { get; set; }
}


// ======================================
// KET QUA DAT HANG
// ======================================

public class CheckoutResultViewModel
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public long? MaDonHang { get; set; }

    public string PhuongThucThanhToan { get; set; } = "COD";

    public decimal TongThanhToan { get; set; }

    public List<int> SanPhamDaMua { get; set; } = new();
}