namespace MyEStory.Models.ViewModels
{
    public class CartItemViewModel
    {
        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; } = "";

        public string TenDanhMuc { get; set; } = "";

        public string? HinhAnh { get; set; }

        public decimal DonGia { get; set; }

        public decimal? GiaKhuyenMai { get; set; }

        public int SoLuong { get; set; }

        public int SoLuongTon { get; set; }

        public bool TrangThai { get; set; }

        public bool DuocChon { get; set; } = true;


        // KIEM TRA KHUYEN MAI

        public bool CoKhuyenMai =>
            GiaKhuyenMai.HasValue &&
            GiaKhuyenMai.Value >= 0 &&
            GiaKhuyenMai.Value < DonGia;


        // GIA BAN THUC TE

        public decimal GiaBan =>
            CoKhuyenMai
                ? GiaKhuyenMai!.Value
                : DonGia;


        // KIEM TRA TON KHO

        public bool ConHang =>
            TrangThai && SoLuongTon > 0;


        public bool HopLe =>
            ConHang &&
            SoLuong >= 1 &&
            SoLuong <= SoLuongTon;


        // THANH TIEN

        public decimal ThanhTienGoc =>
            DonGia * SoLuong;


        public decimal ThanhTien =>
            GiaBan * SoLuong;


        public decimal TienTietKiem =>
            ThanhTienGoc - ThanhTien;


        // TRANG THAI SAN PHAM

        public string TrangThaiTonKho =>
            !TrangThai
                ? "Ngừng kinh doanh"
                : SoLuongTon <= 0
                    ? "Hết hàng"
                    : SoLuong > SoLuongTon
                        ? "Vượt số lượng tồn kho"
                        : SoLuongTon <= 10
                            ? "Sắp hết hàng"
                            : "Còn hàng";
    }
}