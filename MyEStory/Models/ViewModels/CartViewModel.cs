using System.Collections.Generic;
using System.Linq;

namespace MyEStory.Models.ViewModels
{
    public class CartViewModel
    {
        public List<CartItemViewModel> Items
        { get; set; } = new();


        // SO LOAI SAN PHAM

        public int TongLoaiSanPham =>
            Items.Count;


        // TONG SO LUONG TRONG GIO

        public int TongSoLuong =>
            Items.Sum(x => x.SoLuong);


        // SAN PHAM DUOC CHON VA HOP LE

        public List<CartItemViewModel> SanPhamDaChon =>
            Items
                .Where(x => x.DuocChon && x.HopLe)
                .ToList();


        public int SoLuongDaChon =>
            SanPhamDaChon.Sum(x => x.SoLuong);


        // TONG TIEN

        public decimal TongTienGoc =>
            SanPhamDaChon.Sum(x => x.ThanhTienGoc);


        public decimal TongTienTietKiem =>
            SanPhamDaChon.Sum(x => x.TienTietKiem);


        public decimal TongTien =>
            SanPhamDaChon.Sum(x => x.ThanhTien);


        // KIEM TRA GIO HANG

        public bool GioHangTrong =>
            Items.Count == 0;


        public bool CoSanPhamKhongHopLe =>
            Items.Any(x => !x.HopLe);


        public bool CoTheDatHang =>
            SanPhamDaChon.Count > 0 &&
            !Items.Any(x => x.DuocChon && !x.HopLe);
    }
}