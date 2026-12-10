using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TonKhoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TonKhoController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. TRUY VẤN DANH SÁCH TỒN KHO
        // ==========================================

        private IQueryable<TonKhoViewModel> LayDuLieuTonKho()
        {
            return _context.Set<SanPham>()
                .AsNoTracking()
                .Select(x => new TonKhoViewModel
                {
                    MaTonKho = x.TonKho == null
                        ? null
                        : (int?)x.TonKho.MaTonKho,

                    MaSanPham = x.MaSanPham,

                    TenSanPham = x.TenSanPham,

                    MaDanhMuc = x.MaDanhMuc,

                    TenDanhMuc =
                        x.MaDanhMucNavigation.TenDanhMuc,

                    HinhAnh = x.HinhAnh,

                    DonGia = x.DonGia,

                    GiaKhuyenMai = x.GiaKhuyenMai,

                    TrangThaiSanPham = x.TrangThai,

                    SoLuongTon = x.TonKho == null
                        ? 0
                        : x.TonKho.SoLuongTon,

                    NgayCapNhat = x.TonKho == null
                        ? null
                        : (DateTime?)x.TonKho.NgayCapNhat
                });
        }

        // ==========================================
        // 2. DANH SÁCH VÀ THỐNG KÊ TỒN KHO
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            int? maDanhMuc,
            string? trangThai)
        {
            var query = LayDuLieuTonKho();

            int nguong = TonKhoViewModel.NguongCanhBao;

            // THỐNG KÊ TOÀN BỘ KHO

            ViewBag.TongSanPham =
                await query.CountAsync();

            ViewBag.TongSoLuongTon =
                await query.SumAsync(x =>
                    (long)x.SoLuongTon);

            ViewBag.ConHang =
                await query.CountAsync(x =>
                    x.SoLuongTon > nguong);

            ViewBag.SapHetHang =
                await query.CountAsync(x =>
                    x.SoLuongTon > 0
                    && x.SoLuongTon <= nguong);

            ViewBag.HetHang =
                await query.CountAsync(x =>
                    x.SoLuongTon == 0);

            ViewBag.GiaTriTonKho =
                await query.SumAsync(x =>
                    x.SoLuongTon * x.DonGia);

            // TÌM KIẾM

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(x =>
                    x.TenSanPham.Contains(keyword));
            }

            // LỌC DANH MỤC

            if (maDanhMuc.HasValue)
            {
                query = query.Where(x =>
                    x.MaDanhMuc == maDanhMuc.Value);
            }

            // LỌC TRẠNG THÁI

            switch (trangThai)
            {
                case "conhang":

                    query = query.Where(x =>
                        x.SoLuongTon > nguong);

                    break;

                case "saphet":

                    query = query.Where(x =>
                        x.SoLuongTon > 0
                        && x.SoLuongTon <= nguong);

                    break;

                case "hethang":

                    query = query.Where(x =>
                        x.SoLuongTon == 0);

                    break;
            }

            // DANH SÁCH DANH MỤC

            ViewBag.DanhSachDanhMuc =
                new SelectList(
                    await _context.Set<DanhMuc>()
                        .AsNoTracking()
                        .OrderBy(x => x.TenDanhMuc)
                        .ToListAsync(),
                    "MaDanhMuc",
                    "TenDanhMuc",
                    maDanhMuc);

            ViewBag.Keyword = keyword;
            ViewBag.MaDanhMuc = maDanhMuc;
            ViewBag.TrangThai = trangThai;

            // ƯU TIÊN SẢN PHẨM SẮP HẾT HÀNG

            var danhSach = await query
                .OrderBy(x => x.SoLuongTon)
                .ThenBy(x => x.TenSanPham)
                .ToListAsync();

            return View(danhSach);
        }

        // ==========================================
        // 3. XEM CHI TIẾT TỒN KHO
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await LayDuLieuTonKho()
                .FirstOrDefaultAsync(x =>
                    x.MaSanPham == id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // ==========================================
        // 4. LẤY THÔNG TIN FORM CẬP NHẬT
        // ==========================================

        private async Task<CapNhatTonKhoViewModel?>
            LayModelCapNhat(int id)
        {
            return await _context.Set<SanPham>()
                .AsNoTracking()
                .Where(x => x.MaSanPham == id)
                .Select(x => new CapNhatTonKhoViewModel
                {
                    MaTonKho = x.TonKho == null
                        ? null
                        : (int?)x.TonKho.MaTonKho,

                    MaSanPham = x.MaSanPham,

                    TenSanPham = x.TenSanPham,

                    HinhAnh = x.HinhAnh,

                    TenDanhMuc =
                        x.MaDanhMucNavigation.TenDanhMuc,

                    SoLuongHienTai = x.TonKho == null
                        ? 0
                        : x.TonKho.SoLuongTon,

                    SoLuongMoi = x.TonKho == null
                        ? 0
                        : x.TonKho.SoLuongTon,

                    NgayCapNhat = x.TonKho == null
                        ? null
                        : (DateTime?)x.TonKho.NgayCapNhat
                })
                .FirstOrDefaultAsync();
        }

        // ==========================================
        // 5. HIỂN THỊ FORM NHẬP HÀNG
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> NhapHang(int id)
        {
            var model = await LayModelCapNhat(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // ==========================================
        // 6. XỬ LÝ NHẬP THÊM HÀNG
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NhapHang(
            int id,
            CapNhatTonKhoViewModel model)
        {
            if (id != model.MaSanPham)
            {
                return BadRequest();
            }

            var thongTin = await LayModelCapNhat(id);

            if (thongTin == null)
            {
                return NotFound();
            }

            thongTin.SoLuongNhap = model.SoLuongNhap;

            if (model.SoLuongNhap <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.SoLuongNhap),
                    "Số lượng nhập phải lớn hơn 0.");
            }

            if (!ModelState.IsValid)
            {
                return View(thongTin);
            }

            // GIAO DỊCH BẢO VỆ CẬP NHẬT TỒN KHO

            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync(
                        IsolationLevel.Serializable);

            try
            {
                var tonKho =
                    await _context.Set<TonKho>()
                        .FirstOrDefaultAsync(x =>
                            x.MaSanPham == id);

                int soLuongHienTai =
                    tonKho?.SoLuongTon ?? 0;

                long soLuongSauNhap =
                    (long)soLuongHienTai
                    + model.SoLuongNhap;

                if (soLuongSauNhap > int.MaxValue)
                {
                    await transaction.RollbackAsync();

                    ModelState.AddModelError(
                        nameof(model.SoLuongNhap),
                        "Số lượng tồn vượt quá giới hạn.");

                    return View(thongTin);
                }

                if (tonKho == null)
                {
                    tonKho = new TonKho
                    {
                        MaSanPham = id,

                        SoLuongTon =
                            model.SoLuongNhap,

                        NgayCapNhat = DateTime.Now
                    };

                    _context.Set<TonKho>()
                        .Add(tonKho);
                }
                else
                {
                    tonKho.SoLuongTon =
                        (int)soLuongSauNhap;

                    tonKho.NgayCapNhat =
                        DateTime.Now;
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["Success"] =
                    "Nhập hàng thành công!";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    "",
                    "Không thể cập nhật tồn kho. "
                    + "Vui lòng thử lại.");

                return View(thongTin);
            }
        }

        // ==========================================
        // 7. HIỂN THỊ FORM ĐIỀU CHỈNH TỒN KHO
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await LayModelCapNhat(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // ==========================================
        // 8. XỬ LÝ ĐIỀU CHỈNH TỒN KHO
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            CapNhatTonKhoViewModel model)
        {
            if (id != model.MaSanPham)
            {
                return BadRequest();
            }

            var thongTin = await LayModelCapNhat(id);

            if (thongTin == null)
            {
                return NotFound();
            }

            thongTin.SoLuongMoi = model.SoLuongMoi;

            if (model.SoLuongMoi < 0)
            {
                ModelState.AddModelError(
                    nameof(model.SoLuongMoi),
                    "Số lượng tồn không được âm.");
            }

            if (!ModelState.IsValid)
            {
                return View(thongTin);
            }

            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync(
                        IsolationLevel.Serializable);

            try
            {
                var tonKho =
                    await _context.Set<TonKho>()
                        .FirstOrDefaultAsync(x =>
                            x.MaSanPham == id);

                // KIỂM TRA TỒN KHO ĐÃ THAY ĐỔI

                if ((tonKho?.SoLuongTon ?? 0)
                    != model.SoLuongHienTai)
                {
                    await transaction.RollbackAsync();

                    TempData["Error"] =
                        "Tồn kho vừa thay đổi. "
                        + "Vui lòng kiểm tra và cập nhật lại.";

                    return RedirectToAction(
                        nameof(Edit), new { id });
                }

                if (tonKho == null)
                {
                    tonKho = new TonKho
                    {
                        MaSanPham = id,

                        SoLuongTon = model.SoLuongMoi,

                        NgayCapNhat = DateTime.Now
                    };

                    _context.Set<TonKho>()
                        .Add(tonKho);
                }
                else
                {
                    tonKho.SoLuongTon =
                        model.SoLuongMoi;

                    tonKho.NgayCapNhat =
                        DateTime.Now;
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["Success"] =
                    "Điều chỉnh tồn kho thành công!";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    "",
                    "Không thể cập nhật tồn kho.");

                return View(thongTin);
            }
        }
    }
}