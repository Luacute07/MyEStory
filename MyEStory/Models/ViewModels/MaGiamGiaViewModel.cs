using System;

namespace MyEStory.Models.ViewModels;

public class MaGiamGiaViewModel
{
    public int MaVoucher { get; set; }

    public string TenMaGiamGia { get; set; } = string.Empty;

    public string LoaiGiamGia { get; set; } = string.Empty;

    public decimal GiaTriGiam { get; set; }

    public decimal? GiamToiDa { get; set; }

    public decimal DonHangToiThieu { get; set; }

    public int SoLuong { get; set; }

    public int SoLuotDaSuDung { get; set; }

    public DateTime NgayBatDau { get; set; }

    public DateTime NgayKetThuc { get; set; }

    public bool TrangThai { get; set; }

    public int SoLuongConLai =>
        Math.Max(0, SoLuong - SoLuotDaSuDung);

    public string TenLoaiGiamGia =>
        LoaiGiamGia == "PhanTram"
            ? "Phần trăm"
            : "Số tiền cố định";

    public string HienThiGiaTriGiam =>
        LoaiGiamGia == "PhanTram"
            ? $"{GiaTriGiam:0.##}%"
            : $"{GiaTriGiam:N0} đ";

    public string TenTrangThai
    {
        get
        {
            if (!TrangThai)
                return "Đã tắt";

            if (DateTime.Now >= NgayKetThuc)
                return "Hết hạn";

            if (DateTime.Now < NgayBatDau)
                return "Chưa bắt đầu";

            if (SoLuongConLai == 0)
                return "Hết lượt sử dụng";

            return "Đang hiệu lực";
        }
    }

    public string MauTrangThai => TenTrangThai switch
    {
        "Đang hiệu lực" => "mg-success",
        "Chưa bắt đầu" => "mg-info",
        "Hết hạn" => "mg-danger",
        "Hết lượt sử dụng" => "mg-warning",
        _ => "mg-secondary"
    };
}