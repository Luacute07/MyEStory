using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MyEStory.Models.ViewModels;

public class CapNhatBannerViewModel : IValidatableObject
{
    public int MaBanner { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề.")]
    [StringLength(255)]
    [Display(Name = "Tiêu đề Banner")]
    public string TieuDe { get; set; } = string.Empty;

    public string? HinhAnhHienTai { get; set; }

    [Display(Name = "Hình ảnh Banner")]
    public IFormFile? FileAnh { get; set; }

    [StringLength(500)]
    [Display(Name = "Liên kết quảng cáo")]
    public string? LienKet { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "Thứ tự không được âm.")]
    [Display(Name = "Thứ tự hiển thị")]
    public int ThuTu { get; set; } = 1;

    [Required]
    [Display(Name = "Ngày bắt đầu")]
    public DateTime NgayBatDau { get; set; } =
        DateTime.Now;

    [Display(Name = "Ngày kết thúc")]
    public DateTime? NgayKetThuc { get; set; }

    [Display(Name = "Kích hoạt Banner")]
    public bool TrangThai { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (NgayBatDau == default)
        {
            yield return new ValidationResult(
                "Ngày bắt đầu không hợp lệ.",
                new[] { nameof(NgayBatDau) });
        }

        if (NgayKetThuc.HasValue &&
            NgayKetThuc.Value <= NgayBatDau)
        {
            yield return new ValidationResult(
                "Ngày kết thúc phải sau ngày bắt đầu.",
                new[] { nameof(NgayKetThuc) });
        }

        if (!string.IsNullOrWhiteSpace(LienKet))
        {
            string link = LienKet.Trim();

            bool lienKetNoiBo =
                link.StartsWith("/") &&
                !link.StartsWith("//") &&
                !link.Contains('\\') &&
                !link.Any(char.IsControl);

            bool lienKetBenNgoai =
                Uri.TryCreate(
                    link,
                    UriKind.Absolute,
                    out var uri)
                &&
                (uri.Scheme == Uri.UriSchemeHttp ||
                 uri.Scheme == Uri.UriSchemeHttps)
                &&
                !string.IsNullOrWhiteSpace(uri.Host)
                &&
                !link.Contains('\\') &&
                !link.Any(char.IsControl);

            if (!lienKetNoiBo && !lienKetBenNgoai)
            {
                yield return new ValidationResult(
                    "Liên kết không hợp lệ.",
                    new[] { nameof(LienKet) });
            }
        }
    }
}