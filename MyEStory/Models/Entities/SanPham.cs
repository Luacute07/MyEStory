using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("SanPham")]
public partial class SanPham
{
    [Key]
    public int MaSanPham { get; set; }

    public int MaDanhMuc { get; set; }

    public int? MaNhaCungCap { get; set; }

    [StringLength(255)]
    public string TenSanPham { get; set; } = null!;
    [StringLength(255)]
    [Unicode(false)]
    public string? Slug { get; set; }

    [StringLength(255)]
    public string? SeoTitle { get; set; }

    [StringLength(500)]
    public string? SeoDescription { get; set; }

    public string? MoTa { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGia { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? GiaKhuyenMai { get; set; }

    [StringLength(500)]
    public string? HinhAnh { get; set; }

    public int SoLuotXem { get; set; }

    public bool TrangThai { get; set; }

    [Precision(0)]
    public DateTime NgayTao { get; set; }

    [InverseProperty("MaSanPhamNavigation")]
    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    [InverseProperty("MaSanPhamNavigation")]
    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    [InverseProperty("MaSanPhamNavigation")]
    public virtual HinhAnhSanPham? HinhAnhSanPham { get; set; }

    [ForeignKey("MaDanhMuc")]
    [InverseProperty("SanPhams")]
    public virtual DanhMuc MaDanhMucNavigation { get; set; } = null!;

    [ForeignKey("MaNhaCungCap")]
    [InverseProperty("SanPhams")]
    public virtual NhaCungCap? MaNhaCungCapNavigation { get; set; }

    [InverseProperty("MaSanPhamNavigation")]
    public virtual ICollection<SanPhamYeuThich> SanPhamYeuThiches { get; set; } = new List<SanPhamYeuThich>();

    [InverseProperty("MaSanPhamNavigation")]
    public virtual TonKho? TonKho { get; set; }
}
