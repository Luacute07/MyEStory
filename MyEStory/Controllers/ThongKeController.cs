using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers;

[Authorize(Roles = "Admin")]
public class ThongKeController : Controller
{
    private readonly ApplicationDbContext _context;

    // TRANG THAI DON HANG

    private const int TrangThaiHoanThanh = 5;
    private const int TrangThaiDaHuy = 6;

    // TRANG THAI THANH TOAN

    private const string DaThanhToan = "Đã thanh toán";

    public ThongKeController(
        ApplicationDbContext context)
    {
        _context = context;
    }


    // =========================================
    // 1. TRANG THONG KE
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? tuNgay,
        DateTime? denNgay)
    {
        var khoangNgay =
            ChuanHoaKhoangNgay(tuNgay, denNgay);

        var model = await LayDuLieuThongKe(
            khoangNgay.TuNgay,
            khoangNgay.DenNgay
        );

        return View(model);
    }


    // =========================================
    // 2. IN BAO CAO DOANH THU
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Print(
        DateTime? tuNgay,
        DateTime? denNgay)
    {
        var khoangNgay =
            ChuanHoaKhoangNgay(tuNgay, denNgay);

        var model = await LayDuLieuThongKe(
            khoangNgay.TuNgay,
            khoangNgay.DenNgay
        );

        return View(model);
    }


    // =========================================
    // 3. CHUAN HOA KHOANG THOI GIAN
    // =========================================

    private (DateTime TuNgay, DateTime DenNgay)
        ChuanHoaKhoangNgay(
            DateTime? tuNgay,
            DateTime? denNgay)
    {
        DateTime homNay = DateTime.Today;

        DateTime dauThang = new DateTime(
            homNay.Year,
            homNay.Month,
            1
        );

        DateTime tu = tuNgay?.Date ?? dauThang;

        DateTime den = denNgay?.Date ?? homNay;

        if (!ModelState.IsValid)
        {
            ViewBag.CanhBao =
                "Ngày nhập không hợp lệ. " +
                "Hệ thống sử dụng khoảng ngày mặc định.";

            tu = dauThang;
            den = homNay;
        }

        // KHONG THONG KE NGAY TUONG LAI

        if (den > homNay)
        {
            den = homNay;
        }

        if (tu > den)
        {
            ViewBag.CanhBao =
                "Khoảng thời gian không hợp lệ. " +
                "Hệ thống sử dụng tháng hiện tại.";

            tu = dauThang;
            den = homNay;
        }

        // GIOI HAN TOI DA 366 NGAY

        if ((den - tu).TotalDays > 365)
        {
            tu = den.AddDays(-365);

            ViewBag.CanhBao =
                "Chỉ hỗ trợ thống kê tối đa 366 ngày.";
        }

        return (tu, den);
    }


    // =========================================
    // 4. LAY DU LIEU THONG KE
    // =========================================

    private async Task<ThongKeDoanhThuViewModel>
        LayDuLieuThongKe(
            DateTime tuNgay,
            DateTime denNgay)
    {
        DateTime ngayKetThuc =
            denNgay.Date.AddDays(1);

        DateTime homNay = DateTime.Today;

        DateTime ngayMai = homNay.AddDays(1);

        DateTime dauThang = new DateTime(
            homNay.Year,
            homNay.Month,
            1
        );

        DateTime dauThangSau =
            dauThang.AddMonths(1);

        var model = new ThongKeDoanhThuViewModel
        {
            TuNgay = tuNgay,
            DenNgay = denNgay
        };


        // =====================================
        // 5. TRUY VAN DON HANG
        // =====================================

        var donHangs = _context.Set<DonHang>()
            .AsNoTracking()
            .Where(x =>
                x.NgayDat >= tuNgay &&
                x.NgayDat < ngayKetThuc
            );


        // =====================================
        // 6. TRUY VAN THANH TOAN THANH CONG
        // =====================================

        var thanhToanThanhCong =
            _context.Set<ThanhToan>()
                .AsNoTracking()
                .Where(x =>
                    x.TrangThai == DaThanhToan &&
                    x.NgayThanhToan.HasValue
                );

        var thanhToanTrongKy =
            thanhToanThanhCong.Where(x =>
                x.NgayThanhToan >= tuNgay &&
                x.NgayThanhToan < ngayKetThuc
            );


        // =====================================
        // 7. TONG DOANH THU
        // =====================================

        model.TongDoanhThu =
            await thanhToanTrongKy
                .SumAsync(x => (decimal?)x.SoTien)
            ?? 0m;


        // =====================================
        // 8. DOANH THU HOM NAY
        // =====================================

        model.DoanhThuHomNay =
            await thanhToanThanhCong
                .Where(x =>
                    x.NgayThanhToan >= homNay &&
                    x.NgayThanhToan < ngayMai
                )
                .SumAsync(x => (decimal?)x.SoTien)
            ?? 0m;


        // =====================================
        // 9. DOANH THU THANG NAY
        // =====================================

        model.DoanhThuThangNay =
            await thanhToanThanhCong
                .Where(x =>
                    x.NgayThanhToan >= dauThang &&
                    x.NgayThanhToan < dauThangSau
                )
                .SumAsync(x => (decimal?)x.SoTien)
            ?? 0m;


        // =====================================
        // 10. TONG GIA TRI DON HANG
        // KHONG TINH DON DA HUY
        // =====================================

        model.TongGiaTriDonHang =
            await donHangs
                .Where(x =>
                    x.MaTrangThai != TrangThaiDaHuy
                )
                .SumAsync(x => x.TongThanhToan)
            ?? 0m;


        // =====================================
        // 11. THONG KE SO LUONG DON HANG
        // =====================================

        model.TongDonHang =
            await donHangs.CountAsync();

        model.DonHoanThanh =
            await donHangs.CountAsync(x =>
                x.MaTrangThai == TrangThaiHoanThanh
            );

        model.DonDaHuy =
            await donHangs.CountAsync(x =>
                x.MaTrangThai == TrangThaiDaHuy
            );

        model.DonDangXuLy =
            await donHangs.CountAsync(x =>
                x.MaTrangThai != TrangThaiHoanThanh &&
                x.MaTrangThai != TrangThaiDaHuy
            );


        // =====================================
        // 12. KHACH HANG DAT HANG
        // =====================================

        model.TongKhachHangDatHang =
            await donHangs
                .Select(x => x.MaNguoiDung)
                .Distinct()
                .CountAsync();


        // =====================================
        // 13. CHI TIET DON HANG HOAN THANH
        // =====================================

        var chiTietHoanThanh =
            _context.Set<ChiTietDonHang>()
                .AsNoTracking()
                .Where(x =>
                    x.MaDonHangNavigation.MaTrangThai
                        == TrangThaiHoanThanh &&

                    x.MaDonHangNavigation.NgayDat
                        >= tuNgay &&

                    x.MaDonHangNavigation.NgayDat
                        < ngayKetThuc
                );


        // =====================================
        // 14. TONG SAN PHAM DA BAN
        // =====================================

        model.TongSanPhamDaBan =
            await chiTietHoanThanh
                .SumAsync(x => (long?)x.SoLuong)
            ?? 0L;


        // =====================================
        // 15. THONG KE DOANH THU THEO NGAY
        // =====================================

        var doanhThuTheoNgay =
            await thanhToanTrongKy

                .GroupBy(x =>
                    x.NgayThanhToan!.Value.Date
                )

                .Select(g =>
                    new DoanhThuTheoNgayViewModel
                    {
                        Ngay = g.Key,

                        DoanhThu =
                            g.Sum(x => x.SoTien),

                        SoDonHang =
                            g.Select(x => x.MaDonHang)
                                .Distinct()
                                .Count()
                    }
                )

                .OrderBy(x => x.Ngay)

                .ToListAsync();


        // CHUYEN THANH DICTIONARY

        var doanhThuDictionary =
            doanhThuTheoNgay.ToDictionary(
                x => x.Ngay
            );


        // BO SUNG NHUNG NGAY KHONG CO DOANH THU

        for (
            DateTime ngay = tuNgay.Date;
            ngay <= denNgay.Date;
            ngay = ngay.AddDays(1)
        )
        {
            if (
                doanhThuDictionary.TryGetValue(
                    ngay,
                    out var duLieu
                )
            )
            {
                model.DoanhThuTheoNgay.Add(
                    duLieu
                );
            }
            else
            {
                model.DoanhThuTheoNgay.Add(
                    new DoanhThuTheoNgayViewModel
                    {
                        Ngay = ngay,
                        DoanhThu = 0,
                        SoDonHang = 0
                    }
                );
            }
        }


        // =====================================
        // 16. THONG KE TRANG THAI DON HANG
        // =====================================

        var danhSachTrangThai =
            await _context.Set<TrangThaiDonHang>()
                .AsNoTracking()
                .OrderBy(x => x.MaTrangThai)
                .ToListAsync();

        var soLuongTheoTrangThai =
            await donHangs

                .GroupBy(x => x.MaTrangThai)

                .Select(g => new
                {
                    MaTrangThai = g.Key,

                    SoLuong = g.Count()
                })

                .ToDictionaryAsync(
                    x => x.MaTrangThai,
                    x => x.SoLuong
                );

        model.ThongKeTrangThai =
            danhSachTrangThai.Select(x =>
                new ThongKeTrangThaiViewModel
                {
                    MaTrangThai = x.MaTrangThai,

                    TenTrangThai = x.TenTrangThai,

                    SoLuong =
                        soLuongTheoTrangThai
                            .GetValueOrDefault(
                                x.MaTrangThai,
                                0
                            )
                }
            ).ToList();


        // =====================================
        // 17. THONG KE PHUONG THUC THANH TOAN
        // =====================================

        var thongKeThanhToan =
            await thanhToanTrongKy

                .GroupBy(x => x.PhuongThuc)

                .Select(g =>
                    new ThongKeThanhToanViewModel
                    {
                        PhuongThuc = g.Key,

                        SoGiaoDich = g.Count(),

                        DoanhThu =
                            g.Sum(x => x.SoTien)
                    }
                )

                .ToListAsync();


        // LUON HIEN THI COD VA PAYPAL

        string[] phuongThucs =
        {
            "COD",
            "PayPal"
        };

        foreach (var phuongThuc in phuongThucs)
        {
            var duLieu =
                thongKeThanhToan.FirstOrDefault(
                    x => x.PhuongThuc.Equals(
                        phuongThuc,
                        StringComparison.OrdinalIgnoreCase
                    )
                );

            model.ThongKeThanhToan.Add(
                duLieu ??
                new ThongKeThanhToanViewModel
                {
                    PhuongThuc = phuongThuc,
                    SoGiaoDich = 0,
                    DoanhThu = 0
                }
            );
        }


        // =====================================
        // 18. TOP 5 SAN PHAM BAN CHAY
        // =====================================

        model.TopSanPham =
            await chiTietHoanThanh

                .GroupBy(x => new
                {
                    x.MaSanPham,

                    x.MaSanPhamNavigation.TenSanPham,

                    x.MaSanPhamNavigation.HinhAnh,

                    TenDanhMuc =
                        x.MaSanPhamNavigation
                            .MaDanhMucNavigation
                            .TenDanhMuc
                })

                .Select(g =>
                    new SanPhamBanChayViewModel
                    {
                        MaSanPham =
                            g.Key.MaSanPham,

                        TenSanPham =
                            g.Key.TenSanPham,

                        HinhAnh =
                            g.Key.HinhAnh,

                        TenDanhMuc =
                            g.Key.TenDanhMuc,

                        SoLuongDaBan =
                            g.Sum(x => (long)x.SoLuong),

                        GiaTriBanHang =
                            g.Sum(x =>
                                x.ThanhTien ??
                                (
                                    x.SoLuong *
                                    (x.DonGia - x.GiamGia)
                                )
                            )
                    }
                )

                .OrderByDescending(x =>
                    x.SoLuongDaBan
                )

                .ThenByDescending(x =>
                    x.GiaTriBanHang
                )

                .ThenBy(x => x.MaSanPham)

                .Take(5)

                .ToListAsync();


        // =====================================
        // 19. TRA VE VIEWMODEL
        // =====================================

        return model;
    }
}