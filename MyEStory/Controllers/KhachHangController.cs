using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers;

[Authorize(Roles = "Admin")]
public class KhachHangController : Controller
{
    private readonly ApplicationDbContext _context;

    public KhachHangController(
        ApplicationDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // 1. TRUY VAN RIENG KHACH HANG
    // ==========================================

    private IQueryable<NguoiDung> LayKhachHang()
    {
        return _context.Set<NguoiDung>()
            .Where(x =>
                x.MaVaiTroNavigation.TenVaiTro
                == "KhachHang");
    }

    // ==========================================
    // 2. DANH SACH KHACH HANG
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword,
        bool? trangThai)
    {
        var query = LayKhachHang()
            .AsNoTracking();

        // TIM KIEM

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();

            query = query.Where(x =>
                x.HoTen.Contains(keyword)
                || x.Email.Contains(keyword)
                || (
                    x.SoDienThoai != null
                    && x.SoDienThoai.Contains(keyword)
                ));
        }

        // LOC TRANG THAI

        if (trangThai.HasValue)
        {
            query = query.Where(x =>
                x.TrangThai == trangThai.Value);
        }

        // THONG KE

        var tatCaKhachHang = LayKhachHang()
            .AsNoTracking();

        var homNay = DateTime.Now;

        var dauThang = new DateTime(
            homNay.Year,
            homNay.Month,
            1);

        var thangSau = dauThang.AddMonths(1);

        ViewBag.TongKhachHang =
            await tatCaKhachHang.CountAsync();

        ViewBag.DangHoatDong =
            await tatCaKhachHang.CountAsync(
                x => x.TrangThai);

        ViewBag.BiKhoa =
            await tatCaKhachHang.CountAsync(
                x => !x.TrangThai);

        ViewBag.DangKyThangNay =
            await tatCaKhachHang.CountAsync(x =>
                x.NgayTao >= dauThang
                && x.NgayTao < thangSau);

        ViewBag.Keyword = keyword;

        ViewBag.TrangThai = trangThai;

        // CHUYEN DU LIEU SANG VIEWMODEL

        var danhSach = await query

            .OrderByDescending(x => x.NgayTao)

            .Select(x => new KhachHangViewModel
            {
                MaNguoiDung = x.MaNguoiDung,

                HoTen = x.HoTen,

                Email = x.Email,

                SoDienThoai = x.SoDienThoai,

                GioiTinh = x.GioiTinh,

                NgaySinh = x.NgaySinh,

                AnhDaiDien = x.AnhDaiDien,

                TrangThai = x.TrangThai,

                NgayTao = x.NgayTao,

                SoLuongDonHang =
                    x.DonHangs.Count(),

                TongGiaTriDonHang =
                    x.DonHangs.Sum(
                        d => d.TongThanhToan) ?? 0m
            })

            .ToListAsync();

        return View(danhSach);
    }

    // ==========================================
    // 3. XEM CHI TIET KHACH HANG
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await LayKhachHang()

            .AsNoTracking()

            .Where(x => x.MaNguoiDung == id)

            .Select(x =>
                new ChiTietKhachHangViewModel
                {
                    ThongTin = new KhachHangViewModel
                    {
                        MaNguoiDung = x.MaNguoiDung,

                        HoTen = x.HoTen,

                        Email = x.Email,

                        SoDienThoai = x.SoDienThoai,

                        GioiTinh = x.GioiTinh,

                        NgaySinh = x.NgaySinh,

                        AnhDaiDien = x.AnhDaiDien,

                        TrangThai = x.TrangThai,

                        NgayTao = x.NgayTao,

                        SoLuongDonHang =
                            x.DonHangs.Count(),

                        TongGiaTriDonHang =
                            x.DonHangs.Sum(
                                d => d.TongThanhToan) ?? 0m
                    },

                    DiaChi = x.DiaChi == null
                        ? null
                        : new DiaChiKhachHangViewModel
                        {
                            MaDiaChi =
                                x.DiaChi.MaDiaChi,

                            TenNguoiNhan =
                                x.DiaChi.TenNguoiNhan,

                            SoDienThoai =
                                x.DiaChi.SoDienThoai,

                            TinhThanh =
                                x.DiaChi.TinhThanh,

                            PhuongXa =
                                x.DiaChi.PhuongXa,

                            DiaChiChiTiet =
                                x.DiaChi.DiaChiChiTiet,

                            MacDinh =
                                x.DiaChi.MacDinh
                        },

                    DonHangs = x.DonHangs

                        .OrderByDescending(d => d.NgayDat)

                        .Select(d =>
                            new DonHangKhachHangViewModel
                            {
                                MaDonHang =
                                    d.MaDonHang,

                                MaTrangThai =
                                    d.MaTrangThai,

                                NgayDat =
                                    d.NgayDat,

                                TenNguoiNhan =
                                    d.TenNguoiNhan,

                                TongTienHang =
                                    d.TongTienHang,

                                PhiVanChuyen =
                                    d.PhiVanChuyen,

                                TienGiamGia =
                                    d.TienGiamGia,

                                TongThanhToan =
                                    d.TongThanhToan
                            })

                        .ToList(),

                    SoLuongDanhGia =
                        x.DanhGia.Count(),

                    SoLuongYeuThich =
                        x.SanPhamYeuThiches.Count(),

                    SoLuongMaGiamGia =
                        x.SuDungMaGiamGia.Count()
                })

            .FirstOrDefaultAsync();

        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    // ==========================================
    // 4. HIEN THI TRANG CHINH SUA
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var khachHang = await LayKhachHang()

            .AsNoTracking()

            .FirstOrDefaultAsync(x =>
                x.MaNguoiDung == id);

        if (khachHang == null)
        {
            return NotFound();
        }

        var model = new CapNhatKhachHangViewModel
        {
            MaNguoiDung = khachHang.MaNguoiDung,

            HoTen = khachHang.HoTen,

            Email = khachHang.Email,

            SoDienThoai = khachHang.SoDienThoai,

            GioiTinh = khachHang.GioiTinh,

            NgaySinh = khachHang.NgaySinh,

            AnhDaiDien = khachHang.AnhDaiDien,

            TrangThai = khachHang.TrangThai,

            NgayTao = khachHang.NgayTao
        };

        return View(model);
    }

    // ==========================================
    // 5. XU LY CHINH SUA
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        CapNhatKhachHangViewModel model)
    {
        if (id != model.MaNguoiDung)
        {
            return BadRequest();
        }

        var khachHang = await LayKhachHang()

            .FirstOrDefaultAsync(x =>
                x.MaNguoiDung == id);

        if (khachHang == null)
        {
            return NotFound();
        }

        // KHOI PHUC CAC THONG TIN CHI DOC

        model.Email = khachHang.Email;

        model.AnhDaiDien = khachHang.AnhDaiDien;

        model.TrangThai = khachHang.TrangThai;

        model.NgayTao = khachHang.NgayTao;

        ModelState.Remove(nameof(model.Email));

        ModelState.Remove(nameof(model.AnhDaiDien));

        ModelState.Remove(nameof(model.TrangThai));

        ModelState.Remove(nameof(model.NgayTao));

        // KIEM TRA HO TEN

        if (string.IsNullOrWhiteSpace(model.HoTen))
        {
            ModelState.AddModelError(
                nameof(model.HoTen),
                "Vui lòng nhập họ tên.");
        }

        // KIEM TRA NGAY SINH

        if (model.NgaySinh.HasValue
            && model.NgaySinh.Value >
                DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(model.NgaySinh),
                "Ngày sinh không được lớn hơn ngày hiện tại.");
        }

        // KIEM TRA GIOI TINH

        if (!string.IsNullOrWhiteSpace(model.GioiTinh)
            && model.GioiTinh != "Nam"
            && model.GioiTinh != "Nữ"
            && model.GioiTinh != "Khác")
        {
            ModelState.AddModelError(
                nameof(model.GioiTinh),
                "Giới tính không hợp lệ.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // CAP NHAT THONG TIN

        khachHang.HoTen = model.HoTen.Trim();

        khachHang.SoDienThoai =
            string.IsNullOrWhiteSpace(model.SoDienThoai)
                ? null
                : model.SoDienThoai.Trim();

        khachHang.GioiTinh =
            string.IsNullOrWhiteSpace(model.GioiTinh)
                ? null
                : model.GioiTinh.Trim();

        khachHang.NgaySinh = model.NgaySinh;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                "",
                "Không thể cập nhật thông tin khách hàng.");

            return View(model);
        }

        TempData["Success"] =
            "Cập nhật thông tin khách hàng thành công.";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // 6. KHOA VA MO KHOA TAI KHOAN
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var khachHang = await LayKhachHang()

            .FirstOrDefaultAsync(x =>
                x.MaNguoiDung == id);

        if (khachHang == null)
        {
            return NotFound();
        }

        khachHang.TrangThai = !khachHang.TrangThai;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "Không thể thay đổi trạng thái tài khoản.";

            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = khachHang.TrangThai
            ? "Đã mở khóa tài khoản khách hàng."
            : "Đã khóa tài khoản khách hàng.";

        return RedirectToAction(nameof(Index));
    }
}