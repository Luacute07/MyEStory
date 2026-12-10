using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NhaCungCapController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NhaCungCapController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. DANH SÁCH NHÀ CUNG CẤP
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            bool? trangThai)
        {
            var query = _context.Set<NhaCungCap>()
                .AsNoTracking()
                .AsQueryable();

            // Tìm kiếm

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(x =>
                    x.TenNhaCungCap.Contains(keyword)
                    || (x.Email != null
                        && x.Email.Contains(keyword))
                    || (x.SoDienThoai != null
                        && x.SoDienThoai.Contains(keyword)));
            }

            // Lọc trạng thái

            if (trangThai.HasValue)
            {
                query = query.Where(x =>
                    x.TrangThai == trangThai.Value);
            }

            ViewBag.Keyword = keyword;
            ViewBag.TrangThai = trangThai;

            // Thống kê

            ViewBag.TongNhaCungCap =
                await _context.Set<NhaCungCap>()
                    .CountAsync();

            ViewBag.DangHoatDong =
                await _context.Set<NhaCungCap>()
                    .CountAsync(x => x.TrangThai);

            ViewBag.NgungHoatDong =
                await _context.Set<NhaCungCap>()
                    .CountAsync(x => !x.TrangThai);

            // Lấy danh sách

            var danhSach = await query
                .OrderByDescending(x => x.MaNhaCungCap)
                .Select(x => new NhaCungCapViewModel
                {
                    MaNhaCungCap = x.MaNhaCungCap,
                    TenNhaCungCap = x.TenNhaCungCap,
                    Email = x.Email,
                    SoDienThoai = x.SoDienThoai,
                    DiaChi = x.DiaChi,
                    TrangThai = x.TrangThai,
                    SoLuongSanPham = x.SanPhams.Count()
                })
                .ToListAsync();

            return View(danhSach);
        }

        // ==========================================
        // 2. HIỂN THỊ FORM THÊM
        // ==========================================

        [HttpGet]
        public IActionResult Create()
        {
            return View(new NhaCungCapViewModel
            {
                TrangThai = true
            });
        }

        // ==========================================
        // 3. XỬ LÝ THÊM NHÀ CUNG CẤP
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            NhaCungCapViewModel model)
        {
            await KiemTraDuLieu(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var nhaCungCap = new NhaCungCap
            {
                TenNhaCungCap = model.TenNhaCungCap.Trim(),
                Email = model.Email?.Trim(),
                SoDienThoai = model.SoDienThoai?.Trim(),
                DiaChi = model.DiaChi?.Trim(),
                TrangThai = model.TrangThai
            };

            _context.Set<NhaCungCap>().Add(nhaCungCap);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể lưu nhà cung cấp.");

                return View(model);
            }

            TempData["Success"] =
                "Thêm nhà cung cấp thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. HIỂN THỊ FORM CHỈNH SỬA
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var nhaCungCap =
                await _context.Set<NhaCungCap>()
                    .FindAsync(id);

            if (nhaCungCap == null)
            {
                return NotFound();
            }

            var model = new NhaCungCapViewModel
            {
                MaNhaCungCap = nhaCungCap.MaNhaCungCap,
                TenNhaCungCap = nhaCungCap.TenNhaCungCap,
                Email = nhaCungCap.Email,
                SoDienThoai = nhaCungCap.SoDienThoai,
                DiaChi = nhaCungCap.DiaChi,
                TrangThai = nhaCungCap.TrangThai
            };

            return View(model);
        }

        // ==========================================
        // 5. XỬ LÝ CHỈNH SỬA
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            NhaCungCapViewModel model)
        {
            if (id != model.MaNhaCungCap)
            {
                return BadRequest();
            }

            var nhaCungCap =
                await _context.Set<NhaCungCap>()
                    .FindAsync(id);

            if (nhaCungCap == null)
            {
                return NotFound();
            }

            await KiemTraDuLieu(model, id);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            nhaCungCap.TenNhaCungCap =
                model.TenNhaCungCap.Trim();

            nhaCungCap.Email = model.Email?.Trim();

            nhaCungCap.SoDienThoai =
                model.SoDienThoai?.Trim();

            nhaCungCap.DiaChi = model.DiaChi?.Trim();

            nhaCungCap.TrangThai = model.TrangThai;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể cập nhật nhà cung cấp.");

                return View(model);
            }

            TempData["Success"] =
                "Cập nhật nhà cung cấp thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 6. XEM CHI TIẾT
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var nhaCungCap =
                await _context.Set<NhaCungCap>()
                    .AsNoTracking()
                    .Include(x => x.SanPhams)
                    .FirstOrDefaultAsync(x =>
                        x.MaNhaCungCap == id);

            if (nhaCungCap == null)
            {
                return NotFound();
            }

            return View(nhaCungCap);
        }

        // ==========================================
        // 7. THAY ĐỔI TRẠNG THÁI
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var nhaCungCap =
                await _context.Set<NhaCungCap>()
                    .FindAsync(id);

            if (nhaCungCap == null)
            {
                return NotFound();
            }

            nhaCungCap.TrangThai =
                !nhaCungCap.TrangThai;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Đã cập nhật trạng thái nhà cung cấp.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 8. HIỂN THỊ XÁC NHẬN XÓA
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var nhaCungCap =
                await _context.Set<NhaCungCap>()
                    .AsNoTracking()
                    .Include(x => x.SanPhams)
                    .FirstOrDefaultAsync(x =>
                        x.MaNhaCungCap == id);

            if (nhaCungCap == null)
            {
                return NotFound();
            }

            return View(nhaCungCap);
        }

        // ==========================================
        // 9. XỬ LÝ XÓA
        // ==========================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nhaCungCap =
                await _context.Set<NhaCungCap>()
                    .FindAsync(id);

            if (nhaCungCap == null)
            {
                return NotFound();
            }

            bool coSanPham =
                await _context.Set<SanPham>()
                    .AnyAsync(x =>
                        x.MaNhaCungCap == id);

            if (coSanPham)
            {
                TempData["Error"] =
                    "Nhà cung cấp đang có sản phẩm liên kết. "
                    + "Vui lòng ngừng hoạt động thay vì xóa.";

                return RedirectToAction(nameof(Index));
            }

            _context.Set<NhaCungCap>()
                .Remove(nhaCungCap);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Không thể xóa do ràng buộc dữ liệu.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] =
                "Xóa nhà cung cấp thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 10. KIỂM TRA DỮ LIỆU
        // ==========================================

        private async Task KiemTraDuLieu(
            NhaCungCapViewModel model,
            int? id = null)
        {
            if (string.IsNullOrWhiteSpace(
                model.TenNhaCungCap))
            {
                ModelState.AddModelError(
                    nameof(model.TenNhaCungCap),
                    "Vui lòng nhập tên nhà cung cấp.");

                return;
            }

            string ten = model.TenNhaCungCap.Trim();

            bool trungTen =
                await _context.Set<NhaCungCap>()
                    .AnyAsync(x =>
                        x.TenNhaCungCap == ten
                        && (!id.HasValue
                            || x.MaNhaCungCap != id.Value));

            if (trungTen)
            {
                ModelState.AddModelError(
                    nameof(model.TenNhaCungCap),
                    "Tên nhà cung cấp đã tồn tại.");
            }
        }
    }
}