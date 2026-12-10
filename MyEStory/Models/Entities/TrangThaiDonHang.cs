using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("TrangThaiDonHang")]
[Index("TenTrangThai", Name = "UQ_TrangThaiDonHang_TenTrangThai", IsUnique = true)]
public partial class TrangThaiDonHang
{
    [Key]
    public int MaTrangThai { get; set; }

    [StringLength(50)]
    public string TenTrangThai { get; set; } = null!;

    [StringLength(255)]
    public string? MoTa { get; set; }

    [InverseProperty("MaTrangThaiNavigation")]
    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
}
