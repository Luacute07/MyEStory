using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("ThanhToan")]
public partial class ThanhToan
{
    [Key]
    public long MaThanhToan { get; set; }

    public long MaDonHang { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string PhuongThuc { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SoTien { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? MaGiaoDich { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? PayPalOrderId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SoTienNgoaiTe { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? LoaiTienTe { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TyGia { get; set; }

    [StringLength(50)]
    public string TrangThai { get; set; } = null!;

    [Precision(0)]
    public DateTime? NgayThanhToan { get; set; }

    [ForeignKey("MaDonHang")]
    [InverseProperty("ThanhToans")]
    public virtual DonHang MaDonHangNavigation { get; set; } = null!;
}
