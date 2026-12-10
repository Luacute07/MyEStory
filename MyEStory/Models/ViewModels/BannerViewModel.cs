using System;

namespace MyEStory.Models.ViewModels;

public class BannerViewModel
{
    public int MaBanner { get; set; }

    public string TieuDe { get; set; } = string.Empty;

    public string HinhAnh { get; set; } = string.Empty;

    public string? LienKet { get; set; }

    public int ThuTu { get; set; }

    public DateTime NgayBatDau { get; set; }

    public DateTime? NgayKetThuc { get; set; }

    public bool TrangThai { get; set; }

    public string TrangThaiHienThi
    {
        get
        {
            if (!TrangThai)
                return "Đang ẩn";

            if (NgayBatDau > DateTime.Now)
                return "Chưa bắt đầu";

            if (NgayKetThuc.HasValue &&
                NgayKetThuc.Value <= DateTime.Now)
                return "Đã hết hạn";

            return "Đang hiển thị";
        }
    }

    public string MauTrangThai
    {
        get
        {
            return TrangThaiHienThi switch
            {
                "Đang hiển thị" => "bn-status-success",
                "Chưa bắt đầu" => "bn-status-info",
                "Đã hết hạn" => "bn-status-danger",
                _ => "bn-status-secondary"
            };
        }
    }
}