using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using MyEStory.Data;
using MyEStory.Models.Entities;

namespace MyEStory.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DanhMucController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public DanhMucController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ==========================================
        // 1. DANH SÁCH VÀ TÌM KIẾM
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            bool? trangThai)
        {
            var query = _context.Set<DanhMuc>()
                .AsNoTracking()
                .Include(x => x.SanPhams)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(x =>
                    x.TenDanhMuc.Contains(keyword));
            }

            if (trangThai.HasValue)
            {
                query = query.Where(x =>
                    x.TrangThai == trangThai.Value);
            }

            ViewBag.Keyword = keyword;
            ViewBag.TrangThai = trangThai;

            var danhSach = await query
                .OrderByDescending(x => x.MaDanhMuc)
                .ToListAsync();

            return View(danhSach);
        }

        // ==========================================
        // 2. HIỂN THỊ TRANG THÊM DANH MỤC
        // ==========================================

        [HttpGet]
        public IActionResult Create()
        {
            return View(new DanhMuc
            {
                TrangThai = true
            });
        }

        // ==========================================
        // 3. XỬ LÝ THÊM DANH MỤC
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("TenDanhMuc,MoTa,TrangThai")]
            DanhMuc model,
            IFormFile? fileAnh)
        {
            model.TenDanhMuc =
                model.TenDanhMuc?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(model.TenDanhMuc))
            {
                ModelState.AddModelError(
                    nameof(model.TenDanhMuc),
                    "Vui lòng nhập tên danh mục.");
            }

            bool trungTen = await _context.Set<DanhMuc>()
                .AnyAsync(x =>
                    x.TenDanhMuc == model.TenDanhMuc);

            if (trungTen)
            {
                ModelState.AddModelError(
                    nameof(model.TenDanhMuc),
                    "Tên danh mục đã tồn tại.");
            }

            KiemTraHinhAnh(fileAnh);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (fileAnh != null && fileAnh.Length > 0)
            {
                model.HinhAnh = await LuuHinhAnh(fileAnh);
            }

            _context.Set<DanhMuc>().Add(model);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx
                    && (sqlEx.Number == 2601
                        || sqlEx.Number == 2627))
            {
                XoaHinhAnh(model.HinhAnh);
                model.HinhAnh = null;

                ModelState.AddModelError(
                    nameof(model.TenDanhMuc),
                    "Tên danh mục đã tồn tại.");

                return View(model);
            }

            TempData["Success"] =
                "Thêm danh mục thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. HIỂN THỊ TRANG CHỈNH SỬA
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var danhMuc = await _context.Set<DanhMuc>()
                .FindAsync(id);

            if (danhMuc == null)
            {
                return NotFound();
            }

            return View(danhMuc);
        }

        // ==========================================
        // 5. XỬ LÝ CHỈNH SỬA
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("MaDanhMuc,TenDanhMuc,MoTa,TrangThai")]
            DanhMuc model,
            IFormFile? fileAnh)
        {
            if (id != model.MaDanhMuc)
            {
                return BadRequest();
            }

            var danhMuc = await _context.Set<DanhMuc>()
                .FindAsync(id);

            if (danhMuc == null)
            {
                return NotFound();
            }

            model.TenDanhMuc =
                model.TenDanhMuc?.Trim() ?? "";

            model.HinhAnh = danhMuc.HinhAnh;

            if (string.IsNullOrWhiteSpace(model.TenDanhMuc))
            {
                ModelState.AddModelError(
                    nameof(model.TenDanhMuc),
                    "Vui lòng nhập tên danh mục.");
            }

            bool trungTen = await _context.Set<DanhMuc>()
                .AnyAsync(x =>
                    x.TenDanhMuc == model.TenDanhMuc
                    && x.MaDanhMuc != id);

            if (trungTen)
            {
                ModelState.AddModelError(
                    nameof(model.TenDanhMuc),
                    "Tên danh mục đã tồn tại.");
            }

            KiemTraHinhAnh(fileAnh);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? anhCu = danhMuc.HinhAnh;
            string? anhMoi = null;

            danhMuc.TenDanhMuc = model.TenDanhMuc;
            danhMuc.MoTa = model.MoTa;
            danhMuc.TrangThai = model.TrangThai;

            if (fileAnh != null && fileAnh.Length > 0)
            {
                anhMoi = await LuuHinhAnh(fileAnh);
                danhMuc.HinhAnh = anhMoi;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx
                    && (sqlEx.Number == 2601
                        || sqlEx.Number == 2627))
            {
                XoaHinhAnh(anhMoi);

                ModelState.AddModelError(
                    nameof(model.TenDanhMuc),
                    "Tên danh mục đã tồn tại.");

                return View(model);
            }

            if (anhMoi != null)
            {
                XoaHinhAnh(anhCu);
            }

            TempData["Success"] =
                "Cập nhật danh mục thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 6. THAY ĐỔI TRẠNG THÁI
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var danhMuc = await _context.Set<DanhMuc>()
                .FindAsync(id);

            if (danhMuc == null)
            {
                return NotFound();
            }

            danhMuc.TrangThai = !danhMuc.TrangThai;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Đã cập nhật trạng thái danh mục.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 7. HIỂN THỊ XÁC NHẬN XÓA
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var danhMuc = await _context.Set<DanhMuc>()
                .Include(x => x.SanPhams)
                .FirstOrDefaultAsync(x =>
                    x.MaDanhMuc == id);

            if (danhMuc == null)
            {
                return NotFound();
            }

            return View(danhMuc);
        }

        // ==========================================
        // 8. XỬ LÝ XÓA DANH MỤC
        // ==========================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var danhMuc = await _context.Set<DanhMuc>()
                .Include(x => x.SanPhams)
                .FirstOrDefaultAsync(x =>
                    x.MaDanhMuc == id);

            if (danhMuc == null)
            {
                return NotFound();
            }

            // Không xóa danh mục đang chứa sản phẩm
            if (danhMuc.SanPhams.Any())
            {
                TempData["Error"] =
                    "Không thể xóa danh mục đang chứa sản phẩm.";

                return RedirectToAction(nameof(Index));
            }

            string? hinhAnh = danhMuc.HinhAnh;

            _context.Set<DanhMuc>().Remove(danhMuc);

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

            XoaHinhAnh(hinhAnh);

            TempData["Success"] =
                "Xóa danh mục thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 9. KIỂM TRA HÌNH ẢNH
        // ==========================================

        private void KiemTraHinhAnh(IFormFile? fileAnh)
        {
            if (fileAnh == null || fileAnh.Length == 0)
            {
                return;
            }

            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            string extension = Path.GetExtension(
                fileAnh.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    "fileAnh",
                    "Chỉ chấp nhận JPG, JPEG, PNG và WEBP.");
            }

            if (fileAnh.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    "fileAnh",
                    "Hình ảnh không được vượt quá 5MB.");
            }
        }

        // ==========================================
        // 10. LƯU HÌNH ẢNH
        // ==========================================

        private async Task<string> LuuHinhAnh(
            IFormFile fileAnh)
        {
            string folder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "danhmuc");

            Directory.CreateDirectory(folder);

            string extension = Path.GetExtension(
                fileAnh.FileName).ToLowerInvariant();

            string fileName =
                Guid.NewGuid().ToString() + extension;

            string filePath = Path.Combine(
                folder, fileName);

            using (var stream = new FileStream(
                filePath, FileMode.CreateNew))
            {
                await fileAnh.CopyToAsync(stream);
            }

            return "/images/danhmuc/" + fileName;
        }

        // ==========================================
        // 11. XÓA HÌNH ẢNH CŨ
        // ==========================================

        private void XoaHinhAnh(string? hinhAnh)
        {
            if (string.IsNullOrWhiteSpace(hinhAnh))
            {
                return;
            }

            if (!hinhAnh.StartsWith(
                "/images/danhmuc/",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string fileName = Path.GetFileName(hinhAnh);

            // Chỉ xóa ảnh có tên GUID do hệ thống tạo
            if (!Guid.TryParse(
                Path.GetFileNameWithoutExtension(fileName),
                out _))
            {
                return;
            }

            string filePath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "danhmuc",
                fileName);

            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    System.IO.File.Delete(filePath);
                }
                catch (IOException)
                {
                    // Không làm gián đoạn cập nhật database
                }
                catch (UnauthorizedAccessException)
                {
                    // Không có quyền xóa file
                }
            }
        }
    }
}