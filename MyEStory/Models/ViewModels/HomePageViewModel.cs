using MyEStory.Models.Entities;

namespace MyEStory.Models.ViewModels
{
    public class HomePageViewModel
    {
        public List<Banner> Banners { get; set; } = new();

        public List<DanhMuc> DanhMucs { get; set; } = new();

        public List<HomeProductViewModel> FlashSale { get; set; } = new();

        public List<HomeProductViewModel> SanPhamNoiBat { get; set; } = new();

        public List<HomeProductViewModel> SanPhamGoiY { get; set; } = new();

        public string? Keyword { get; set; }

        public int? MaDanhMuc { get; set; }
    }

    public class HomeProductViewModel
    {
        public int MaSanPham { get; set; }

        public int MaDanhMuc { get; set; }

        public string TenSanPham { get; set; } = string.Empty;

        public string TenDanhMuc { get; set; } = string.Empty;

        public string? HinhAnh { get; set; }

        public decimal DonGia { get; set; }

        public decimal? GiaKhuyenMai { get; set; }

        public int SoLuongTon { get; set; }

        public int SoLuotXem { get; set; }

        public DateTime NgayTao { get; set; }

        public bool CoKhuyenMai =>
            GiaKhuyenMai.HasValue &&
            GiaKhuyenMai.Value >= 0 &&
            GiaKhuyenMai.Value < DonGia;

        public decimal GiaBan =>
            CoKhuyenMai ? GiaKhuyenMai!.Value : DonGia;

        public bool ConHang => SoLuongTon > 0;

        public int PhanTramGiam =>
            CoKhuyenMai && DonGia > 0
                ? (int)Math.Round(
                    (DonGia - GiaBan) / DonGia * 100)
                : 0;
        public double DiemTrungBinh { get; set; }

        public int TongDanhGia { get; set; }
        public string? Slug { get; set; }
    }
}