using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Index("MaNguoiDung", "MaSanPham", Name = "UQ_DanhGia_NguoiDung_SanPham", IsUnique = true)]
public partial class DanhGium
{
    [Key]
    public long MaDanhGia { get; set; }

    public int MaNguoiDung { get; set; }

    public int MaSanPham { get; set; }

    public int SoSao { get; set; }

    [StringLength(2000)]
    public string? NoiDung { get; set; }

    [Precision(0)]
    public DateTime NgayDanhGia { get; set; }

    public bool TrangThai { get; set; }

    [ForeignKey("MaNguoiDung")]
    [InverseProperty("DanhGia")]
    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;

    [ForeignKey("MaSanPham")]
    [InverseProperty("DanhGia")]
    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
