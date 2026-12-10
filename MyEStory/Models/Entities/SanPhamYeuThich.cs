using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("SanPhamYeuThich")]
[Index("MaNguoiDung", "MaSanPham", Name = "UQ_SanPhamYeuThich_NguoiDung_SanPham", IsUnique = true)]
public partial class SanPhamYeuThich
{
    [Key]
    public long MaYeuThich { get; set; }

    public int MaNguoiDung { get; set; }

    public int MaSanPham { get; set; }

    [Precision(0)]
    public DateTime NgayThem { get; set; }

    [ForeignKey("MaNguoiDung")]
    [InverseProperty("SanPhamYeuThiches")]
    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;

    [ForeignKey("MaSanPham")]
    [InverseProperty("SanPhamYeuThiches")]
    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
