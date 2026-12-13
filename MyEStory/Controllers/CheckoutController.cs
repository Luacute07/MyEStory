using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;
using MyEStory.Services;
using System.Security.Claims;

namespace MyEStory.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ICheckoutService _checkoutService;
    private readonly ICartService _cartService;
    private readonly ILogger<CheckoutController> _logger;

    private const string CHECKOUT_TOKEN_KEY = "MYEStore.CheckoutToken";

    public CheckoutController(
        ApplicationDbContext context,
        ICheckoutService checkoutService,
        ICartService cartService,
        ILogger<CheckoutController> logger)
    {
        _context = context;
        _checkoutService = checkoutService;
        _cartService = cartService;
        _logger = logger;
    }

    // 1. LAY MA NGUOI DUNG DANG NHAP
    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out int id) ? id : 0;
    }

    // 2. HIEN THI TRANG DAT HANG
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        int maNguoiDung = GetUserId();
        if (maNguoiDung <= 0)
            return Challenge();

        var model = await _checkoutService.GetCheckoutAsync(maNguoiDung);
        if (!model.CoTheDatHang)
        {
            TempData["Error"] = "Vui lòng chọn sản phẩm hợp lệ.";
            return RedirectToAction("Index", "Cart");
        }

        var token = Guid.NewGuid().ToString("N");
        HttpContext.Session.SetString(CHECKOUT_TOKEN_KEY, token);
        model.CheckoutToken = token;
        return View(model);
    }

    // 3. AJAX KIEM TRA VOUCHER
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyVoucher(string? maGiamGia)
    {
        int maNguoiDung = GetUserId();
        if (maNguoiDung <= 0)
            return Unauthorized();

        var model = await _checkoutService.GetCheckoutAsync(maNguoiDung);
        if (!model.CoTheDatHang)
        {
            return Json(new
            {
                success = false,
                message = "Giỏ hàng không hợp lệ."
            });
        }

        var result = await _checkoutService.ValidateVoucherAsync(
            maGiamGia, model.TongTienHang);

        return Json(new
        {
            success = result.Success,
            message = result.Message,
            tongTienHang = model.TongTienHang,
            phiVanChuyen = model.PhiVanChuyen,
            tienGiamGia = result.TienGiamGia,
            tongThanhToan = model.TongTienHang
                + model.PhiVanChuyen - result.TienGiamGia
        });
    }

    // 4. XAC NHAN DAT HANG
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        int maNguoiDung = GetUserId();
        if (maNguoiDung <= 0)
            return Challenge();

        // KIEM TRA TOKEN DAT HANG
        var sessionToken = HttpContext.Session.GetString(CHECKOUT_TOKEN_KEY);
        if (string.IsNullOrEmpty(sessionToken) || sessionToken != model.CheckoutToken)
        {
            TempData["Error"] = "Phiên đặt hàng đã hết hạn. Vui lòng kiểm tra lại giỏ hàng.";
            return RedirectToAction("Index", "Cart");
        }

        // KHONG TIN DU LIEU SAN PHAM TU CLIENT
        ModelState.Remove(nameof(model.Items));
        ModelState.Remove(nameof(model.PhiVanChuyen));
        ModelState.Remove(nameof(model.TienGiamGia));

        var currentCheckout = await _checkoutService.GetCheckoutAsync(maNguoiDung);
        if (!currentCheckout.CoTheDatHang)
        {
            TempData["Error"] = "Giỏ hàng không còn hợp lệ.";
            return RedirectToAction("Index", "Cart");
        }

        model.Items = currentCheckout.Items;
        model.PhiVanChuyen = currentCheckout.PhiVanChuyen;

        // KIEM TRA LAI VOUCHER
        var voucher = await _checkoutService.ValidateVoucherAsync(
            model.MaGiamGia, model.TongTienHang);

        if (voucher.Success)
        {
            model.TienGiamGia = voucher.TienGiamGia;
        }
        else
        {
            model.TienGiamGia = 0;
            ModelState.AddModelError(nameof(model.MaGiamGia), voucher.Message);
        }
        model.ThongBaoVoucher = voucher.Message;

        if (!ModelState.IsValid)
            return View("Index", model);

        // TAO DON HANG
        var result = await _checkoutService.PlaceOrderAsync(maNguoiDung, model);
        if (!result.Success || !result.MaDonHang.HasValue)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View("Index", model);
        }

        // DON HANG DA COMMIT THANH CONG
        HttpContext.Session.Remove(CHECKOUT_TOKEN_KEY);

        // CHI XOA SAN PHAM DA DAT MUA
        try
        {
            foreach (var maSanPham in result.SanPhamDaMua)
            {
                await _cartService.RemoveAsync(maSanPham);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "Đơn hàng {OrderId} đã tạo nhưng chưa dọn sạch giỏ hàng.",
                result.MaDonHang);
            TempData["CartWarning"] = "Đơn hàng đã được tạo. Vui lòng kiểm tra lại giỏ hàng.";
        }

        // CHUYEN HUONG THEO PHUONG THUC THANH TOAN
        if (result.PhuongThucThanhToan == "PayPal")
        {
            return RedirectToAction("Index", "Payment",
                new { id = result.MaDonHang.Value });
        }
        // THANH TOAN VNPAY
        if (result.PhuongThucThanhToan == "VNPay")
        {
            return RedirectToAction("Index", "VnPay",
                new { id = result.MaDonHang.Value });
        }
        // THANH TOAN COD
        return RedirectToAction(nameof(Success),
            new { id = result.MaDonHang.Value });
    }

    // 5. TRANG DAT HANG THANH CONG
    [HttpGet]
    public async Task<IActionResult> Success(long id)
    {
        int maNguoiDung = GetUserId();
        if (maNguoiDung <= 0)
            return Challenge();

        var donHang = await _context.Set<DonHang>()
            .AsNoTracking()
            .Include(x => x.MaTrangThaiNavigation)
            .Include(x => x.ThanhToans)
            .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.MaSanPhamNavigation)
            .FirstOrDefaultAsync(x => x.MaDonHang == id
                && x.MaNguoiDung == maNguoiDung);

        if (donHang == null)
            return NotFound();

        return View(donHang);
    }
}
