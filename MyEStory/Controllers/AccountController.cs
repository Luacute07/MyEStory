using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly PasswordHasher<NguoiDung> _passwordHasher
            = new PasswordHasher<NguoiDung>();

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. HIỂN THỊ TRANG ĐĂNG KÝ
        // ==========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // ==========================================
        // 2. XỬ LÝ ĐĂNG KÝ
        // ==========================================

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLowerInvariant();

            // Kiểm tra email đã tồn tại
            bool emailExists = await _context.Set<NguoiDung>()
                .AnyAsync(x => x.Email == email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Email này đã được đăng ký.");

                return View(model);
            }

            // Tìm vai trò khách hàng
            var vaiTro = await _context.Set<VaiTro>()
                .FirstOrDefaultAsync(x =>
                    x.TenVaiTro == "KhachHang"
                    && x.TrangThai == true);

            if (vaiTro == null)
            {
                ModelState.AddModelError(
                    "",
                    "Không tìm thấy vai trò khách hàng.");

                return View(model);
            }

            // Tạo tài khoản mới
            var nguoiDung = new NguoiDung
            {
                HoTen = model.HoTen.Trim(),
                Email = email,
                MaVaiTro = vaiTro.MaVaiTro,
                TrangThai = true,
                NgayTao = DateTime.Now
            };

            // Băm mật khẩu trước khi lưu
            nguoiDung.MatKhau =
                _passwordHasher.HashPassword(
                    nguoiDung,
                    model.MatKhau);

            _context.Set<NguoiDung>().Add(nguoiDung);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx
                    && (sqlEx.Number == 2601
                        || sqlEx.Number == 2627))
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Email này đã được đăng ký.");

                return View(model);
            }

            TempData["Success"] =
                "Đăng ký thành công! Vui lòng đăng nhập.";

            return RedirectToAction(nameof(Login));
        }

        // ==========================================
        // 3. HIỂN THỊ TRANG ĐĂNG NHẬP
        // ==========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            // Kiểm tra người dùng đã đăng nhập chưa
            if (User.Identity?.IsAuthenticated == true)
            {
                if (!string.IsNullOrEmpty(returnUrl)
                    && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                // Admin chuyển đến trang quản trị
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }

                // Khách hàng chuyển đến trang chủ
                return RedirectToAction("Index", "Home");
            }

            // Chưa đăng nhập thì hiển thị form
            var model = new LoginViewModel
            {
                ReturnUrl = returnUrl
            };

            return View(model);
        }

        // ==========================================
        // 4. XỬ LÝ ĐĂNG NHẬP
        // ==========================================

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLowerInvariant();

            // Tìm tài khoản và vai trò
            var nguoiDung = await _context.Set<NguoiDung>()
                .Include(x => x.MaVaiTroNavigation)
                .FirstOrDefaultAsync(x => x.Email == email);

            // Kiểm tra tài khoản tồn tại
            if (nguoiDung == null)
            {
                ModelState.AddModelError(
                    "",
                    "Email hoặc mật khẩu không chính xác.");

                return View(model);
            }

            // Kiểm tra mật khẩu
            var ketQua = _passwordHasher.VerifyHashedPassword(
                nguoiDung,
                nguoiDung.MatKhau,
                model.MatKhau);

            if (ketQua == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "",
                    "Email hoặc mật khẩu không chính xác.");

                return View(model);
            }

            // Kiểm tra trạng thái tài khoản
            if (!nguoiDung.TrangThai)
            {
                ModelState.AddModelError(
                    "",
                    "Tài khoản của bạn đã bị khóa.");

                return View(model);
            }

            // Kiểm tra trạng thái vai trò
            if (nguoiDung.MaVaiTroNavigation == null
                || !nguoiDung.MaVaiTroNavigation.TrangThai)
            {
                ModelState.AddModelError(
                    "",
                    "Vai trò tài khoản không hợp lệ.");

                return View(model);
            }

            // Cập nhật mật khẩu nếu cần băm lại
            if (ketQua ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                nguoiDung.MatKhau =
                    _passwordHasher.HashPassword(
                        nguoiDung,
                        model.MatKhau);

                await _context.SaveChangesAsync();
            }

            // Lấy tên vai trò
            string tenVaiTro =
                nguoiDung.MaVaiTroNavigation.TenVaiTro;

            // ==========================================
            // TẠO THÔNG TIN XÁC THỰC
            // ==========================================

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    nguoiDung.MaNguoiDung.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    nguoiDung.HoTen),

                new Claim(
                    ClaimTypes.Email,
                    nguoiDung.Email),

                new Claim(
                    ClaimTypes.Role,
                    tenVaiTro)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Đăng nhập bằng Cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // ==========================================
            // CHUYỂN HƯỚNG SAU KHI ĐĂNG NHẬP
            // ==========================================

            // Quay lại trang được yêu cầu trước đó
            if (!string.IsNullOrEmpty(model.ReturnUrl)
                && Url.IsLocalUrl(model.ReturnUrl))
            {
                return LocalRedirect(model.ReturnUrl);
            }

            // Nếu là Admin thì vào trang quản trị
            if (tenVaiTro == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            // Nếu là khách hàng thì vào trang bán hàng
            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // 5. ĐĂNG XUẤT
        // ==========================================

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            // Xóa dữ liệu Session
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // 6. KHÔNG CÓ QUYỀN TRUY CẬP
        // ==========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}