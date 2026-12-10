using System;
using System.ComponentModel.DataAnnotations;

namespace MyEStory.Models.ViewModels
{
    public class VanChuyenViewModel
    {
        public long? MaVanChuyen { get; set; }

        public long MaDonHang { get; set; }

        [Display(Name = "Đơn vị vận chuyển")]
        [StringLength(100)]
        public string? DonViVanChuyen { get; set; }

        [Display(Name = "Mã vận đơn")]
        [StringLength(100)]
        public string? MaVanDon { get; set; }

        [Display(Name = "Ngày giao hàng")]
        public DateTime? NgayGiaoHang { get; set; }

        [Display(Name = "Ngày nhận hàng")]
        public DateTime? NgayNhanHang { get; set; }

        [Display(Name = "Trạng thái vận chuyển")]
        [StringLength(50)]
        public string? TrangThai { get; set; }
    }
}