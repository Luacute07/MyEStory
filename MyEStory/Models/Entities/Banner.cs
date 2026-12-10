using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("Banner")]
public partial class Banner
{
    [Key]
    public int MaBanner { get; set; }

    [StringLength(255)]
    public string TieuDe { get; set; } = null!;

    [StringLength(500)]
    public string HinhAnh { get; set; } = null!;

    [StringLength(500)]
    public string? LienKet { get; set; }

    public int ThuTu { get; set; }

    [Precision(0)]
    public DateTime NgayBatDau { get; set; }

    [Precision(0)]
    public DateTime? NgayKetThuc { get; set; }

    public bool TrangThai { get; set; }
}
