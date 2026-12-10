using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers;

[Authorize(Roles = "Admin")]
public class BannerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public BannerController(
        ApplicationDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // ==========================================
    // 1. DANH SACH BANNER
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword,
        string? trangThai)
    {
        var now = DateTime.Now;

        var query = _context.Set<Banner>()
            .AsNoTracking();

        // Thong ke tong quan

        ViewBag.TongBanner =
            await query.CountAsync();

        ViewBag.DangHienThi =
            await query.CountAsync(x =>
                x.TrangThai &&
                x.NgayBatDau <= now &&
                (!x.NgayKetThuc.HasValue ||
                 x.NgayKetThuc.Value > now));

        ViewBag.ChuaBatDau =
            await query.CountAsync(x =>
                x.TrangThai &&
                x.NgayBatDau > now);

        ViewBag.DaHetHan =
            await query.CountAsync(x =>
                x.TrangThai &&
                x.NgayKetThuc.HasValue &&
                x.NgayKetThuc.Value <= now);

        ViewBag.DangAn =
            await query.CountAsync(x =>
                !x.TrangThai);

        // Tim kiem

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();

            query = query.Where(x =>
                x.TieuDe.Contains(keyword));
        }

        // Loc trang thai

        switch (trangThai)
        {
            case "hienthi":

                query = query.Where(x =>
                    x.TrangThai &&
                    x.NgayBatDau <= now &&
                    (!x.NgayKetThuc.HasValue ||
                     x.NgayKetThuc.Value > now));

                break;

            case "chuabatdau":

                query = query.Where(x =>
                    x.TrangThai &&
                    x.NgayBatDau > now);

                break;

            case "hethan":

                query = query.Where(x =>
                    x.TrangThai &&
                    x.NgayKetThuc.HasValue &&
                    x.NgayKetThuc.Value <= now);

                break;

            case "an":

                query = query.Where(x =>
                    !x.TrangThai);

                break;
        }

        ViewBag.Keyword = keyword;
        ViewBag.TrangThai = trangThai;

        var danhSach = await query
            .OrderBy(x => x.ThuTu)
            .ThenByDescending(x => x.MaBanner)
            .Select(x => new BannerViewModel
            {
                MaBanner = x.MaBanner,
                TieuDe = x.TieuDe,
                HinhAnh = x.HinhAnh,
                LienKet = x.LienKet,
                ThuTu = x.ThuTu,
                NgayBatDau = x.NgayBatDau,
                NgayKetThuc = x.NgayKetThuc,
                TrangThai = x.TrangThai
            })
            .ToListAsync();

        return View(danhSach);
    }

    // ==========================================
    // 2. THEM BANNER - GET
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        int thuTuLonNhat =
            await _context.Set<Banner>()
                .MaxAsync(x => (int?)x.ThuTu) ?? 0;

        var model = new CapNhatBannerViewModel
        {
            ThuTu = thuTuLonNhat < int.MaxValue
                ? thuTuLonNhat + 1
                : int.MaxValue,

            NgayBatDau = DateTime.Now,
            TrangThai = true
        };

        return View(model);
    }

    // ==========================================
    // 3. THEM BANNER - POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CapNhatBannerViewModel model)
    {
        if (model.FileAnh == null ||
            model.FileAnh.Length == 0)
        {
            ModelState.AddModelError(
                nameof(model.FileAnh),
                "Vui lòng chọn hình ảnh Banner.");
        }

        await KiemTraHinhAnh(model.FileAnh);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? hinhAnhMoi = null;

        try
        {
            hinhAnhMoi =
                await LuuHinhAnh(model.FileAnh!);

            var banner = new Banner
            {
                TieuDe = model.TieuDe.Trim(),

                HinhAnh = hinhAnhMoi,

                LienKet =
                    string.IsNullOrWhiteSpace(model.LienKet)
                    ? null
                    : model.LienKet.Trim(),

                ThuTu = model.ThuTu,

                NgayBatDau = model.NgayBatDau,

                NgayKetThuc = model.NgayKetThuc,

                TrangThai = model.TrangThai
            };

            _context.Set<Banner>().Add(banner);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Thêm Banner thành công!";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is IOException ||
            ex is UnauthorizedAccessException)
        {
            XoaHinhAnh(hinhAnhMoi);

            ModelState.AddModelError(
                string.Empty,
                "Không thể lưu Banner. Vui lòng thử lại.");

            return View(model);
        }
    }

    // ==========================================
    // 4. CHI TIET BANNER
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _context.Set<Banner>()
            .AsNoTracking()
            .Where(x => x.MaBanner == id)
            .Select(x => new BannerViewModel
            {
                MaBanner = x.MaBanner,
                TieuDe = x.TieuDe,
                HinhAnh = x.HinhAnh,
                LienKet = x.LienKet,
                ThuTu = x.ThuTu,
                NgayBatDau = x.NgayBatDau,
                NgayKetThuc = x.NgayKetThuc,
                TrangThai = x.TrangThai
            })
            .FirstOrDefaultAsync();

        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    // ==========================================
    // 5. CHINH SUA - GET
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var banner = await _context.Set<Banner>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.MaBanner == id);

        if (banner == null)
        {
            return NotFound();
        }

        var model = new CapNhatBannerViewModel
        {
            MaBanner = banner.MaBanner,
            TieuDe = banner.TieuDe,
            HinhAnhHienTai = banner.HinhAnh,
            LienKet = banner.LienKet,
            ThuTu = banner.ThuTu,
            NgayBatDau = banner.NgayBatDau,
            NgayKetThuc = banner.NgayKetThuc,
            TrangThai = banner.TrangThai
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
        CapNhatBannerViewModel model)
    {
        if (id != model.MaBanner)
        {
            return BadRequest();
        }

        var banner = await _context.Set<Banner>()
            .FirstOrDefaultAsync(x =>
                x.MaBanner == id);

        if (banner == null)
        {
            return NotFound();
        }

        // Lay anh hien tai tu database

        model.HinhAnhHienTai = banner.HinhAnh;

        ModelState.Remove(
            nameof(model.HinhAnhHienTai));

        await KiemTraHinhAnh(model.FileAnh);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string hinhAnhCu = banner.HinhAnh;
        string? hinhAnhMoi = null;

        try
        {
            if (model.FileAnh != null &&
                model.FileAnh.Length > 0)
            {
                hinhAnhMoi =
                    await LuuHinhAnh(model.FileAnh);

                banner.HinhAnh = hinhAnhMoi;
            }

            banner.TieuDe = model.TieuDe.Trim();

            banner.LienKet =
                string.IsNullOrWhiteSpace(model.LienKet)
                ? null
                : model.LienKet.Trim();

            banner.ThuTu = model.ThuTu;

            banner.NgayBatDau = model.NgayBatDau;

            banner.NgayKetThuc = model.NgayKetThuc;

            banner.TrangThai = model.TrangThai;

            await _context.SaveChangesAsync();
        }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is IOException ||
            ex is UnauthorizedAccessException)
        {
            XoaHinhAnh(hinhAnhMoi);

            ModelState.AddModelError(
                string.Empty,
                "Không thể cập nhật Banner.");

            return View(model);
        }

        // Chi xoa anh cu sau khi luu DB thanh cong

        if (hinhAnhMoi != null)
        {
            await XoaAnhNeuKhongConSuDung(hinhAnhCu);
        }

        TempData["Success"] =
            "Cập nhật Banner thành công!";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // 7. BAT / TAT BANNER
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(
        int id)
    {
        var banner = await _context.Set<Banner>()
            .FirstOrDefaultAsync(x =>
                x.MaBanner == id);

        if (banner == null)
        {
            return NotFound();
        }

        banner.TrangThai = !banner.TrangThai;

        try
        {
            await _context.SaveChangesAsync();

            TempData["Success"] =
                banner.TrangThai
                ? "Đã kích hoạt Banner."
                : "Đã ẩn Banner.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "Không thể cập nhật trạng thái Banner.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // 8. XOA BANNER - GET
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.Set<Banner>()
            .AsNoTracking()
            .Where(x => x.MaBanner == id)
            .Select(x => new BannerViewModel
            {
                MaBanner = x.MaBanner,
                TieuDe = x.TieuDe,
                HinhAnh = x.HinhAnh,
                LienKet = x.LienKet,
                ThuTu = x.ThuTu,
                NgayBatDau = x.NgayBatDau,
                NgayKetThuc = x.NgayKetThuc,
                TrangThai = x.TrangThai
            })
            .FirstOrDefaultAsync();

        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    // ==========================================
    // 9. XOA BANNER - POST
    // ==========================================

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id)
    {
        var banner = await _context.Set<Banner>()
            .FirstOrDefaultAsync(x =>
                x.MaBanner == id);

        if (banner == null)
        {
            return NotFound();
        }

        string hinhAnh = banner.HinhAnh;

        try
        {
            _context.Set<Banner>().Remove(banner);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "Không thể xóa Banner.";

            return RedirectToAction(
                nameof(Delete),
                new { id });
        }

        await XoaAnhNeuKhongConSuDung(hinhAnh);

        TempData["Success"] =
            "Xóa Banner thành công!";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // 10. KIEM TRA HINH ANH
    // ==========================================

    private async Task KiemTraHinhAnh(
        IFormFile? file)
    {
        if (file == null)
        {
            return;
        }

        if (file.Length == 0 ||
            file.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError(
                "FileAnh",
                "Ảnh phải có dung lượng từ 1 byte đến 5MB.");

            return;
        }

        string extension = Path
            .GetExtension(file.FileName)
            .ToLowerInvariant();

        string[] allowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        if (!allowedExtensions.Contains(extension))
        {
            ModelState.AddModelError(
                "FileAnh",
                "Chỉ hỗ trợ ảnh JPG, JPEG, PNG, WEBP.");

            return;
        }

        // Kiem tra chu ky tep anh

        byte[] header = new byte[12];

        using var stream = file.OpenReadStream();

        int read = await stream.ReadAtLeastAsync(
            header.AsMemory(),
            12,
         false);

        bool isJpeg =
            read >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF;

        bool isPng =
            read >= 8 &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A;

        bool isWebp =
            read >= 12 &&
            header[0] == 0x52 &&
            header[1] == 0x49 &&
            header[2] == 0x46 &&
            header[3] == 0x46 &&
            header[8] == 0x57 &&
            header[9] == 0x45 &&
            header[10] == 0x42 &&
            header[11] == 0x50;

        bool hopLe = extension switch
        {
            ".jpg" or ".jpeg" => isJpeg,
            ".png" => isPng,
            ".webp" => isWebp,
            _ => false
        };

        if (!hopLe)
        {
            ModelState.AddModelError(
                "FileAnh",
                "Nội dung tệp không đúng định dạng ảnh.");
        }
    }

    // ==========================================
    // 11. LUU HINH ANH
    // ==========================================

    private async Task<string> LuuHinhAnh(
        IFormFile file)
    {
        string folder = Path.Combine(
            _environment.WebRootPath,
            "images",
            "banner");

        Directory.CreateDirectory(folder);

        string extension = Path
            .GetExtension(file.FileName)
            .ToLowerInvariant();

        string fileName =
            Guid.NewGuid().ToString("N") + extension;

        string filePath = Path.Combine(
            folder,
            fileName);

        try
        {
            using var stream = new FileStream(
                filePath,
                FileMode.CreateNew);

            await file.CopyToAsync(stream);
        }
        catch
        {
            XoaHinhAnh("/images/banner/" + fileName);
            throw;
        }

        return "/images/banner/" + fileName;
    }

    // ==========================================
    // 12. XOA HINH ANH KHONG CON SU DUNG
    // ==========================================

    private async Task XoaAnhNeuKhongConSuDung(
        string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            return;
        }

        try
        {
            bool dangSuDung =
                await _context.Set<Banner>()
                    .AnyAsync(x =>
                        x.HinhAnh == imagePath);

            if (!dangSuDung)
            {
                XoaHinhAnh(imagePath);
            }
        }
        catch
        {
            // Khong lam loi thao tac DB
            // da hoan thanh neu don dep anh that bai
        }
    }

    private void XoaHinhAnh(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            return;
        }

        const string prefix = "/images/banner/";

        if (!imagePath.StartsWith(
            prefix,
            StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        string fileName =
            imagePath.Substring(prefix.Length);

        if (fileName != Path.GetFileName(fileName))
        {
            return;
        }

        // Chi xoa file do he thong tao

        string tenKhongDuoi =
            Path.GetFileNameWithoutExtension(fileName);

        if (!Guid.TryParseExact(
            tenKhongDuoi,
            "N",
            out _))
        {
            return;
        }

        string extension = Path
            .GetExtension(fileName)
            .ToLowerInvariant();

        if (extension != ".jpg" &&
            extension != ".jpeg" &&
            extension != ".png" &&
            extension != ".webp")
        {
            return;
        }

        string filePath = Path.Combine(
            _environment.WebRootPath,
            "images",
            "banner",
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
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}