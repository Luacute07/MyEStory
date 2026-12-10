using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MyEStory.Models.ViewModels;

public class CapNhatMaGiamGiaViewModel : IValidatableObject
{
    public int MaVoucher { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã giảm giá.")]
    [StringLength(50)]
    [RegularExpression(
        @"^[A-Za-z0-9_-]+$",
        ErrorMessage = "Mã chỉ được chứa chữ, số, dấu gạch ngang và gạch dưới.")]
    [Display(Name = "Mã giảm giá")]
    public string TenMaGiamGia { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn loại giảm giá.")]
    [Display(Name = "Loại giảm giá")]
    public string LoaiGiamGia { get; set; } = "PhanTram";

    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ErrorMessage = "Giá trị giảm phải lớn hơn 0.")]
    [Display(Name = "Giá trị giảm")]
    public decimal GiaTriGiam { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ErrorMessage = "Giảm tối đa phải lớn hơn 0.")]
    [Display(Name = "Giảm tối đa")]
    public decimal? GiamToiDa { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99",
        ErrorMessage = "Đơn hàng tối thiểu không được âm.")]
    [Display(Name = "Đơn hàng tối thiểu")]
    public decimal DonHangToiThieu { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "Số lượng không được âm.")]
    [Display(Name = "Tổng số lượt sử dụng")]
    public int SoLuong { get; set; } = 100;

    [Display(Name = "Ngày bắt đầu")]
    public DateTime NgayBatDau { get; set; } = DateTime.Now;

    [Display(Name = "Ngày kết thúc")]
    public DateTime NgayKetThuc { get; set; }
        = DateTime.Now.AddDays(30);

    [Display(Name = "Kích hoạt mã giảm giá")]
    public bool TrangThai { get; set; } = true;

    public int SoLuotDaSuDung { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (LoaiGiamGia != "PhanTram" &&
            LoaiGiamGia != "SoTien")
        {
            yield return new ValidationResult(
                "Loại giảm giá không hợp lệ.",
                new[] { nameof(LoaiGiamGia) });
        }

        if (LoaiGiamGia == "PhanTram" &&
            GiaTriGiam > 100)
        {
            yield return new ValidationResult(
                "Phần trăm giảm không được vượt quá 100%.",
                new[] { nameof(GiaTriGiam) });
        }

        if (NgayKetThuc <= NgayBatDau)
        {
            yield return new ValidationResult(
                "Ngày kết thúc phải sau ngày bắt đầu.",
                new[] { nameof(NgayKetThuc) });
        }
    }
}