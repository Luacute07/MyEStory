using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Services;
using System.Globalization;
using System.Security.Claims;

namespace MyEStory.Controllers
{
    [Route("VnPay")]
    public class VnPayController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IVnPayService _vnPayService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<VnPayController> _logger;

        public VnPayController(
            ApplicationDbContext context,
            IVnPayService vnPayService,
            IConfiguration configuration,
            ILogger<VnPayController> logger)
        {
            _context = context;
            _vnPayService = vnPayService;
            _configuration = configuration;
            _logger = logger;
        }

        // =========================================
        // 1. RETURN URL
        // =========================================

        [Authorize(Roles = "KhachHang")]
        [HttpGet("Return")]
        public async Task<IActionResult> Return()
        {
            ViewBag.Success = false;
            ViewBag.Pending = false;

            // Kiem tra chu ky
            if (!_vnPayService.ValidateSignature(Request.Query))
            {
                ViewBag.Message =
                    "Chữ ký giao dịch không hợp lệ.";

                return View("Result");
            }

            // Kiem tra ma website
            if (Request.Query["vnp_TmnCode"].ToString()
                != _configuration["VnPay:TmnCode"])
            {
                ViewBag.Message =
                    "Mã website không hợp lệ.";

                return View("Result");
            }

            // Lay ma thanh toan
            if (!long.TryParse(
                Request.Query["vnp_TxnRef"].ToString(),
                out long maThanhToan))
            {
                ViewBag.Message =
                    "Mã thanh toán không hợp lệ.";

                return View("Result");
            }

            // Lay ma khach hang dang nhap
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int maNguoiDung))
            {
                return Forbid();
            }

            // Chi cho phep xem giao dich cua chinh minh
            var thanhToan = await _context.Set<ThanhToan>()
                .AsNoTracking()
                .Include(x => x.MaDonHangNavigation)
                .FirstOrDefaultAsync(x =>
                    x.MaThanhToan == maThanhToan &&
                    x.PhuongThuc == "VNPay" &&
                    x.MaDonHangNavigation.MaNguoiDung
                        == maNguoiDung);

            if (thanhToan == null)
            {
                return NotFound();
            }

            // Kiem tra so tien
            if (!decimal.TryParse(
                Request.Query["vnp_Amount"].ToString(),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out decimal amount)
                || amount != thanhToan.SoTien * 100)
            {
                ViewBag.Message =
                    "Số tiền giao dịch không hợp lệ.";

                return View("Result");
            }

            ViewBag.MaDonHang = thanhToan.MaDonHang;
            ViewBag.SoTien = thanhToan.SoTien;
            ViewBag.MaGiaoDich = thanhToan.MaGiaoDich;

            // Chi tin trang thai da duoc IPN cap nhat
            if (thanhToan.TrangThai == "Đã thanh toán")
            {
                ViewBag.Success = true;

                ViewBag.Message =
                    "Thanh toán VNPay thành công!";
            }
            else if (thanhToan.TrangThai == "Thất bại")
            {
                ViewBag.Message =
                    "Giao dịch thanh toán không thành công.";
            }
            else if (thanhToan.TrangThai == "Chờ thanh toán")
            {
                ViewBag.Pending = true;

                ViewBag.Message =
                    "Đang chờ VNPay xác nhận giao dịch. "
                    + "Vui lòng kiểm tra lại đơn hàng.";
            }
            else
            {
                ViewBag.Message =
                    $"Trạng thái: {thanhToan.TrangThai}";
            }

            return View("Result");
        }
        // =========================================
        // 0. KHOI TAO THANH TOAN VNPAY
        // =========================================

        [Authorize(Roles = "KhachHang")]
        [HttpGet("Index/{id:long}")]
        public async Task<IActionResult> Index(long id)
        {
            // Lay ma khach hang dang nhap
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int maNguoiDung))
            {
                return Forbid();
            }

            // Tim giao dich VNPay cua khach hang
            var thanhToan = await _context.Set<ThanhToan>()
                .AsNoTracking()
                .Include(x => x.MaDonHangNavigation)
                .FirstOrDefaultAsync(x =>
                    x.MaDonHang == id &&
                    x.PhuongThuc == "VNPay" &&
                    x.MaDonHangNavigation.MaNguoiDung == maNguoiDung);

            if (thanhToan == null)
            {
                return NotFound();
            }

            // Khong thanh toan lai don da thanh toan
            if (thanhToan.TrangThai == "Đã thanh toán")
            {
                return RedirectToAction("Success", "Checkout",
                    new { id });
            }

            // Chi cho phep giao dich dang cho thanh toan
            if (thanhToan.TrangThai != "Chờ thanh toán" ||
                thanhToan.MaDonHangNavigation.MaTrangThai == 6 ||
                thanhToan.SoTien <= 0)
            {
                return BadRequest(
                    "Giao dịch không đủ điều kiện thanh toán.");
            }

            // Lay dia chi IP
            string ipAddress =
                HttpContext.Connection.RemoteIpAddress?
                    .MapToIPv4().ToString() ?? "127.0.0.1";

            // Tao URL thanh toan VNPay
            string paymentUrl = _vnPayService.CreatePaymentUrl(
                thanhToan.MaThanhToan,
                thanhToan.SoTien,
                ipAddress);

            // Chuyen sang cong thanh toan VNPay
            return Redirect(paymentUrl);
        }
        // =========================================
        // 2. IPN - NHAN KET QUA TU VNPAY
        // =========================================

        [AllowAnonymous]
        [HttpGet("Ipn")]
        public async Task<IActionResult> Ipn()
        {
            try
            {
                // Kiem tra chu ky
                if (!_vnPayService.ValidateSignature(
                    Request.Query))
                {
                    return IpnResult(
                        "97", "Invalid signature");
                }

                // Kiem tra ma website
                if (Request.Query["vnp_TmnCode"].ToString()
                    != _configuration["VnPay:TmnCode"])
                {
                    return IpnResult(
                        "97", "Invalid merchant");
                }

                // Kiem tra ma thanh toan
                if (!long.TryParse(
                    Request.Query["vnp_TxnRef"].ToString(),
                    out long maThanhToan))
                {
                    return IpnResult(
                        "01", "Order not found");
                }

                var thanhToan = await _context.Set<ThanhToan>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.MaThanhToan == maThanhToan &&
                        x.PhuongThuc == "VNPay");

                if (thanhToan == null)
                {
                    return IpnResult(
                        "01", "Order not found");
                }

                // Kiem tra so tien
                if (!decimal.TryParse(
                    Request.Query["vnp_Amount"].ToString(),
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out decimal amount)
                    || amount <= 0
                    || amount != thanhToan.SoTien * 100)
                {
                    return IpnResult(
                        "04", "Invalid amount");
                }

                // Ngan xu ly giao dich nhieu lan
                if (thanhToan.TrangThai != "Chờ thanh toán")
                {
                    return IpnResult(
                        "02", "Order already confirmed");
                }

                string responseCode =
                    Request.Query["vnp_ResponseCode"]
                        .ToString();

                string transactionStatus =
                    Request.Query["vnp_TransactionStatus"]
                        .ToString();

                string transactionNo =
                    Request.Query["vnp_TransactionNo"]
                        .ToString();

                if (string.IsNullOrWhiteSpace(responseCode)
                    || string.IsNullOrWhiteSpace(
                        transactionStatus))
                {
                    return IpnResult(
                        "99", "Invalid transaction data");
                }

                // Ca hai ma phai bang 00
                bool success =
                    responseCode == "00" &&
                    transactionStatus == "00";

                if (success &&
                    (string.IsNullOrWhiteSpace(transactionNo)
                     || transactionNo == "0"
                     || transactionNo.Length > 255))
                {
                    return IpnResult(
                        "99", "Invalid transaction number");
                }

                string trangThaiMoi = success
                    ? "Đã thanh toán"
                    : "Thất bại";

                string? maGiaoDich = success
                    ? transactionNo
                    : null;

                DateTime? ngayThanhToan = success
                    ? DateTime.UtcNow.AddHours(7)
                    : null;

                // Cap nhat co dieu kien de tranh IPN trung
                int affectedRows =
                    await _context.Set<ThanhToan>()
                    .Where(x =>
                        x.MaThanhToan == maThanhToan &&
                        x.PhuongThuc == "VNPay" &&
                        x.TrangThai == "Chờ thanh toán" &&
                        x.SoTien == thanhToan.SoTien)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(
                            x => x.TrangThai,
                            trangThaiMoi)
                        .SetProperty(
                            x => x.MaGiaoDich,
                            maGiaoDich)
                        .SetProperty(
                            x => x.NgayThanhToan,
                            ngayThanhToan));

                if (affectedRows == 0)
                {
                    return IpnResult(
                        "02", "Order already confirmed");
                }

                // Da tiep nhan va xu ly IPN thanh cong
                return IpnResult(
                    "00", "Confirm Success");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, "Lỗi xử lý VNPay IPN");

                return IpnResult(
                    "99", "Unknown error");
            }
        }

        // =========================================
        // 3. DINH DANG PHAN HOI IPN
        // =========================================

        private IActionResult IpnResult(
            string code,
            string message)
        {
            return Json(new
            {
                RspCode = code,
                Message = message
            });
        }
    }
}