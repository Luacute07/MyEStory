namespace MyEStory.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TongSanPham { get; set; }

        public int TongDonHang { get; set; }

        public int TongKhachHang { get; set; }

        public decimal TongDoanhThu { get; set; }

        public List<DonHangGanDayViewModel> DonHangGanDay { get; set; }
            = new();
    }

    public class DonHangGanDayViewModel
    {
        public long MaDonHang { get; set; }

        public string TenKhachHang { get; set; } = "";

        public DateTime NgayDat { get; set; }

        public decimal TongTien { get; set; }

        public string TrangThai { get; set; } = "";
    }
}