using System;

namespace MyEStory.Models.ViewModels
{
    public class TonKhoViewModel
    {
        // MÃ TỒN KHO

        public int? MaTonKho { get; set; }

        // THÔNG TIN SẢN PHẨM

        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; }
            = string.Empty;

        public int MaDanhMuc { get; set; }

        public string TenDanhMuc { get; set; }
            = string.Empty;

        public string? HinhAnh { get; set; }

        public decimal DonGia { get; set; }

        public decimal? GiaKhuyenMai { get; set; }

        public bool TrangThaiSanPham { get; set; }

        // THÔNG TIN TỒN KHO

        public int SoLuongTon { get; set; }

        public DateTime? NgayCapNhat { get; set; }

        // NGƯỠNG CẢNH BÁO

        public const int NguongCanhBao = 10;

        // TRẠNG THÁI TỒN KHO

        public string TrangThaiTonKho
        {
            get
            {
                if (SoLuongTon == 0)
                {
                    return "Hết hàng";
                }

                if (SoLuongTon <= NguongCanhBao)
                {
                    return "Sắp hết hàng";
                }

                return "Còn hàng";
            }
        }

        // CLASS CSS TRẠNG THÁI

        public string MauTrangThai
        {
            get
            {
                if (SoLuongTon == 0)
                {
                    return "tk-status-danger";
                }

                if (SoLuongTon <= NguongCanhBao)
                {
                    return "tk-status-warning";
                }

                return "tk-status-success";
            }
        }

        // GIÁ TRỊ TỒN KHO THEO GIÁ BÁN NIÊM YẾT

        public decimal GiaTriTonKho
        {
            get
            {
                return SoLuongTon * DonGia;
            }
        }
    }
}