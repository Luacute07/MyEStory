using System.Data;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.Settings;
using MyEStory.Models.ViewModels;
using MyEStory.Services;

namespace MyEStory.Controllers;

[Authorize]
public class PaymentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IPayPalService _payPalService;
    private readonly PayPalSettings _settings;
    private readonly ILogger<PaymentController> _logger;

    public PaymentController(
        ApplicationDbContext context,
        IPayPalService payPalService,
        IOptions<PayPalSettings> options,
        ILogger<PaymentController> logger)
    {
        _context = context;
        _payPalService = payPalService;
        _settings = options.Value;
        _logger = logger;
    }


    // =========================================
    // 1. LAY MA NGUOI DUNG DANG NHAP
    // =========================================

    private int GetUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out int id)
            ? id
            : 0;
    }


    // =========================================
    // 2. LAY THANH TOAN THUOC KHACH HANG
    // =========================================

    private async Task<ThanhToan?> GetPaymentAsync(
        long id)
    {
        int userId = GetUserId();

        if (userId <= 0)
        {
            return null;
        }

        return await _context.Set<ThanhToan>()

            .Include(x => x.MaDonHangNavigation)

            .ThenInclude(x => x.MaTrangThaiNavigation)

            .Where(x =>
                x.MaDonHang == id &&
                x.MaDonHangNavigation.MaNguoiDung
                    == userId)

            .OrderByDescending(x => x.MaThanhToan)

            .FirstOrDefaultAsync();
    }


    // =========================================
    // 3. TRANG THANH TOAN
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Index(long id)
    {
        var payment = await GetPaymentAsync(id);

        if (payment == null)
        {
            return NotFound();
        }

        var order = payment.MaDonHangNavigation;

        decimal amountUsd = 0;

        if (payment.PhuongThuc == "PayPal")
        {
            amountUsd = payment.SoTienNgoaiTe
                ?? (payment.SoTien > 0
                    ? _payPalService.ConvertToUsd(
                        payment.SoTien)
                    : 0);
        }

        var model = new PaymentViewModel
        {
            MaDonHang = order.MaDonHang,

            MaThanhToan = payment.MaThanhToan,

            TenNguoiNhan = order.TenNguoiNhan,

            PhuongThuc = payment.PhuongThuc,

            TongTienHang = order.TongTienHang,

            PhiVanChuyen = order.PhiVanChuyen,

            TienGiamGia = order.TienGiamGia,

            TongThanhToan = payment.SoTien,

            SoTienUsd = amountUsd,

            TyGia = payment.TyGia
                ?? _settings.ExchangeRate,

            LoaiTienTe = payment.LoaiTienTe
                ?? _settings.Currency,

            TrangThaiThanhToan = payment.TrangThai,

            TrangThaiDonHang =
                order.MaTrangThaiNavigation.TenTrangThai,

            PayPalOrderId = payment.PayPalOrderId,

            MaGiaoDich = payment.MaGiaoDich,

            NgayThanhToan = payment.NgayThanhToan,

            DaHuy = order.MaTrangThai == 6
        };

        return View(model);
    }


    // =========================================
    // 4. TAO GIAO DICH PAYPAL
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(long id)
    {
        try
        {
            // Luu so tien va ty gia truoc khi goi PayPal
            var payment = await GetPaymentAsync(id);

            if (payment == null)
            {
                return NotFound();
            }

            if (payment.PhuongThuc != "PayPal")
            {
                return BadRequest(
                    "Đơn hàng không sử dụng PayPal.");
            }

            if (payment.TrangThai == "Đã thanh toán")
            {
                TempData["Success"] =
                    "Đơn hàng đã được thanh toán.";

                return RedirectToAction(
                    nameof(Index), new { id });
            }

            if (!CanPay(payment))
            {
                return BadRequest(
                    "Đơn hàng không thể thanh toán.");
            }

            // Kiem tra va luu so tien ngoai te
            await using (var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable))
            {
                await _context.Entry(payment).ReloadAsync();

                await _context.Entry(
                    payment.MaDonHangNavigation)
                    .ReloadAsync();

                if (!CanPay(payment))
                {
                    return RedirectToAction(
                        nameof(Index), new { id });
                }

                if (!payment.SoTienNgoaiTe.HasValue)
                {
                    payment.SoTienNgoaiTe =
                        _payPalService.ConvertToUsd(
                            payment.SoTien);

                    payment.LoaiTienTe =
                        _settings.Currency;

                    payment.TyGia =
                        _settings.ExchangeRate;

                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }

            JsonElement paypalOrder;

            // Neu da co PayPal Order ID thi dung lai
            if (!string.IsNullOrWhiteSpace(
                payment.PayPalOrderId))
            {
                paypalOrder =
                    await _payPalService.GetOrderAsync(
                        payment.PayPalOrderId);
            }
            else
            {
                string returnUrl = Url.Action(
                    nameof(Return),
                    "Payment",
                    new { id },
                    Request.Scheme)
                    ?? throw new InvalidOperationException(
                        "Không tạo được Return URL.");

                string cancelUrl = Url.Action(
                    nameof(Cancel),
                    "Payment",
                    new { id },
                    Request.Scheme)
                    ?? throw new InvalidOperationException(
                        "Không tạo được Cancel URL.");

                paypalOrder =
                    await _payPalService.CreateOrderAsync(
                        payment.MaDonHang,
                        payment.MaThanhToan,
                        payment.SoTienNgoaiTe!.Value,
                        returnUrl,
                        cancelUrl);

                string paypalOrderId =
                    GetString(paypalOrder, "id");

                if (string.IsNullOrWhiteSpace(
                    paypalOrderId))
                {
                    throw new InvalidOperationException(
                        "PayPal không trả về mã giao dịch.");
                }

                // Luu PayPal Order ID
                await using var transaction =
                    await _context.Database
                        .BeginTransactionAsync(
                            IsolationLevel.Serializable);

                await _context.Entry(payment).ReloadAsync();

                if (string.IsNullOrWhiteSpace(
                    payment.PayPalOrderId))
                {
                    payment.PayPalOrderId = paypalOrderId;

                    await _context.SaveChangesAsync();
                }
                else if (payment.PayPalOrderId
                    != paypalOrderId)
                {
                    throw new InvalidOperationException(
                        "Đã tồn tại giao dịch PayPal khác.");
                }

                await transaction.CommitAsync();
            }

            string status =
                GetString(paypalOrder, "status");

            // PayPal da duoc khach hang chap thuan
            // hoac da thu tien truoc do
            if (status == "APPROVED" ||
                status == "COMPLETED")
            {
                return RedirectToAction(
                    nameof(Return),
                    new
                    {
                        id,
                        token = payment.PayPalOrderId
                    });
            }

            // Tim duong dan thanh toan PayPal
            string? approvalUrl =
                GetApprovalUrl(paypalOrder);

            if (string.IsNullOrWhiteSpace(approvalUrl))
            {
                TempData["Error"] =
                    "Không tìm thấy liên kết thanh toán PayPal.";

                return RedirectToAction(
                    nameof(Index), new { id });
            }

            return Redirect(approvalUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Loi tao PayPal Order cho don {OrderId}",
                id);

            TempData["Error"] =
                "Không thể tạo giao dịch PayPal. " +
                "Vui lòng thử lại.";

            return RedirectToAction(
                nameof(Index), new { id });
        }
    }


    // =========================================
    // 5. PAYPAL CHUYEN HUONG VE WEBSITE
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Return(
        long id,
        string? token)
    {
        var payment = await GetPaymentAsync(id);

        if (payment == null)
        {
            return NotFound();
        }

        if (payment.PhuongThuc != "PayPal")
        {
            return BadRequest();
        }

        if (string.IsNullOrWhiteSpace(token) ||
            token != payment.PayPalOrderId)
        {
            return BadRequest(
                "Mã giao dịch PayPal không hợp lệ.");
        }

        if (payment.TrangThai == "Đã thanh toán")
        {
            return RedirectToAction(
                nameof(Index), new { id });
        }

        // GET chi tiep nhan ket qua chuyen huong
        // Khong thuc hien thu tien tai day

        TempData["PayPalApproved"] = true;

        return RedirectToAction(
            nameof(Index), new { id });
    }


    // =========================================
    // 6. CAPTURE - XAC NHAN VA THU TIEN
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Capture(long id)
    {
        try
        {
            var payment = await GetPaymentAsync(id);

            if (payment == null)
            {
                return NotFound();
            }

            if (payment.PhuongThuc != "PayPal")
            {
                return BadRequest(
                    "Phương thức thanh toán không hợp lệ.");
            }

            if (payment.TrangThai == "Đã thanh toán")
            {
                TempData["Success"] =
                    "Đơn hàng đã được thanh toán.";

                return RedirectToAction(
                    nameof(Index), new { id });
            }

            if (string.IsNullOrWhiteSpace(
                payment.PayPalOrderId))
            {
                return BadRequest(
                    "Chưa tạo giao dịch PayPal.");
            }

            // Kiem tra giao dich truc tiep tu PayPal
            var paypalOrder =
                await _payPalService.GetOrderAsync(
                    payment.PayPalOrderId);

            if (!ValidatePayPalOrder(
                paypalOrder, payment))
            {
                throw new InvalidOperationException(
                    "Thông tin giao dịch không khớp.");
            }

            string status =
                GetString(paypalOrder, "status");

            JsonElement result;

            // Neu PayPal da thu tien thi khong Capture lai
            if (status == "COMPLETED")
            {
                result = paypalOrder;
            }
            else
            {
                if (status != "APPROVED")
                {
                    TempData["Error"] =
                        "Khách hàng chưa chấp thuận thanh toán.";

                    return RedirectToAction(
                        nameof(Index), new { id });
                }

                // Kiem tra lai trang thai don hang
                await _context.Entry(payment).ReloadAsync();

                await _context.Entry(
                    payment.MaDonHangNavigation)
                    .ReloadAsync();

                if (!CanPay(payment))
                {
                    return RedirectToAction(
                        nameof(Index), new { id });
                }

                try
                {
                    result =
                        await _payPalService.CaptureOrderAsync(
                            payment.PayPalOrderId!,
                            payment.MaThanhToan);
                }
                catch (HttpRequestException)
                {
                    // Co the PayPal da thu tien nhung
                    // website chua nhan duoc phan hoi

                    result =
                        await _payPalService.GetOrderAsync(
                            payment.PayPalOrderId!);
                }
            }

            // Xac minh ket qua sau Capture
            if (!ValidatePayPalOrder(result, payment))
            {
                throw new InvalidOperationException(
                    "Kết quả PayPal không khớp đơn hàng.");
            }

            if (!TryGetCompletedCapture(
                result,
                payment,
                out string captureId))
            {
                TempData["Error"] =
                    "Giao dịch chưa hoàn tất. " +
                    "Vui lòng kiểm tra lại.";

                return RedirectToAction(
                    nameof(Index), new { id });
            }

            // Cap nhat SQL Server
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            await _context.Entry(payment).ReloadAsync();

            await _context.Entry(
                payment.MaDonHangNavigation)
                .ReloadAsync();

            if (!ValidatePayPalOrder(result, payment) ||
                !TryGetCompletedCapture(
                    result, payment, out captureId))
            {
                throw new InvalidOperationException(
                    "Thông tin thanh toán đã thay đổi.");
            }

            // Kiem tra thanh toan trung
            if (payment.TrangThai == "Đã thanh toán")
            {
                if (payment.MaGiaoDich != captureId)
                {
                    throw new InvalidOperationException(
                        "Mã giao dịch thanh toán không khớp.");
                }

                await transaction.CommitAsync();

                return RedirectToAction(
                    nameof(Index), new { id });
            }

            if (payment.TrangThai == "Đã hoàn tiền")
            {
                throw new InvalidOperationException(
                    "Giao dịch đã được hoàn tiền.");
            }

            bool duplicate =
                await _context.Set<ThanhToan>()
                    .AnyAsync(x =>
                        x.MaGiaoDich == captureId &&
                        x.PhuongThuc == "PayPal" &&
                        x.MaThanhToan != payment.MaThanhToan);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Giao dịch đã được sử dụng.");
            }

            payment.MaGiaoDich = captureId;

            payment.TrangThai = "Đã thanh toán";

            payment.NgayThanhToan = DateTime.Now;

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            // Neu don bi huy trong luc PayPal thu tien
            // can doi soat va hoan tien thu cong
            if (payment.MaDonHangNavigation.MaTrangThai == 6)
            {
                _logger.LogWarning(
                    "Don {OrderId} da huy nhung PayPal da thu tien.",
                    id);

                TempData["Error"] =
                    "PayPal đã thu tiền nhưng đơn hàng đã hủy. " +
                    "Vui lòng liên hệ cửa hàng để xử lý.";
            }
            else
            {
                TempData["Success"] =
                    "Thanh toán PayPal thành công!";
            }

            return RedirectToAction(
                nameof(Index), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Loi Capture PayPal don {OrderId}",
                id);

            TempData["Error"] =
                "Chưa thể xác nhận thanh toán. " +
                "Vui lòng kiểm tra lại giao dịch.";

            return RedirectToAction(
                nameof(Index), new { id });
        }
    }


    // =========================================
    // 7. KHACH HANG HUY THAO TAC PAYPAL
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Cancel(long id)
    {
        var payment = await GetPaymentAsync(id);

        if (payment == null)
        {
            return NotFound();
        }

        if (payment.PhuongThuc != "PayPal")
        {
            return BadRequest();
        }

        if (payment.TrangThai == "Đã thanh toán")
        {
            return RedirectToAction(
                nameof(Index), new { id });
        }

        // Khong huy don hang
        // Khong hoan ton kho
        // Khong xoa PayPal Order ID

        TempData["Error"] =
            "Bạn đã thoát khỏi quá trình thanh toán PayPal.";

        return RedirectToAction(
            nameof(Index), new { id });
    }


    // =========================================
    // 8. ADMIN XAC NHAN DA THU TIEN COD
    // =========================================

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmCOD(long id)
    {
        try
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var payment =
                await _context.Set<ThanhToan>()

                    .Include(x => x.MaDonHangNavigation)

                    .Where(x =>
                        x.MaDonHang == id &&
                        x.PhuongThuc == "COD")

                    .OrderByDescending(x => x.MaThanhToan)

                    .FirstOrDefaultAsync();

            if (payment == null)
            {
                return NotFound();
            }

            var order = payment.MaDonHangNavigation;

            if (payment.TrangThai == "Đã thanh toán")
            {
                TempData["Success"] =
                    "Đơn hàng đã được xác nhận thu tiền.";

                return RedirectToAction(
                    "Details",
                    "DonHang",
                    new { id });
            }

            if (order.MaTrangThai != 4 &&
                order.MaTrangThai != 5)
            {
                TempData["Error"] =
                    "Chỉ xác nhận COD khi đơn đang giao " +
                    "hoặc đã hoàn thành.";

                return RedirectToAction(
                    "Details",
                    "DonHang",
                    new { id });
            }

            if (payment.TrangThai != "Chờ thanh toán")
            {
                return BadRequest(
                    "Trạng thái thanh toán không hợp lệ.");
            }

            if (!order.TongThanhToan.HasValue ||
                order.TongThanhToan.Value != payment.SoTien)
            {
                return BadRequest(
                    "Số tiền thanh toán không khớp.");
            }

            payment.TrangThai = "Đã thanh toán";

            payment.NgayThanhToan = DateTime.Now;

            payment.MaGiaoDich =
                $"COD-{payment.MaThanhToan}";

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            TempData["Success"] =
                "Xác nhận thu tiền COD thành công.";

            return RedirectToAction(
                "Details",
                "DonHang",
                new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Loi xac nhan COD don {OrderId}",
                id);

            TempData["Error"] =
                "Không thể xác nhận thanh toán COD.";

            return RedirectToAction(
                "Details",
                "DonHang",
                new { id });
        }
    }


    // =========================================
    // 9. KIEM TRA DON CO THE THANH TOAN
    // =========================================

    private static bool CanPay(ThanhToan payment)
    {
        var order = payment.MaDonHangNavigation;

        return payment.PhuongThuc == "PayPal"

            && payment.TrangThai == "Chờ thanh toán"

            && order.MaTrangThai != 6

            && payment.SoTien > 0

            && order.TongThanhToan.HasValue

            && order.TongThanhToan.Value
                == payment.SoTien;
    }


    // =========================================
    // 10. DOC CHUOI TU JSON
    // =========================================

    private static string GetString(
        JsonElement element,
        string propertyName)
    {
        if (element.ValueKind == JsonValueKind.Object &&
            element.TryGetProperty(
                propertyName, out var value) &&
            value.ValueKind == JsonValueKind.String)
        {
            return value.GetString() ?? string.Empty;
        }

        return string.Empty;
    }


    // =========================================
    // 11. TIM LINK THANH TOAN PAYPAL
    // =========================================

    private static string? GetApprovalUrl(
        JsonElement paypalOrder)
    {
        if (!paypalOrder.TryGetProperty(
            "links", out var links) ||
            links.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        foreach (var link in links.EnumerateArray())
        {
            string rel = GetString(link, "rel");

            if (rel != "approve" &&
                rel != "payer-action")
            {
                continue;
            }

            string href = GetString(link, "href");

            if (Uri.TryCreate(
                href,
                UriKind.Absolute,
                out var uri) &&
                uri.Scheme == Uri.UriSchemeHttps &&
                (uri.Host == "www.sandbox.paypal.com" ||
                 uri.Host == "sandbox.paypal.com"))
            {
                return uri.AbsoluteUri;
            }
        }

        return null;
    }


    // =========================================
    // 12. KIEM TRA SO TIEN VA LOAI TIEN
    // =========================================

    private static bool ValidateAmount(
        JsonElement amount,
        ThanhToan payment)
    {
        string currency =
            GetString(amount, "currency_code");

        string value =
            GetString(amount, "value");

        if (!decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal amountValue))
        {
            return false;
        }

        return payment.SoTienNgoaiTe.HasValue

            && currency == payment.LoaiTienTe

            && amountValue
                == payment.SoTienNgoaiTe.Value;
    }


    // =========================================
    // 13. KIEM TRA THONG TIN PAYPAL ORDER
    // =========================================

    private static bool ValidatePayPalOrder(
        JsonElement paypalOrder,
        ThanhToan payment)
    {
        if (GetString(paypalOrder, "id")
            != payment.PayPalOrderId)
        {
            return false;
        }

        if (!paypalOrder.TryGetProperty(
            "purchase_units", out var units) ||
            units.ValueKind != JsonValueKind.Array ||
            units.GetArrayLength() != 1)
        {
            return false;
        }

        var unit = units[0];

        string referenceId =
            GetString(unit, "reference_id");

        string customId =
            GetString(unit, "custom_id");

        if (referenceId != payment.MaDonHang.ToString() ||
            customId != payment.MaThanhToan.ToString())
        {
            return false;
        }

        if (!unit.TryGetProperty(
            "amount", out var amount))
        {
            return false;
        }

        return ValidateAmount(amount, payment);
    }


    // =========================================
    // 14. KIEM TRA CAPTURE DA HOAN TAT
    // =========================================

    private static bool TryGetCompletedCapture(
        JsonElement paypalOrder,
        ThanhToan payment,
        out string captureId)
    {
        captureId = string.Empty;

        if (GetString(paypalOrder, "status")
            != "COMPLETED")
        {
            return false;
        }

        if (!paypalOrder.TryGetProperty(
            "purchase_units", out var units) ||
            units.ValueKind != JsonValueKind.Array ||
            units.GetArrayLength() != 1)
        {
            return false;
        }

        var unit = units[0];

        if (!unit.TryGetProperty(
            "payments", out var payments))
        {
            return false;
        }

        if (!payments.TryGetProperty(
            "captures", out var captures) ||
            captures.ValueKind != JsonValueKind.Array ||
            captures.GetArrayLength() != 1)
        {
            return false;
        }

        var capture = captures[0];

        if (GetString(capture, "status")
            != "COMPLETED")
        {
            return false;
        }

        if (!capture.TryGetProperty(
            "amount", out var amount) ||
            !ValidateAmount(amount, payment))
        {
            return false;
        }

        captureId = GetString(capture, "id");

        return !string.IsNullOrWhiteSpace(captureId);
    }
}