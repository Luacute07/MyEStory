using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("VanChuyen")]
[Index("MaDonHang", Name = "UQ_VanChuyen_MaDonHang", IsUnique = true)]
public partial class VanChuyen
{
    [Key]
    public long MaVanChuyen { get; set; }

    public long MaDonHang { get; set; }

    [StringLength(100)]
    public string? DonViVanChuyen { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? MaVanDon { get; set; }

    [Precision(0)]
    public DateTime? NgayGiaoHang { get; set; }

    [Precision(0)]
    public DateTime? NgayNhanHang { get; set; }

    [StringLength(50)]
    public string TrangThai { get; set; } = null!;

    [ForeignKey("MaDonHang")]
    [InverseProperty("VanChuyen")]
    public virtual DonHang MaDonHangNavigation { get; set; } = null!;
}
