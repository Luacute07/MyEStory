using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("DiaChi")]
public partial class DiaChi
{
    [Key]
    public int MaDiaChi { get; set; }

    public int MaNguoiDung { get; set; }

    [StringLength(100)]
    public string TenNguoiNhan { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string SoDienThoai { get; set; } = null!;

    [StringLength(100)]
    public string TinhThanh { get; set; } = null!;

    [StringLength(100)]
    public string PhuongXa { get; set; } = null!;

    [StringLength(255)]
    public string DiaChiChiTiet { get; set; } = null!;

    public bool MacDinh { get; set; }

    [ForeignKey("MaNguoiDung")]
    [InverseProperty("DiaChi")]
    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;
}
