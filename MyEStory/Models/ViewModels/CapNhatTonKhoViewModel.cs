using System;
using System.ComponentModel.DataAnnotations;

namespace MyEStory.Models.ViewModels
{
    public class CapNhatTonKhoViewModel
    {
        public int? MaTonKho { get; set; }

        public int MaSanPham { get; set; }

        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; }
            = string.Empty;

        public string? HinhAnh { get; set; }

        public string TenDanhMuc { get; set; }
            = string.Empty;

        [Display(Name = "Số lượng tồn hiện tại")]
        public int SoLuongHienTai { get; set; }

        // NHẬP THÊM HÀNG

        [Display(Name = "Số lượng nhập thêm")]
        [Range(0, int.MaxValue,
            ErrorMessage = "Số lượng nhập không hợp lệ.")]
        public int SoLuongNhap { get; set; }

        // ĐIỀU CHỈNH TỒN KHO

        [Display(Name = "Số lượng tồn mới")]
        [Range(0, int.MaxValue,
            ErrorMessage = "Số lượng tồn không được âm.")]
        public int SoLuongMoi { get; set; }

        [Display(Name = "Ngày cập nhật")]
        public DateTime? NgayCapNhat { get; set; }
    }
}