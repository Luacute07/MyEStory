using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;
using System.Data;

namespace MyEStory.Controllers;

[Authorize(Roles = "Admin")]
public class KhuyenMaiController : Controller
{
    private readonly ApplicationDbContext _context;

    public KhuyenMaiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // 1. LAY DU LIEU MA GIAM GIA
    // ==========================================

    private IQueryable<MaGiamGiaViewModel> LayDuLieu()
    {
        return _context.Set<MaGiamGium>()
            .AsNoTracking()
            .Select(x => new MaGiamGiaViewModel
            {
                MaVoucher = x.MaVoucher,
                TenMaGiamGia = x.TenMaGiamGia,
                LoaiGiamGia = x.LoaiGiamGia,
                GiaTriGiam = x.GiaTriGiam,
                GiamToiDa = x.GiamToiDa,
                DonHangToiThieu = x.DonHangToiThieu,
                SoLuong = x.SoLuong,
                NgayBatDau = x.NgayBatDau,
                NgayKetThuc = x.NgayKetThuc,
                TrangThai = x.TrangThai,

                SoLuotDaSuDung =
                    x.SuDungMaGiamGia.Count()
            });
    }

    // ==========================================
    // 2. DANH SACH MA GIAM GIA
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword,
        string? loaiGiamGia,
        string? trangThai)
    {
        var now = DateTime.Now;

        var query = LayDuLieu();

        // Thong ke

        ViewBag.TongMaGiamGia =
            await query.CountAsync();

        ViewBag.DangHieuLuc =
            await query.CountAsync(x =>
                x.TrangThai &&
                x.NgayBatDau <= now &&
                x.NgayKetThuc > now &&
                x.SoLuong > x.SoLuotDaSuDung);

        ViewBag.HetHan =
            await query.CountAsync(x =>
                x.TrangThai &&
                x.NgayKetThuc <= now);

        ViewBag.ChuaBatDau =
            await query.CountAsync(x =>
                x.TrangThai &&
                x.NgayBatDau > now);

        ViewBag.DaTat =
            await query.CountAsync(x =>
                !x.TrangThai);

        ViewBag.TongLuotSuDung =
            await _context.Set<SuDungMaGiamGium>()
                .CountAsync();

        // Tim kiem

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();

            query = query.Where(x =>
                x.TenMaGiamGia.Contains(keyword));
        }

        // Loc loai giam gia

        if (loaiGiamGia == "PhanTram" ||
            loaiGiamGia == "SoTien")
        {
            query = query.Where(x =>
                x.LoaiGiamGia == loaiGiamGia);
        }

        // Loc trang thai

        switch (trangThai)
        {
            case "hieuluc":

                query = query.Where(x =>
                    x.TrangThai &&
                    x.NgayBatDau <= now &&
                    x.NgayKetThuc > now &&
                    x.SoLuong > x.SoLuotDaSuDung);

                break;

            case "chuabatdau":

                query = query.Where(x =>
                    x.TrangThai &&
                    x.NgayBatDau > now);

                break;

            case "hethan":

                query = query.Where(x =>
                    x.TrangThai &&
                    x.NgayKetThuc <= now);

                break;

            case "hetluot":

                query = query.Where(x =>
                    x.TrangThai &&
                    x.NgayBatDau <= now &&
                    x.NgayKetThuc > now &&
                    x.SoLuong <= x.SoLuotDaSuDung);

                break;

            case "datat":

                query = query.Where(x =>
                    !x.TrangThai);

                break;
        }

        ViewBag.Keyword = keyword;
        ViewBag.LoaiGiamGia = loaiGiamGia;
        ViewBag.TrangThai = trangThai;

        var danhSach = await query
            .OrderByDescending(x => x.MaVoucher)
            .ToListAsync();

        return View(danhSach);
    }

    // ==========================================
    // 3. THEM MA GIAM GIA - GET
    // ==========================================

    [HttpGet]
    public IActionResult Create()
    {
        var model = new CapNhatMaGiamGiaViewModel
        {
            LoaiGiamGia = "PhanTram",
            GiaTriGiam = 10,
            SoLuong = 100,
            NgayBatDau = DateTime.Now,
            NgayKetThuc = DateTime.Now.AddDays(30),
            TrangThai = true
        };

        return View(model);
    }

    // ==========================================
    // 4. THEM MA GIAM GIA - POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CapNhatMaGiamGiaViewModel model)
    {
        model.TenMaGiamGia =
            model.TenMaGiamGia?.Trim().ToUpperInvariant()
            ?? string.Empty;

        model.SoLuotDaSuDung = 0;

        if (await _context.Set<MaGiamGium>()
            .AnyAsync(x =>
                x.TenMaGiamGia == model.TenMaGiamGia))
        {
            ModelState.AddModelError(
                nameof(model.TenMaGiamGia),
                "Mã giảm giá đã tồn tại.");
        }

        if (!ModelState.IsValid)
            return View(model);

        var voucher = new MaGiamGium
        {
            TenMaGiamGia = model.TenMaGiamGia,
            LoaiGiamGia = model.LoaiGiamGia,
            GiaTriGiam = model.GiaTriGiam,

            GiamToiDa =
                model.LoaiGiamGia == "PhanTram"
                    ? model.GiamToiDa
                    : null,

            DonHangToiThieu = model.DonHangToiThieu,
            SoLuong = model.SoLuong,
            NgayBatDau = model.NgayBatDau,
            NgayKetThuc = model.NgayKetThuc,
            TrangThai = model.TrangThai
        };

        try
        {
            _context.Set<MaGiamGium>().Add(voucher);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Thêm mã giảm giá thành công!";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Không thể thêm mã giảm giá. Vui lòng kiểm tra dữ liệu.");

            return View(model);
        }
    }

    // ==========================================
    // 5. CHINH SUA - GET
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var voucher = await LayDuLieu()
            .FirstOrDefaultAsync(x =>
                x.MaVoucher == id);

        if (voucher == null)
            return NotFound();

        var model = new CapNhatMaGiamGiaViewModel
        {
            MaVoucher = voucher.MaVoucher,
            TenMaGiamGia = voucher.TenMaGiamGia,
            LoaiGiamGia = voucher.LoaiGiamGia,
            GiaTriGiam = voucher.GiaTriGiam,
            GiamToiDa = voucher.GiamToiDa,
            DonHangToiThieu = voucher.DonHangToiThieu,
            SoLuong = voucher.SoLuong,
            NgayBatDau = voucher.NgayBatDau,
            NgayKetThuc = voucher.NgayKetThuc,
            TrangThai = voucher.TrangThai,
            SoLuotDaSuDung = voucher.SoLuotDaSuDung
        };

        return View(model);
    }

    // ==========================================
    // 6. CHINH SUA - POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        CapNhatMaGiamGiaViewModel model)
    {
        if (id != model.MaVoucher)
            return BadRequest();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var voucher = await _context.Set<MaGiamGium>()
                .FirstOrDefaultAsync(x =>
                    x.MaVoucher == id);

            if (voucher == null)
                return NotFound();

            model.TenMaGiamGia =
                model.TenMaGiamGia?.Trim().ToUpperInvariant()
                ?? string.Empty;

            model.SoLuotDaSuDung =
                await _context.Set<SuDungMaGiamGium>()
                    .CountAsync(x => x.MaVoucher == id);
            ModelState.Remove(nameof(model.SoLuotDaSuDung));

            if (await _context.Set<MaGiamGium>()
                .AnyAsync(x =>
                    x.TenMaGiamGia == model.TenMaGiamGia &&
                    x.MaVoucher != id))
            {
                ModelState.AddModelError(
                    nameof(model.TenMaGiamGia),
                    "Mã giảm giá đã tồn tại.");
            }

            if (model.SoLuong < model.SoLuotDaSuDung)
            {
                ModelState.AddModelError(
                    nameof(model.SoLuong),
                    $"Số lượng không được nhỏ hơn " +
                    $"{model.SoLuotDaSuDung} lượt đã sử dụng.");
            }

            // Khong thay doi dieu kien giam gia
            // neu voucher da duoc su dung

            if (model.SoLuotDaSuDung > 0)
            {
                decimal? giamToiDaMoi =
                    model.LoaiGiamGia == "PhanTram"
                        ? model.GiamToiDa
                        : null;

                if (voucher.TenMaGiamGia != model.TenMaGiamGia ||
                    voucher.LoaiGiamGia != model.LoaiGiamGia ||
                    voucher.GiaTriGiam != model.GiaTriGiam ||
                    voucher.GiamToiDa != giamToiDaMoi ||
                    voucher.DonHangToiThieu != model.DonHangToiThieu ||
                    voucher.NgayBatDau != model.NgayBatDau)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Voucher đã được sử dụng. Chỉ được thay đổi " +
                        "số lượng, ngày kết thúc và trạng thái.");
                }
            }

            if (!ModelState.IsValid)
            {
                await transaction.RollbackAsync();

                return View(model);
            }

            voucher.TenMaGiamGia = model.TenMaGiamGia;
            voucher.LoaiGiamGia = model.LoaiGiamGia;
            voucher.GiaTriGiam = model.GiaTriGiam;

            voucher.GiamToiDa =
                model.LoaiGiamGia == "PhanTram"
                    ? model.GiamToiDa
                    : null;

            voucher.DonHangToiThieu =
                model.DonHangToiThieu;

            voucher.SoLuong = model.SoLuong;
            voucher.NgayBatDau = model.NgayBatDau;
            voucher.NgayKetThuc = model.NgayKetThuc;
            voucher.TrangThai = model.TrangThai;

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            TempData["Success"] =
                "Cập nhật mã giảm giá thành công!";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            ModelState.AddModelError(
                string.Empty,
                "Không thể cập nhật mã giảm giá.");

            return View(model);
        }
    }

    // ==========================================
    // 7. XEM CHI TIET
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var voucher = await LayDuLieu()
            .FirstOrDefaultAsync(x =>
                x.MaVoucher == id);

        if (voucher == null)
            return NotFound();

        var lichSu = await _context.Set<SuDungMaGiamGium>()
            .AsNoTracking()
            .Where(x => x.MaVoucher == id)
            .OrderByDescending(x => x.NgaySuDung)
            .Select(x => new LichSuMaGiamGiaViewModel
            {
                MaSuDung = x.MaSuDung,
                MaNguoiDung = x.MaNguoiDung,

                HoTen =
                    x.MaNguoiDungNavigation.HoTen,

                Email =
                    x.MaNguoiDungNavigation.Email,

                MaDonHang = x.MaDonHang,
                NgaySuDung = x.NgaySuDung,

                TienGiamGia =
                    x.MaDonHangNavigation.TienGiamGia,

                TongThanhToan =
                    x.MaDonHangNavigation.TongThanhToan
            })
            .ToListAsync();

        var model = new ChiTietMaGiamGiaViewModel
        {
            ThongTin = voucher,
            LichSu = lichSu,

            TongTienDaGiam =
                lichSu.Sum(x => x.TienGiamGia)
        };

        return View(model);
    }

    // ==========================================
    // 8. BAT / TAT MA GIAM GIA
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(
        int id,
        bool trangThai)
    {
        var voucher = await _context.Set<MaGiamGium>()
            .FirstOrDefaultAsync(x =>
                x.MaVoucher == id);

        if (voucher == null)
            return NotFound();

        voucher.TrangThai = trangThai;

        try
        {
            await _context.SaveChangesAsync();

            TempData["Success"] = voucher.TrangThai
                ? "Đã bật mã giảm giá!"
                : "Đã tắt mã giảm giá!";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "Không thể thay đổi trạng thái.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // 9. XOA MA GIAM GIA - GET
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var voucher = await LayDuLieu()
            .FirstOrDefaultAsync(x =>
                x.MaVoucher == id);

        if (voucher == null)
            return NotFound();

        return View(voucher);
    }

    // ==========================================
    // 10. XOA MA GIAM GIA - POST
    // ==========================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var voucher = await _context.Set<MaGiamGium>()
                .FirstOrDefaultAsync(x =>
                    x.MaVoucher == id);

            if (voucher == null)
                return NotFound();

            bool daSuDung =
                await _context.Set<SuDungMaGiamGium>()
                    .AnyAsync(x => x.MaVoucher == id);

            if (daSuDung)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Không thể xóa voucher đã được sử dụng. " +
                    "Bạn có thể tắt mã giảm giá.";

                return RedirectToAction(nameof(Index));
            }

            _context.Set<MaGiamGium>().Remove(voucher);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            TempData["Success"] =
                "Xóa mã giảm giá thành công!";
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            TempData["Error"] =
                "Không thể xóa mã giảm giá.";
        }

        return RedirectToAction(nameof(Index));
    }
}