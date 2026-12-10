using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("TonKho")]
[Index("MaSanPham", Name = "UQ_TonKho_MaSanPham", IsUnique = true)]
public partial class TonKho
{
    [Key]
    public int MaTonKho { get; set; }

    public int MaSanPham { get; set; }

    public int SoLuongTon { get; set; }

    [Precision(0)]
    public DateTime NgayCapNhat { get; set; }

    [ForeignKey("MaSanPham")]
    [InverseProperty("TonKho")]
    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
