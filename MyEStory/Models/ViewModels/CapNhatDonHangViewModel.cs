using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MyEStory.Models.ViewModels
{
    public class CapNhatDonHangViewModel
    {
        public long MaDonHang { get; set; }

        public DonHangViewModel ThongTin { get; set; }
            = new();

        // TRANG THAI HIEN TAI

        public int MaTrangThaiHienTai { get; set; }

        public string TenTrangThaiHienTai { get; set; }
            = string.Empty;

        // TRANG THAI MOI

        [Display(Name = "Trạng thái đơn hàng")]

        [Range(1, int.MaxValue,
            ErrorMessage = "Vui lòng chọn trạng thái.")]

        public int MaTrangThaiMoi { get; set; }

        // DANH SACH TRANG THAI DUOC PHEP

        public List<SelectListItem> DanhSachTrangThai
        { get; set; } = new();

        // THONG TIN VAN CHUYEN

        public VanChuyenViewModel VanChuyen
        { get; set; } = new();

        // GHI CHU DON HANG

        [Display(Name = "Ghi chú")]
        [StringLength(500,
            ErrorMessage = "Ghi chú tối đa 500 ký tự.")]

        public string? GhiChu { get; set; }
    }
}