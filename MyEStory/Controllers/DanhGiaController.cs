using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyEStory.Models.ViewModels;
using MyEStory.Services;

namespace MyEStory.Controllers;

[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public class DanhGiaController : Controller
{
    private readonly IDanhGiaService _danhGiaService;

    private readonly ILogger<DanhGiaController> _logger;

    public DanhGiaController(
        IDanhGiaService danhGiaService,
        ILogger<DanhGiaController> logger)
    {
        _danhGiaService = danhGiaService;
        _logger = logger;
    }


    // ==========================================
    // 1. LAY MA NGUOI DUNG DANG DANG NHAP
    // ==========================================

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (int.TryParse(claim, out int id) && id > 0)
        {
            return id;
        }

        return null;
    }


    // ==========================================
    // 2. LAY DANH SACH DANH GIA
    // ==========================================

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> DanhSach(
        int maSanPham,
        int? locSoSao,
        string sapXep = "moi-nhat",
        int page = 1)
    {
        if (maSanPham <= 0)
            return BadRequest();

        int? maNguoiDung = User.IsInRole("KhachHang")
            ? GetUserId()
            : null;

        var model = await _danhGiaService
            .LayDanhSachAsync(
                maSanPham,
                maNguoiDung,
                locSoSao,
                sapXep,
                page,
                5
            );

        if (string.IsNullOrEmpty(model.TenSanPham))
            return NotFound();

        return PartialView(
            "~/Views/DanhGia/_DanhGiaSanPham.cshtml",
            model
        );
    }


    // ==========================================
    // 3. LAY THONG KE DANH GIA
    // ==========================================

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> ThongKe(
        int maSanPham)
    {
        if (maSanPham <= 0)
            return BadRequest();

        var model = await _danhGiaService
            .LayThongKeAsync(maSanPham);

        return Json(new
        {
            success = true,
            maSanPham = model.MaSanPham,
            diemTrungBinh = model.DiemTrungBinh,
            tongDanhGia = model.TongDanhGia,
            tong5Sao = model.Tong5Sao,
            tong4Sao = model.Tong4Sao,
            tong3Sao = model.Tong3Sao,
            tong2Sao = model.Tong2Sao,
            tong1Sao = model.Tong1Sao
        });
    }


    // ==========================================
    // 4. KIEM TRA QUYEN DANH GIA
    // ==========================================

    [Authorize(Roles = "KhachHang")]
    [HttpGet]
    public async Task<IActionResult> KiemTra(
        int maSanPham)
    {
        var maNguoiDung = GetUserId();

        if (!maNguoiDung.HasValue)
            return Unauthorized();

        if (maSanPham <= 0)
            return BadRequest();

        var model = await _danhGiaService
            .LayDanhSachAsync(
                maSanPham,
                maNguoiDung.Value
            );

        return Json(new
        {
            success = true,
            daMuaHang = model.DaMuaHang,
            daDanhGia = model.DaDanhGia,
            coTheDanhGia = model.CoTheDanhGia,
            message = model.ThongBao
        });
    }


    // ==========================================
    // 5. THEM DANH GIA
    // ==========================================

    [Authorize(Roles = "KhachHang")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Them(
        [FromBody] DanhGiaRequestViewModel? model)
    {
        var maNguoiDung = GetUserId();

        if (!maNguoiDung.HasValue)
            return Unauthorized();

        if (model == null || !ModelState.IsValid)
            return LoiDuLieu();

        try
        {
            var ketQua = await _danhGiaService
                .ThemAsync(
                    maNguoiDung.Value,
                    model
                );

            return TraKetQua(ketQua);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Loi them danh gia san pham {MaSanPham}",
                model.MaSanPham
            );

            return LoiHeThong();
        }
    }


    // ==========================================
    // 6. CAP NHAT DANH GIA
    // ==========================================

    [Authorize(Roles = "KhachHang")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhat(
        [FromBody] DanhGiaRequestViewModel? model)
    {
        var maNguoiDung = GetUserId();

        if (!maNguoiDung.HasValue)
            return Unauthorized();

        if (model == null || !ModelState.IsValid)
            return LoiDuLieu();

        try
        {
            var ketQua = await _danhGiaService
                .CapNhatAsync(
                    maNguoiDung.Value,
                    model
                );

            return TraKetQua(ketQua);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Loi cap nhat danh gia {MaSanPham}",
                model.MaSanPham
            );

            return LoiHeThong();
        }
    }


    // ==========================================
    // 7. XOA DANH GIA
    // ==========================================

    [Authorize(Roles = "KhachHang")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(
        int maSanPham)
    {
        var maNguoiDung = GetUserId();

        if (!maNguoiDung.HasValue)
            return Unauthorized();

        if (maSanPham <= 0 || !ModelState.IsValid)
            return LoiDuLieu();

        try
        {
            var ketQua = await _danhGiaService
                .XoaAsync(
                    maNguoiDung.Value,
                    maSanPham
                );

            return TraKetQua(ketQua);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Loi xoa danh gia {MaSanPham}",
                maSanPham
            );

            return LoiHeThong();
        }
    }


    // ==========================================
    // 8. ADMIN AN / HIEN THI DANH GIA
    // ==========================================

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhatTrangThai(
        long maDanhGia,
        bool? trangThai)
    {
        if (maDanhGia <= 0 ||
            !trangThai.HasValue ||
            !ModelState.IsValid)
        {
            return LoiDuLieu();
        }

        try
        {
            var ketQua = await _danhGiaService
                .CapNhatTrangThaiAsync(
                    maDanhGia,
                    trangThai.Value
                );

            return TraKetQua(ketQua);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Loi cap nhat trang thai danh gia {Id}",
                maDanhGia
            );

            return LoiHeThong();
        }
    }


    // ==========================================
    // 9. TRA KET QUA AJAX
    // ==========================================

    private IActionResult TraKetQua(
        DanhGiaResultViewModel ketQua)
    {
        if (!ketQua.Success)
        {
            return BadRequest(new
            {
                success = false,
                message = ketQua.Message
            });
        }

        return Json(new
        {
            success = true,
            message = ketQua.Message,
            maDanhGia = ketQua.MaDanhGia,
            maSanPham = ketQua.MaSanPham,
            diemTrungBinh = ketQua.DiemTrungBinh,
            tongDanhGia = ketQua.TongDanhGia,
            daDanhGia = ketQua.DaDanhGia,
            coTheDanhGia = ketQua.CoTheDanhGia
        });
    }


    // ==========================================
    // 10. XU LY LOI
    // ==========================================

    private IActionResult LoiDuLieu()
    {
        var message = ModelState.Values
            .SelectMany(x => x.Errors)
            .Select(x => x.ErrorMessage)
            .FirstOrDefault(x =>
                !string.IsNullOrWhiteSpace(x));

        return BadRequest(new
        {
            success = false,
            message = message ?? "Dữ liệu không hợp lệ."
        });
    }

    private IActionResult LoiHeThong()
    {
        return StatusCode(500, new
        {
            success = false,
            message = "Có lỗi xảy ra. Vui lòng thử lại."
        });
    }
}