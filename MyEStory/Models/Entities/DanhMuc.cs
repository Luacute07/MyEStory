using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("DanhMuc")]
[Index("TenDanhMuc", Name = "UQ_DanhMuc_TenDanhMuc", IsUnique = true)]
public partial class DanhMuc
{
    [Key]
    public int MaDanhMuc { get; set; }

    [StringLength(100)]
    public string TenDanhMuc { get; set; } = null!;

    [StringLength(500)]
    public string? HinhAnh { get; set; }

    [StringLength(500)]
    public string? MoTa { get; set; }

    public bool TrangThai { get; set; }

    [InverseProperty("MaDanhMucNavigation")]
    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
