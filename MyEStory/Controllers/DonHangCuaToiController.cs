using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyEStory.Services;

namespace MyEStory.Controllers;

[Authorize(Roles = "KhachHang")]
public class DonHangCuaToiController : Controller
{
    private readonly ILichSuDonHangService
        _lichSuDonHangService;

    private readonly ILogger<DonHangCuaToiController>
        _logger;


    // ==========================================
    // 1. CONSTRUCTOR
    // ==========================================

    public DonHangCuaToiController(
        ILichSuDonHangService lichSuDonHangService,
        ILogger<DonHangCuaToiController> logger)
    {
        _lichSuDonHangService =
            lichSuDonHangService;

        _logger = logger;
    }


    // ==========================================
    // 2. LAY MA NGUOI DUNG DANG NHAP
    // ==========================================

    private int GetUserId()
    {
        var value = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return int.TryParse(value, out int id)
            ? id
            : 0;
    }


    // ==========================================
    // 3. DANH SACH DON HANG CUA TOI
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword,
        int? maTrangThai,
        int page = 1)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Challenge();
        }


        // CHUAN HOA DU LIEU

        keyword = keyword?.Trim();

        page = Math.Max(1, page);

        if (maTrangThai.HasValue &&
            (maTrangThai.Value < 1 ||
             maTrangThai.Value > 6))
        {
            maTrangThai = null;
        }


        // LAY DANH SACH DON HANG

        var model =
            await _lichSuDonHangService
                .LayDanhSachAsync(
                    maNguoiDung,
                    keyword,
                    maTrangThai,
                    page,
                    10);


        ViewData["Title"] =
            "Đơn hàng của tôi";


        return View(model);
    }


    // ==========================================
    // 4. CHI TIET DON HANG
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Details(long id)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Challenge();
        }

        if (id <= 0)
        {
            return NotFound();
        }


        // LAY CHI TIET VA KIEM TRA QUYEN SO HUU

        var model =
            await _lichSuDonHangService
                .LayChiTietAsync(
                    maNguoiDung,
                    id);


        if (model == null)
        {
            _logger.LogWarning(
                "Người dùng {UserId} truy cập " +
                "đơn hàng {OrderId} không tồn tại " +
                "hoặc không thuộc tài khoản.",
                maNguoiDung,
                id);

            return NotFound();
        }


        ViewData["Title"] =
            $"Chi tiết đơn hàng #{id}";


        return View(model);
    }


    // ==========================================
    // 5. THEO DOI DON HANG
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Tracking(long id)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Challenge();
        }

        if (id <= 0)
        {
            return NotFound();
        }


        // KIEM TRA QUYEN SO HUU

        bool coQuyen =
            await _lichSuDonHangService
                .KiemTraQuyenSoHuuAsync(
                    maNguoiDung,
                    id);

        if (!coQuyen)
        {
            return NotFound();
        }


        // SU DUNG GIAO DIEN CHI TIET DON HANG

        return RedirectToAction(
            nameof(Details),
            new { id });
    }


    // ==========================================
    // 6. TIEP TUC THANH TOAN PAYPAL
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult>
        TiepTucThanhToan(long id)
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Challenge();
        }

        if (id <= 0)
        {
            return NotFound();
        }


        // LAY DON HANG TU DATABASE

        var model =
            await _lichSuDonHangService
                .LayChiTietAsync(
                    maNguoiDung,
                    id);

        if (model == null)
        {
            return NotFound();
        }


        // KIEM TRA DON HANG DA HUY

        if (model.DaHuy)
        {
            TempData["Error"] =
                "Đơn hàng đã hủy, " +
                "không thể thanh toán.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }


        // KIEM TRA DON HANG DA HOAN THANH

        if (model.DaHoanThanh)
        {
            TempData["Error"] =
                "Đơn hàng đã hoàn thành.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }


        // KIEM TRA DA THANH TOAN

        if (model.DaThanhToan)
        {
            TempData["Success"] =
                "Đơn hàng này đã được thanh toán.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }


        // KIEM TRA PHUONG THUC THANH TOAN

        if (model.PhuongThuc != "PayPal")
        {
            TempData["Error"] =
                "Đơn hàng không sử dụng " +
                "phương thức thanh toán PayPal.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }


        // KIEM TRA DIEU KIEN THANH TOAN

        if (!model.CoTheThanhToanPayPal)
        {
            TempData["Error"] =
                "Đơn hàng hiện không đủ " +
                "điều kiện thanh toán.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }


        // CHUYEN DEN PAYMENT CONTROLLER

        return RedirectToAction(
            "Index",
            "Payment",
            new { id });
    }


    // ==========================================
    // 7. DEM DON HANG DANG XU LY - AJAX
    // ==========================================

    [HttpGet]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Count()
    {
        int maNguoiDung = GetUserId();

        if (maNguoiDung <= 0)
        {
            return Unauthorized();
        }


        var soLuong =
            await _lichSuDonHangService
                .DemDonHangDangXuLyAsync(
                    maNguoiDung);


        return Json(new
        {
            success = true,

            count = soLuong
        });
    }
}