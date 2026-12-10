using System.ComponentModel.DataAnnotations;

namespace MyEStory.Models.ViewModels
{
    public class NhaCungCapViewModel
    {
        // MÃ NHÀ CUNG CẤP

        public int MaNhaCungCap { get; set; }

        // TÊN NHÀ CUNG CẤP

        [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp.")]
        [StringLength(150,
            ErrorMessage = "Tên nhà cung cấp tối đa 150 ký tự.")]
        [Display(Name = "Tên nhà cung cấp")]
        public string TenNhaCungCap { get; set; } = string.Empty;

        // EMAIL

        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [StringLength(255)]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        // SỐ ĐIỆN THOẠI

        [StringLength(15,
            ErrorMessage = "Số điện thoại tối đa 15 ký tự.")]
        [RegularExpression(@"^\+?[0-9]{8,15}$",
            ErrorMessage = "Số điện thoại không hợp lệ.")]
        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        // ĐỊA CHỈ

        [StringLength(255,
            ErrorMessage = "Địa chỉ tối đa 255 ký tự.")]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        // TRẠNG THÁI

        [Display(Name = "Đang hoạt động")]
        public bool TrangThai { get; set; } = true;

        // THỐNG KÊ SẢN PHẨM

        [Display(Name = "Số lượng sản phẩm")]
        public int SoLuongSanPham { get; set; }
    }
}