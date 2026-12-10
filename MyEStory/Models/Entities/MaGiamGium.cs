using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Index("TenMaGiamGia", Name = "UQ_MaGiamGia_TenMaGiamGia", IsUnique = true)]
public partial class MaGiamGium
{
    [Key]
    public int MaVoucher { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TenMaGiamGia { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string LoaiGiamGia { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaTriGiam { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? GiamToiDa { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonHangToiThieu { get; set; }

    public int SoLuong { get; set; }

    [Precision(0)]
    public DateTime NgayBatDau { get; set; }

    [Precision(0)]
    public DateTime NgayKetThuc { get; set; }

    public bool TrangThai { get; set; }

    [InverseProperty("MaVoucherNavigation")]
    public virtual ICollection<SuDungMaGiamGium> SuDungMaGiamGia { get; set; } = new List<SuDungMaGiamGium>();
}
