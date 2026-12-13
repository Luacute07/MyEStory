using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using MyEStory.Data;
using MyEStory.Models.Entities;
using System.Security.Claims;
using MyEStory.Services;
using MyEStory.Models.Settings;
var builder = WebApplication.CreateBuilder(args);


// ==========================================
// 1. ĐĂNG KÝ MVC
// ==========================================

builder.Services.AddControllersWithViews();
// DANG KY SERVICE QUAN LY DON HANG

builder.Services.AddScoped<
    IDonHangService,
    DonHangService>();

// ==========================================
// 2. KẾT NỐI SQL SERVER
// ==========================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")
    ));

// ==========================================
// 3. ĐĂNG KÝ COOKIE AUTHENTICATION
// ==========================================

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)

    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";

        options.LogoutPath = "/Account/Logout";

        options.AccessDeniedPath = "/Account/AccessDenied";

        options.Cookie.Name = "MyEStory.Auth";

        options.Cookie.HttpOnly = true;

        options.ExpireTimeSpan = TimeSpan.FromDays(7);

        options.SlidingExpiration = true;

        // ==========================================
        // KIỂM TRA TRẠNG THÁI TÀI KHOẢN
        // ==========================================

        options.Events.OnValidatePrincipal = async context =>
        {
            // Lấy mã người dùng từ Cookie

            var userId = context.Principal?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Kiểm tra mã người dùng

            if (!int.TryParse(userId, out int maNguoiDung))
            {
                context.RejectPrincipal();

                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults
                        .AuthenticationScheme);

                return;
            }

            // Lấy DbContext

            var db = context.HttpContext.RequestServices
                .GetRequiredService<ApplicationDbContext>();

            // Truy vấn thông tin tài khoản

            var nguoiDung = await db.Set<NguoiDung>()

                .AsNoTracking()

                .Where(x =>
                    x.MaNguoiDung == maNguoiDung)

                .Select(x => new
                {
                    x.TrangThai,

                    x.HoTen,

                    x.Email,

                    TenVaiTro =
                        x.MaVaiTroNavigation.TenVaiTro,

                    TrangThaiVaiTro =
                        x.MaVaiTroNavigation.TrangThai
                })

                .FirstOrDefaultAsync();

            // ==========================================
            // KIỂM TRA TÀI KHOẢN VÀ VAI TRÒ
            // ==========================================

            if (nguoiDung == null

                || !nguoiDung.TrangThai

                || !nguoiDung.TrangThaiVaiTro

                || context.Principal?
                    .FindFirst(ClaimTypes.Role)?.Value
                    != nguoiDung.TenVaiTro)
            {
                // Hủy xác thực

                context.RejectPrincipal();

                // Xóa Cookie đăng nhập

                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults
                        .AuthenticationScheme);

                // Xóa Session

                context.HttpContext.Session.Clear();

                return;
            }

            // ==========================================
            // ĐỒNG BỘ THÔNG TIN NGƯỜI DÙNG
            // ==========================================

            var hoTenCu = context.Principal?
                .FindFirst(ClaimTypes.Name)?.Value;

            var emailCu = context.Principal?
                .FindFirst(ClaimTypes.Email)?.Value;

            // Nếu thông tin đã thay đổi

            if (hoTenCu != nguoiDung.HoTen
                || emailCu != nguoiDung.Email)
            {
                var claims = new List<Claim>
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        maNguoiDung.ToString()),

                    new Claim(
                        ClaimTypes.Name,
                        nguoiDung.HoTen),

                    new Claim(
                        ClaimTypes.Email,
                        nguoiDung.Email),

                    new Claim(
                        ClaimTypes.Role,
                        nguoiDung.TenVaiTro)
                };

                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults
                        .AuthenticationScheme);

                var principal = new ClaimsPrincipal(
                    identity);

                // Cập nhật thông tin xác thực

                context.ReplacePrincipal(principal);

                // Tạo lại Cookie

                context.ShouldRenew = true;
            }
        };
    });

// ==========================================
// 4. ĐĂNG KÝ PHÂN QUYỀN
// ==========================================

builder.Services.AddAuthorization();

// ==========================================
// 5. ĐĂNG KÝ SESSION
// ==========================================

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;
});


// ==========================================
// 6. HỖ TRỢ TRUY CẬP HTTPCONTEXT
// ==========================================

builder.Services.AddHttpContextAccessor();
// DANG KY DICH VU GIO HANG

builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<ICheckoutService, CheckoutService>();
// SEO SERVICE
builder.Services.AddScoped<SeoDataService>();
// ==========================================
// CAU HINH PAYPAL SANDBOX
// ==========================================

builder.Services.Configure<PayPalSettings>(
    builder.Configuration.GetSection("PayPal"));

builder.Services.AddHttpClient<
    IPayPalService,
    PayPalService>((serviceProvider, client) =>
    {
        client.BaseAddress = new Uri(
            "https://api-m.sandbox.paypal.com/");

        client.Timeout = TimeSpan.FromSeconds(60);
    });
// ==========================================
// DANG KY SERVICE LICH SU DON HANG
// ==========================================

builder.Services.AddScoped<
    ILichSuDonHangService,
    LichSuDonHangService>();
// SAN PHAM YEU THICH
builder.Services.AddScoped<IYeuThichService, YeuThichService>();
// ==========================================
// PHAN 27 - DANG KY SERVICE DANH GIA
// ==========================================

builder.Services.AddScoped<
    IDanhGiaService,
    DanhGiaService>();
// QUAN LY DANH GIA - ADMIN

builder.Services.AddScoped<
    IAdminDanhGiaService,
    AdminDanhGiaService
>();
builder.Services.AddScoped<IVnPayService, VnPayService>();


var app = builder.Build();
// ==========================================
// 7. KIỂM TRA KẾT NỐI DATABASE
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    if (db.Database.CanConnect())
    {
        Console.WriteLine(
            "KET NOI DATABASE THANH CONG!");
    }
    else
    {
        Console.WriteLine(
            "KET NOI DATABASE THAT BAI!");
    }
}

// ==========================================
// 8. XỬ LÝ LỖI
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.UseRouting();

// ==========================================
// 9. KÍCH HOẠT SESSION
// ==========================================

app.UseSession();

// ==========================================
// 10. XÁC THỰC VÀ PHÂN QUYỀN
// ==========================================

app.UseAuthentication();

app.UseAuthorization();

// ==========================================
// 11. ĐỊNH TUYẾN MẶC ĐỊNH
// ==========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();