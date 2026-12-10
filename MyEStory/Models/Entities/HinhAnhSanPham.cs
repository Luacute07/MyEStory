using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("HinhAnhSanPham")]
public partial class HinhAnhSanPham
{
    [Key]
    public int MaHinhAnh { get; set; }

    public int MaSanPham { get; set; }

    [StringLength(500)]
    public string DuongDan { get; set; } = null!;

    public int ThuTu { get; set; }

    public bool AnhChinh { get; set; }

    [ForeignKey("MaSanPham")]
    [InverseProperty("HinhAnhSanPham")]
    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
