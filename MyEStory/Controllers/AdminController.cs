using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                // Tổng sản phẩm
                TongSanPham = await _context.Set<SanPham>()
                    .CountAsync(),

                // Tổng đơn hàng
                TongDonHang = await _context.Set<DonHang>()
                    .CountAsync(),

                // Tổng khách hàng
                TongKhachHang = await _context.Set<NguoiDung>()
                    .CountAsync(x =>
                        x.MaVaiTroNavigation.TenVaiTro == "KhachHang"),

                // Tổng doanh thu đã thanh toán
                TongDoanhThu = await _context.Set<ThanhToan>()
                    .Where(x => x.TrangThai == "Đã thanh toán")
                    .SumAsync(x => (decimal?)x.SoTien) ?? 0,

                // 5 đơn hàng gần đây
                DonHangGanDay = await _context.Set<DonHang>()
                    .AsNoTracking()
                    .OrderByDescending(x => x.NgayDat)
                    .ThenByDescending(x => x.MaDonHang)
                    .Take(5)
                    .Select(x => new DonHangGanDayViewModel
                    {
                        MaDonHang = x.MaDonHang,

                        TenKhachHang =
                            x.MaNguoiDungNavigation.HoTen,

                        NgayDat = x.NgayDat,

                        TongTien = x.TongThanhToan ?? 0,

                        TrangThai =
                            x.MaTrangThaiNavigation.TenTrangThai
                    })
                    .ToListAsync()
            };

            return View(model);
        }
    }
}