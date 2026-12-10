using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("DonHang")]
public partial class DonHang
{
    [Key]
    public long MaDonHang { get; set; }

    public int MaNguoiDung { get; set; }

    public int MaTrangThai { get; set; }

    [Precision(0)]
    public DateTime NgayDat { get; set; }

    [StringLength(100)]
    public string TenNguoiNhan { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string SoDienThoai { get; set; } = null!;

    [StringLength(500)]
    public string DiaChiGiaoHang { get; set; } = null!;
    [StringLength(100)]
    [Unicode(false)]
    public string? CheckoutToken { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TongTienHang { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal PhiVanChuyen { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TienGiamGia { get; set; }

    [Column(TypeName = "decimal(20, 2)")]
    public decimal? TongThanhToan { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [InverseProperty("MaDonHangNavigation")]
    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    [ForeignKey("MaNguoiDung")]
    [InverseProperty("DonHangs")]
    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;

    [ForeignKey("MaTrangThai")]
    [InverseProperty("DonHangs")]
    public virtual TrangThaiDonHang MaTrangThaiNavigation { get; set; } = null!;

    [InverseProperty("MaDonHangNavigation")]
    public virtual SuDungMaGiamGium? SuDungMaGiamGium { get; set; }

    [InverseProperty("MaDonHangNavigation")]
    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();

    [InverseProperty("MaDonHangNavigation")]
    public virtual VanChuyen? VanChuyen { get; set; }
}
