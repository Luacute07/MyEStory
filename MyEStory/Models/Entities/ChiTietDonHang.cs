using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("ChiTietDonHang")]
[Index("MaDonHang", "MaSanPham", Name = "UQ_ChiTietDonHang_DonHang_SanPham", IsUnique = true)]
public partial class ChiTietDonHang
{
    [Key]
    public long MaChiTiet { get; set; }

    public long MaDonHang { get; set; }

    public int MaSanPham { get; set; }

    public int SoLuong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGia { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiamGia { get; set; }

    [Column(TypeName = "decimal(30, 2)")]
    public decimal? ThanhTien { get; set; }

    [ForeignKey("MaDonHang")]
    [InverseProperty("ChiTietDonHangs")]
    public virtual DonHang MaDonHangNavigation { get; set; } = null!;

    [ForeignKey("MaSanPham")]
    [InverseProperty("ChiTietDonHangs")]
    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
