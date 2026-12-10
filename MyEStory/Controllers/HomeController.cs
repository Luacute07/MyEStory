using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;
using System.Diagnostics;

namespace MyEStory.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================
        // 1. TRANG CHU
        // =========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            int? maDanhMuc)
        {
            var now = DateTime.Now;

            var model = new HomePageViewModel
            {
                Keyword = keyword,
                MaDanhMuc = maDanhMuc
            };

            // =====================================
            // 2. LAY BANNER DANG HOAT DONG
            // =====================================

            model.Banners = await _context.Set<Banner>()
                .AsNoTracking()
                .Where(x =>
                    x.TrangThai &&
                    x.NgayBatDau <= now &&
                    (
                        x.NgayKetThuc == null ||
                        x.NgayKetThuc >= now
                    ))
                .OrderBy(x => x.ThuTu)
                .ThenBy(x => x.MaBanner)
                .Take(3)
                .ToListAsync();

            // =====================================
            // 3. LAY DANH MUC
            // =====================================

            model.DanhMucs = await _context.Set<DanhMuc>()
                .AsNoTracking()
                .Where(x => x.TrangThai)
                .OrderBy(x => x.MaDanhMuc)
                .ToListAsync();

            // =====================================
            // 4. LAY SAN PHAM DANG KINH DOANH
            // =====================================

            var query = _context.Set<SanPham>()
                .AsNoTracking()
                .Where(x =>
                    x.TrangThai &&
                    x.MaDanhMucNavigation.TrangThai);

            // =====================================
            // 5. TIM KIEM SAN PHAM
            // =====================================

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(x =>
                    x.TenSanPham.Contains(keyword));
            }

            // =====================================
            // 6. LOC THEO DANH MUC
            // =====================================

            if (maDanhMuc.HasValue)
            {
                query = query.Where(x =>
                    x.MaDanhMuc == maDanhMuc.Value);
            }

            // =====================================
            // 7. CHUYEN SANG VIEWMODEL
            // =====================================

            // =====================================
            // 7. CHUYEN SANG VIEWMODEL
            // =====================================

            var products = query.Select(x =>
                new HomeProductViewModel
                {
                    MaSanPham = x.MaSanPham,

                    MaDanhMuc = x.MaDanhMuc,

                    TenSanPham = x.TenSanPham,

                    TenDanhMuc =
                        x.MaDanhMucNavigation.TenDanhMuc,

                    HinhAnh = x.HinhAnh,

                    DonGia = x.DonGia,

                    GiaKhuyenMai = x.GiaKhuyenMai,

                    SoLuotXem = x.SoLuotXem,

                    NgayTao = x.NgayTao,

                    SoLuongTon = x.TonKho == null
                        ? 0
                        : x.TonKho.SoLuongTon,

                    // DIEM TRUNG BINH DANH GIA

                    DiemTrungBinh = x.DanhGia
                        .Where(d => d.TrangThai)
                        .Average(d => (double?)d.SoSao) ?? 0,

                    // TONG SO LUOT DANH GIA

                    TongDanhGia = x.DanhGia
                        .Count(d => d.TrangThai)
                });
            // =====================================
            // 8. FLASH SALE
            // =====================================

            model.FlashSale = await products
                .Where(x =>
                    x.GiaKhuyenMai.HasValue &&
                    x.GiaKhuyenMai.Value >= 0 &&
                    x.GiaKhuyenMai.Value < x.DonGia &&
                    x.SoLuongTon > 0)
                .OrderByDescending(x => x.SoLuotXem)
                .ThenByDescending(x => x.NgayTao)
                .Take(8)
                .ToListAsync();

            // =====================================
            // 9. SAN PHAM NOI BAT
            // =====================================

            model.SanPhamNoiBat = await products
                .Where(x => x.SoLuongTon > 0)
                .OrderByDescending(x => x.SoLuotXem)
                .ThenByDescending(x => x.NgayTao)
                .Take(4)
                .ToListAsync();

            // =====================================
            // 10. SAN PHAM GOI Y
            // =====================================

            model.SanPhamGoiY = await products
                .OrderByDescending(x => x.SoLuongTon > 0)
                .ThenByDescending(x => x.NgayTao)
                .Take(24)
                .ToListAsync();

            return View(model);
        }

        // =========================================
        // 11. CHINH SACH BAO MAT
        // =========================================

        public IActionResult Privacy()
        {
            return View();
        }

        // =========================================
        // 12. XU LY LOI
        // =========================================

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId =
                    Activity.Current?.Id ??
                    HttpContext.TraceIdentifier
            });
        }
    }
}