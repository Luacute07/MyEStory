using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MyEStory.Models.ViewModels
{
    public class SanPhamViewModel : IValidatableObject
    {
        public int MaSanPham { get; set; }

        // DANH MỤC

        [Display(Name = "Danh mục")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Vui lòng chọn danh mục.")]
        public int MaDanhMuc { get; set; }

        // NHÀ CUNG CẤP

        [Display(Name = "Nhà cung cấp")]
        public int? MaNhaCungCap { get; set; }

        // TÊN SẢN PHẨM

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [StringLength(255,
            ErrorMessage = "Tên sản phẩm tối đa 255 ký tự.")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; } = string.Empty;

        // MÔ TẢ

        [Display(Name = "Mô tả sản phẩm")]
        public string? MoTa { get; set; }

        // ĐƠN GIÁ

        [Required(ErrorMessage = "Vui lòng nhập đơn giá.")]
        [Range(typeof(decimal), "0", "9999999999999999.99",
            ErrorMessage = "Đơn giá không hợp lệ.")]
        [Display(Name = "Đơn giá")]
        public decimal DonGia { get; set; }

        // GIÁ KHUYẾN MÃI

        [Range(typeof(decimal), "0", "9999999999999999.99",
            ErrorMessage = "Giá khuyến mãi không hợp lệ.")]
        [Display(Name = "Giá khuyến mãi")]
        public decimal? GiaKhuyenMai { get; set; }

        // TỒN KHO

        [Range(0, int.MaxValue,
            ErrorMessage = "Số lượng tồn không được âm.")]
        [Display(Name = "Số lượng tồn kho")]
        public int SoLuongTon { get; set; }

        // HÌNH ẢNH ĐẠI DIỆN

        public string? HinhAnhHienTai { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public IFormFile? FileAnh { get; set; }

        // HÌNH ẢNH BỔ SUNG

        public string? AnhPhuHienTai { get; set; }

        [Display(Name = "Ảnh bổ sung")]
        public IFormFile? FileAnhPhu { get; set; }

        // TRẠNG THÁI

        [Display(Name = "Đang kinh doanh")]
        public bool TrangThai { get; set; } = true;

        // THÔNG TIN BỔ SUNG

        public int SoLuotXem { get; set; }

        public DateTime NgayTao { get; set; }

        // DANH SÁCH DROPDOWN

        public List<SelectListItem> DanhSachDanhMuc
        {
            get;
            set;
        } = new();

        public List<SelectListItem> DanhSachNhaCungCap
        {
            get;
            set;
        } = new();

        // KIỂM TRA NGHIỆP VỤ

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (GiaKhuyenMai.HasValue
                && GiaKhuyenMai.Value >= DonGia)
            {
                yield return new ValidationResult(
                    "Giá khuyến mãi phải nhỏ hơn đơn giá.",
                    new[] { nameof(GiaKhuyenMai) });
            }
        }
        // ======================================
        // THONG TIN SEO
        // ======================================

        [StringLength(255)]
        [Display(Name = "Đường dẫn thân thiện")]
        public string? Slug { get; set; }

        [StringLength(255)]
        [Display(Name = "Tiêu đề SEO")]
        public string? SeoTitle { get; set; }

        [StringLength(500)]
        [Display(Name = "Mô tả SEO")]
        public string? SeoDescription { get; set; }
    }
}