using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;
using MyEStory.Services;

namespace MyEStory.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SanPhamController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly SeoDataService _seoDataService;

        private readonly IWebHostEnvironment _environment;

        public SanPhamController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            SeoDataService seoDataService)
        {
            _context = context;
            _environment = environment;
            _seoDataService = seoDataService;
        }

        // ==========================================
        // 1. DANH SÁCH SẢN PHẨM
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            int? maDanhMuc,
            bool? trangThai)
        {
            var query = _context.Set<SanPham>()
                .AsNoTracking()
                .Include(x => x.MaDanhMucNavigation)
                .Include(x => x.MaNhaCungCapNavigation)
                .Include(x => x.TonKho)
                .AsQueryable();

            // Tìm kiếm theo tên
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(x =>
                    x.TenSanPham.Contains(keyword));
            }

            // Lọc danh mục
            if (maDanhMuc.HasValue)
            {
                query = query.Where(x =>
                    x.MaDanhMuc == maDanhMuc.Value);
            }

            // Lọc trạng thái
            if (trangThai.HasValue)
            {
                query = query.Where(x =>
                    x.TrangThai == trangThai.Value);
            }

            ViewBag.Keyword = keyword;
            ViewBag.MaDanhMuc = maDanhMuc;
            ViewBag.TrangThai = trangThai;

            ViewBag.DanhSachDanhMuc = new SelectList(
                await _context.Set<DanhMuc>()
                    .OrderBy(x => x.TenDanhMuc)
                    .ToListAsync(),
                "MaDanhMuc",
                "TenDanhMuc",
                maDanhMuc);

            // Thống kê sản phẩm
            ViewBag.TongSanPham =
                await _context.Set<SanPham>().CountAsync();

            ViewBag.DangBan =
                await _context.Set<SanPham>()
                    .CountAsync(x => x.TrangThai);

            ViewBag.HetHang =
                await _context.Set<SanPham>()
                    .CountAsync(x =>
                        x.TonKho == null ||
                        x.TonKho.SoLuongTon == 0);

            var danhSach = await query
                .OrderByDescending(x => x.MaSanPham)
                .ToListAsync();

            return View(danhSach);
        }

        // ==========================================
        // 2. HIỂN THỊ FORM THÊM SẢN PHẨM
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new SanPhamViewModel
            {
                TrangThai = true,
                SoLuongTon = 0
            };

            await LoadDropdown(model);

            return View(model);
        }

        // ==========================================
        // 3. XỬ LÝ THÊM SẢN PHẨM
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            SanPhamViewModel model)
        {
            await KiemTraDuLieu(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdown(model);
                return View(model);
            }

            string? anhChinh = null;
            string? anhPhu = null;

            try
            {
                if (model.FileAnh != null)
                {
                    anhChinh =
                        await LuuHinhAnh(model.FileAnh);
                }

                if (model.FileAnhPhu != null)
                {
                    anhPhu =
                        await LuuHinhAnh(model.FileAnhPhu);
                }

                // Tạo sản phẩm
                var sanPham = new SanPham
                {
                    MaDanhMuc = model.MaDanhMuc,
                    MaNhaCungCap = model.MaNhaCungCap,
                    TenSanPham = model.TenSanPham.Trim(),
                    MoTa = model.MoTa,
                    DonGia = model.DonGia,
                    GiaKhuyenMai = model.GiaKhuyenMai,
                    HinhAnh = anhChinh,
                    SoLuotXem = 0,
                    TrangThai = model.TrangThai,
                    NgayTao = DateTime.Now
                };
                // Tự động tạo SEO cho sản phẩm mới
                await _seoDataService.ApplySeoAsync(
                    sanPham,
                    model.SeoTitle,
                    model.SeoDescription);

                // Tạo tồn kho
                sanPham.TonKho = new TonKho
                {
                    SoLuongTon = model.SoLuongTon,
                    NgayCapNhat = DateTime.Now
                };

                // Tạo hình ảnh bổ sung
                if (anhPhu != null)
                {
                    sanPham.HinhAnhSanPham =
                        new HinhAnhSanPham
                        {
                            DuongDan = anhPhu,
                            ThuTu = 1,
                            AnhChinh = false
                        };
                }

                _context.Set<SanPham>().Add(sanPham);

                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (
                ex is DbUpdateException ||
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                XoaHinhAnh(anhChinh);
                XoaHinhAnh(anhPhu);

                ModelState.AddModelError(
                    "",
                    "Không thể lưu sản phẩm. Vui lòng kiểm tra dữ liệu.");

                await LoadDropdown(model);

                return View(model);
            }

            TempData["Success"] =
                "Thêm sản phẩm thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. HIỂN THỊ FORM CHỈNH SỬA
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sanPham = await _context.Set<SanPham>()
                .AsNoTracking()
                .Include(x => x.TonKho)
                .Include(x => x.HinhAnhSanPham)
                .FirstOrDefaultAsync(x =>
                    x.MaSanPham == id);

            if (sanPham == null)
            {
                return NotFound();
            }

            var model = new SanPhamViewModel
            {
                MaSanPham = sanPham.MaSanPham,
                MaDanhMuc = sanPham.MaDanhMuc,
                MaNhaCungCap = sanPham.MaNhaCungCap,
                TenSanPham = sanPham.TenSanPham,
                MoTa = sanPham.MoTa,
                DonGia = sanPham.DonGia,
                GiaKhuyenMai = sanPham.GiaKhuyenMai,
                HinhAnhHienTai = sanPham.HinhAnh,
                AnhPhuHienTai =
                    sanPham.HinhAnhSanPham?.DuongDan,
                SoLuongTon =
                    sanPham.TonKho?.SoLuongTon ?? 0,
                TrangThai = sanPham.TrangThai,
                SoLuotXem = sanPham.SoLuotXem,
                NgayTao = sanPham.NgayTao,
                    // Thông tin SEO
                Slug = sanPham.Slug,
                SeoTitle = sanPham.SeoTitle,
                SeoDescription = sanPham.SeoDescription
            };

            await LoadDropdown(model);

            return View(model);
        }

        // ==========================================
        // 5. XỬ LÝ CHỈNH SỬA
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            SanPhamViewModel model)
        {
            if (id != model.MaSanPham)
            {
                return BadRequest();
            }

            var sanPham = await _context.Set<SanPham>()
                .Include(x => x.TonKho)
                .Include(x => x.HinhAnhSanPham)
                .FirstOrDefaultAsync(x =>
                    x.MaSanPham == id);

            if (sanPham == null)
            {
                return NotFound();
            }

            // Giữ thông tin ảnh từ database
            model.HinhAnhHienTai = sanPham.HinhAnh;
            model.AnhPhuHienTai =
                sanPham.HinhAnhSanPham?.DuongDan;
            // Giữ Slug từ database
            model.Slug = sanPham.Slug;
            ModelState.Remove(nameof(model.Slug));

            await KiemTraDuLieu(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdown(model);
                return View(model);
            }

            string? anhChinhCu = sanPham.HinhAnh;

            string? anhPhuCu =
                sanPham.HinhAnhSanPham?.DuongDan;

            string? anhChinhMoi = null;
            string? anhPhuMoi = null;

            try
            {
                // Cập nhật thông tin sản phẩm
                sanPham.MaDanhMuc = model.MaDanhMuc;
                sanPham.MaNhaCungCap = model.MaNhaCungCap;
                sanPham.TenSanPham = model.TenSanPham.Trim();
                sanPham.MoTa = model.MoTa;
                sanPham.DonGia = model.DonGia;
                sanPham.GiaKhuyenMai = model.GiaKhuyenMai;
                sanPham.TrangThai = model.TrangThai;
                // Cập nhật SEO và giữ nguyên Slug cũ
                await _seoDataService.ApplySeoAsync(
                    sanPham,
                    model.SeoTitle,
                    model.SeoDescription);

                // Cập nhật ảnh đại diện
                if (model.FileAnh != null)
                {
                    anhChinhMoi =
                        await LuuHinhAnh(model.FileAnh);

                    sanPham.HinhAnh = anhChinhMoi;
                }

                // Cập nhật ảnh bổ sung
                if (model.FileAnhPhu != null)
                {
                    anhPhuMoi =
                        await LuuHinhAnh(model.FileAnhPhu);

                    if (sanPham.HinhAnhSanPham == null)
                    {
                        sanPham.HinhAnhSanPham =
                            new HinhAnhSanPham
                            {
                                DuongDan = anhPhuMoi,
                                ThuTu = 1,
                                AnhChinh = false
                            };
                    }
                    else
                    {
                        sanPham.HinhAnhSanPham.DuongDan =
                            anhPhuMoi;
                    }
                }

                // Cập nhật tồn kho
                if (sanPham.TonKho == null)
                {
                    sanPham.TonKho = new TonKho
                    {
                        SoLuongTon = model.SoLuongTon,
                        NgayCapNhat = DateTime.Now
                    };
                }
                else
                {
                    sanPham.TonKho.SoLuongTon =
                        model.SoLuongTon;

                    sanPham.TonKho.NgayCapNhat =
                        DateTime.Now;
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (
                ex is DbUpdateException ||
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                XoaHinhAnh(anhChinhMoi);
                XoaHinhAnh(anhPhuMoi);

                ModelState.AddModelError(
                    "",
                    "Không thể cập nhật sản phẩm.");

                await LoadDropdown(model);

                return View(model);
            }

            // Chỉ xóa ảnh cũ khi đã lưu thành công
            if (anhChinhMoi != null)
            {
                XoaHinhAnh(anhChinhCu);
            }

            if (anhPhuMoi != null)
            {
                XoaHinhAnh(anhPhuCu);
            }

            TempData["Success"] =
                "Cập nhật sản phẩm thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 6. XEM CHI TIẾT SẢN PHẨM
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var sanPham = await _context.Set<SanPham>()
                .AsNoTracking()
                .Include(x => x.MaDanhMucNavigation)
                .Include(x => x.MaNhaCungCapNavigation)
                .Include(x => x.TonKho)
                .Include(x => x.HinhAnhSanPham)
                .FirstOrDefaultAsync(x =>
                    x.MaSanPham == id);

            if (sanPham == null)
            {
                return NotFound();
            }

            return View(sanPham);
        }

        // ==========================================
        // 7. THAY ĐỔI TRẠNG THÁI
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var sanPham = await _context.Set<SanPham>()
                .FindAsync(id);

            if (sanPham == null)
            {
                return NotFound();
            }

            sanPham.TrangThai = !sanPham.TrangThai;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Đã cập nhật trạng thái sản phẩm.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 8. HIỂN THỊ XÁC NHẬN XÓA
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var sanPham = await _context.Set<SanPham>()
                .AsNoTracking()
                .Include(x => x.MaDanhMucNavigation)
                .Include(x => x.TonKho)
                .Include(x => x.ChiTietDonHangs)
                .Include(x => x.DanhGia)
                .Include(x => x.SanPhamYeuThiches)
                .FirstOrDefaultAsync(x =>
                    x.MaSanPham == id);

            if (sanPham == null)
            {
                return NotFound();
            }

            return View(sanPham);
        }

        // ==========================================
        // 9. XỬ LÝ XÓA SẢN PHẨM
        // ==========================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await _context.Set<SanPham>()
                .Include(x => x.TonKho)
                .Include(x => x.HinhAnhSanPham)
                .Include(x => x.ChiTietDonHangs)
                .Include(x => x.DanhGia)
                .Include(x => x.SanPhamYeuThiches)
                .FirstOrDefaultAsync(x =>
                    x.MaSanPham == id);

            if (sanPham == null)
            {
                return NotFound();
            }

            // Bảo vệ dữ liệu đơn hàng và khách hàng
            if (sanPham.ChiTietDonHangs.Any()
                || sanPham.DanhGia.Any()
                || sanPham.SanPhamYeuThiches.Any())
            {
                TempData["Error"] =
                    "Sản phẩm đã có dữ liệu liên quan. "
                    + "Vui lòng ngừng kinh doanh thay vì xóa.";

                return RedirectToAction(nameof(Index));
            }

            string? anhChinh = sanPham.HinhAnh;

            string? anhPhu =
                sanPham.HinhAnhSanPham?.DuongDan;

            // Xóa tồn kho
            if (sanPham.TonKho != null)
            {
                _context.Set<TonKho>()
                    .Remove(sanPham.TonKho);
            }

            // Xóa ảnh bổ sung trong database
            if (sanPham.HinhAnhSanPham != null)
            {
                _context.Set<HinhAnhSanPham>()
                    .Remove(sanPham.HinhAnhSanPham);
            }

            // Xóa sản phẩm
            _context.Set<SanPham>().Remove(sanPham);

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

            XoaHinhAnh(anhChinh);
            XoaHinhAnh(anhPhu);

            TempData["Success"] =
                "Xóa sản phẩm thành công!";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 10. LOAD DANH MỤC VÀ NHÀ CUNG CẤP
        // ==========================================

        private async Task LoadDropdown(
            SanPhamViewModel model)
        {
            model.DanhSachDanhMuc =
                await _context.Set<DanhMuc>()
                    .Where(x => x.TrangThai
                        || x.MaDanhMuc == model.MaDanhMuc)
                    .OrderBy(x => x.TenDanhMuc)
                    .Select(x => new SelectListItem
                    {
                        Value = x.MaDanhMuc.ToString(),
                        Text = x.TenDanhMuc
                    })
                    .ToListAsync();

            model.DanhSachNhaCungCap =
                await _context.Set<NhaCungCap>()
                    .Where(x => x.TrangThai
                        || x.MaNhaCungCap == model.MaNhaCungCap)
                    .OrderBy(x => x.TenNhaCungCap)
                    .Select(x => new SelectListItem
                    {
                        Value = x.MaNhaCungCap.ToString(),
                        Text = x.TenNhaCungCap
                    })
                    .ToListAsync();
        }

        // ==========================================
        // 11. KIỂM TRA DỮ LIỆU
        // ==========================================

        private async Task KiemTraDuLieu(
            SanPhamViewModel model)
        {
            if (string.IsNullOrWhiteSpace(
                model.TenSanPham))
            {
                ModelState.AddModelError(
                    nameof(model.TenSanPham),
                    "Vui lòng nhập tên sản phẩm.");
            }

            bool danhMucHopLe =
                await _context.Set<DanhMuc>()
                    .AnyAsync(x =>
                        x.MaDanhMuc == model.MaDanhMuc
                        && x.TrangThai);

            if (!danhMucHopLe)
            {
                ModelState.AddModelError(
                    nameof(model.MaDanhMuc),
                    "Danh mục không tồn tại hoặc đã ngừng hoạt động.");
            }

            if (model.MaNhaCungCap.HasValue)
            {
                bool nhaCungCapHopLe =
                    await _context.Set<NhaCungCap>()
                        .AnyAsync(x =>
                            x.MaNhaCungCap ==
                            model.MaNhaCungCap.Value
                            && x.TrangThai);

                if (!nhaCungCapHopLe)
                {
                    ModelState.AddModelError(
                        nameof(model.MaNhaCungCap),
                        "Nhà cung cấp không hợp lệ.");
                }
            }

            if (model.DonGia <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.DonGia),
                    "Đơn giá phải lớn hơn 0.");
            }

            if (model.GiaKhuyenMai.HasValue
                && model.GiaKhuyenMai.Value <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.GiaKhuyenMai),
                    "Giá khuyến mãi phải lớn hơn 0.");
            }

            KiemTraHinhAnh(
                model.FileAnh,
                nameof(model.FileAnh));

            KiemTraHinhAnh(
                model.FileAnhPhu,
                nameof(model.FileAnhPhu));
        }

        // ==========================================
        // 12. KIỂM TRA HÌNH ẢNH
        // ==========================================

        private void KiemTraHinhAnh(
            IFormFile? file,
            string fieldName)
        {
            if (file == null)
            {
                return;
            }

            if (file.Length == 0)
            {
                ModelState.AddModelError(
                    fieldName,
                    "Hình ảnh không hợp lệ.");

                return;
            }

            string[] allowedExtensions =
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            string extension = Path.GetExtension(
                file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    fieldName,
                    "Chỉ chấp nhận JPG, JPEG, PNG và WEBP.");
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    fieldName,
                    "Hình ảnh không được vượt quá 5MB.");
            }
        }

        // ==========================================
        // 13. LƯU HÌNH ẢNH
        // ==========================================

        private async Task<string> LuuHinhAnh(
            IFormFile file)
        {
            string folder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "sanpham");

            Directory.CreateDirectory(folder);

            string extension = Path.GetExtension(
                file.FileName).ToLowerInvariant();

            string fileName =
                Guid.NewGuid().ToString() + extension;

            string filePath =
                Path.Combine(folder, fileName);

            try
            {
                using var stream = new FileStream(
                    filePath,
                    FileMode.CreateNew);

                await file.CopyToAsync(stream);
            }
            catch
            {
                XoaHinhAnh("/images/sanpham/" + fileName);
                throw;
            }

            return "/images/sanpham/" + fileName;
        }

        // ==========================================
        // 14. XÓA HÌNH ẢNH
        // ==========================================

        private void XoaHinhAnh(string? hinhAnh)
        {
            if (string.IsNullOrWhiteSpace(hinhAnh))
            {
                return;
            }

            if (!hinhAnh.StartsWith(
                "/images/sanpham/",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string fileName =
                Path.GetFileName(hinhAnh);

            if (!Guid.TryParse(
                Path.GetFileNameWithoutExtension(fileName),
                out _))
            {
                return;
            }

            string filePath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "sanpham",
                fileName);

            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (IOException)
            {
                // Không làm gián đoạn chương trình
            }
            catch (UnauthorizedAccessException)
            {
                // Không có quyền xóa file
            }
        }
    }
}