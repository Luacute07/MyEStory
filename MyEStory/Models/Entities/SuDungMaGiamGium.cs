using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Index("MaDonHang", Name = "UQ_SuDungMaGiamGia_DonHang", IsUnique = true)]
public partial class SuDungMaGiamGium
{
    [Key]
    public long MaSuDung { get; set; }

    public int MaVoucher { get; set; }

    public int MaNguoiDung { get; set; }

    public long MaDonHang { get; set; }

    [Precision(0)]
    public DateTime NgaySuDung { get; set; }

    [ForeignKey("MaDonHang")]
    [InverseProperty("SuDungMaGiamGium")]
    public virtual DonHang MaDonHangNavigation { get; set; } = null!;

    [ForeignKey("MaNguoiDung")]
    [InverseProperty("SuDungMaGiamGia")]
    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;

    [ForeignKey("MaVoucher")]
    [InverseProperty("SuDungMaGiamGia")]
    public virtual MaGiamGium MaVoucherNavigation { get; set; } = null!;
}
