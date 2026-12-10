using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyEStory.Models.ViewModels;
using MyEStory.Services;

namespace MyEStory.Controllers;

[Authorize(Roles = "KhachHang")]
[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public class YeuThichController : Controller
{
    private readonly IYeuThichService _yeuThichService;

    private readonly ILogger<YeuThichController> _logger;

    public YeuThichController(
        IYeuThichService yeuThichService,
        ILogger<YeuThichController> logger)
    {
        _yeuThichService = yeuThichService;

        _logger = logger;
    }


    // ==========================================
    // 1. LAY MA NGUOI DUNG TU CLAIMS
    // ==========================================

    private int GetUserId()
    {
        var claim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (int.TryParse(claim, out int maNguoiDung)
            && maNguoiDung > 0)
        {
            return maNguoiDung;
        }

        return 0;
    }


    // ==========================================
    // 2. TRANG DANH SACH SAN PHAM YEU THICH
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword,
        string sapXep = "moi-nhat",
        int page = 1)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Unauthorized();
        }

        keyword = keyword?.Trim();

        page = Math.Max(1, page);

        var model = await _yeuThichService
            .LayDanhSachAsync(
                maNguoiDung,
                keyword,
                sapXep,
                page,
                12);

        return View(model);
    }


    // ==========================================
    // 3. THEM SAN PHAM YEU THICH
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Them(
        int maSanPham)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Unauthorized(new
            {
                success = false,

                message = "Vui lòng đăng nhập."
            });
        }

        if (!ModelState.IsValid || maSanPham <= 0)
        {
            return BadRequest(new
            {
                success = false,

                message = "Mã sản phẩm không hợp lệ."
            });
        }

        try
        {
            var result = await _yeuThichService
                .ThemAsync(
                    maNguoiDung,
                    maSanPham);

            return TraKetQua(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Lỗi thêm yêu thích. User: {UserId}, Product: {ProductId}",
                maNguoiDung,
                maSanPham);

            return LoiHeThong();
        }
    }


    // ==========================================
    // 4. XOA SAN PHAM YEU THICH
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(
        int maSanPham)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Unauthorized(new
            {
                success = false,

                message = "Vui lòng đăng nhập."
            });
        }

        if (!ModelState.IsValid || maSanPham <= 0)
        {
            return BadRequest(new
            {
                success = false,

                message = "Mã sản phẩm không hợp lệ."
            });
        }

        try
        {
            var result = await _yeuThichService
                .XoaAsync(
                    maNguoiDung,
                    maSanPham);

            return TraKetQua(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Lỗi xóa yêu thích. User: {UserId}, Product: {ProductId}",
                maNguoiDung,
                maSanPham);

            return LoiHeThong();
        }
    }


    // ==========================================
    // 5. CAP NHAT TRANG THAI NUT TRAI TIM
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhatTrangThai(
        [FromBody] YeuThichRequestViewModel? request)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Unauthorized(new
            {
                success = false,

                message = "Vui lòng đăng nhập."
            });
        }

        if (!ModelState.IsValid
            || request == null
            || request.MaSanPham <= 0)
        {
            return BadRequest(new
            {
                success = false,

                message = "Dữ liệu yêu thích không hợp lệ."
            });
        }

        try
        {
            var result = await _yeuThichService
                .CapNhatTrangThaiAsync(
                    maNguoiDung,
                    request.MaSanPham,
                    request.DaYeuThich);

            return TraKetQua(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Lỗi cập nhật yêu thích. User: {UserId}, Product: {ProductId}",
                maNguoiDung,
                request.MaSanPham);

            return LoiHeThong();
        }
    }


    // ==========================================
    // 6. KIEM TRA SAN PHAM DA YEU THICH
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> KiemTra(
        int maSanPham)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Unauthorized();
        }

        if (!ModelState.IsValid || maSanPham <= 0)
        {
            return BadRequest(new
            {
                success = false,

                message = "Mã sản phẩm không hợp lệ."
            });
        }

        bool daYeuThich = await _yeuThichService
            .KiemTraYeuThichAsync(
                maNguoiDung,
                maSanPham);

        return Json(new
        {
            success = true,

            maSanPham,

            daYeuThich
        });
    }


    // ==========================================
    // 7. LAY DANH SACH MA SAN PHAM YEU THICH
    // ==========================================

    [HttpGet]
    public async Task<IActionResult>
        DanhSachMaSanPham()
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Unauthorized();
        }

        var danhSach = await _yeuThichService
            .LayDanhSachMaSanPhamAsync(
                maNguoiDung);

        return Json(new
        {
            success = true,

            maSanPhams = danhSach,

            count = danhSach.Count
        });
    }


    // ==========================================
    // 8. DEM SO LUONG SAN PHAM YEU THICH
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Count()
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Unauthorized();
        }

        int soLuong = await _yeuThichService
            .DemYeuThichAsync(
                maNguoiDung);

        return Json(new
        {
            success = true,

            count = soLuong
        });
    }


    // ==========================================
    // 9. TRA KET QUA JSON DUNG CHUNG
    // ==========================================

    private IActionResult TraKetQua(
        YeuThichResultViewModel result)
    {
        var response = new
        {
            success = result.Success,

            message = result.Message,

            maSanPham = result.MaSanPham,

            daYeuThich = result.DaYeuThich,

            tongYeuThich = result.TongYeuThich
        };

        if (!result.Success)
        {
            return BadRequest(response);
        }

        return Json(response);
    }


    // ==========================================
    // 10. TRA LOI HE THONG
    // ==========================================

    private IActionResult LoiHeThong()
    {
        return StatusCode(500, new
        {
            success = false,

            message =
                "Có lỗi xảy ra. Vui lòng thử lại sau."
        });
    }
}