using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyEStory.Models.Entities;

[Table("LichSuSlug")]
[Index(nameof(SlugCu),
    Name = "UQ_LichSuSlug_SlugCu",
    IsUnique = true)]
public class LichSuSlug
{
    [Key]
    public int MaLichSu { get; set; }

    public int MaSanPham { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string SlugCu { get; set; } = null!;

    [Precision(0)]
    public DateTime NgayTao { get; set; }

    [ForeignKey(nameof(MaSanPham))]
    public virtual SanPham MaSanPhamNavigation
    {
        get;
        set;
    } = null!;
}