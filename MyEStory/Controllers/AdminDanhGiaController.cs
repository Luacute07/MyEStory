using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyEStory.Services;

namespace MyEStory.Controllers
{
    [Authorize(Roles = "Admin")]

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]

    public class AdminDanhGiaController : Controller
    {
        private readonly IAdminDanhGiaService _service;

        private readonly ILogger<AdminDanhGiaController>
            _logger;

        private const int PAGE_SIZE = 10;

        public AdminDanhGiaController(
            IAdminDanhGiaService service,
            ILogger<AdminDanhGiaController> logger)
        {
            _service = service;

            _logger = logger;
        }


        // ==========================================
        // 1. DANH SACH DANH GIA
        // ==========================================

        [HttpGet]

        public async Task<IActionResult> Index(
            string? keyword,
            int? soSao,
            bool? trangThai,
            DateTime? tuNgay,
            DateTime? denNgay,
            string sapXep = "moi-nhat",
            int page = 1)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Thông tin bộ lọc không hợp lệ.";

                return RedirectToAction(nameof(Index));
            }

            keyword = keyword?.Trim();

            if (keyword != null && keyword.Length > 100)
            {
                keyword = keyword.Substring(0, 100);
            }

            page = Math.Max(1, page);

            if (soSao.HasValue &&
                (soSao.Value < 1 || soSao.Value > 5))
            {
                soSao = null;
            }

            var model =
                await _service.LayDanhSachAsync(

                    keyword,

                    soSao,

                    trangThai,

                    tuNgay,

                    denNgay,

                    sapXep,

                    page,

                    PAGE_SIZE
                );

            return View(model);
        }


        // ==========================================
        // 2. CHI TIET DANH GIA
        // ==========================================

        [HttpGet]

        public async Task<IActionResult> Details(long id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var model =
                await _service.LayChiTietAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }


        // ==========================================
        // 3. AN HOAC HIEN DANH GIA - AJAX
        // ==========================================

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> CapNhatTrangThai(
            long maDanhGia,
            bool? trangThai)
        {
            if (!ModelState.IsValid ||
                maDanhGia <= 0 ||
                !trangThai.HasValue)
            {
                return BadRequest(new
                {
                    success = false,

                    message =
                        "Thông tin đánh giá không hợp lệ."
                });
            }

            try
            {
                var result =
                    await _service.CapNhatTrangThaiAsync(

                        maDanhGia,

                        trangThai.Value
                    );

                if (!result.Success)
                {
                    return BadRequest(new
                    {
                        success = false,

                        message = result.Message
                    });
                }

                return Json(new
                {
                    success = true,

                    message = result.Message,

                    maDanhGia = result.MaDanhGia,

                    maSanPham = result.MaSanPham,

                    trangThai = result.TrangThai,

                    tenTrangThai = result.TenTrangThai
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(

                    ex,

                    "Lỗi cập nhật trạng thái đánh giá {MaDanhGia}",

                    maDanhGia
                );

                return StatusCode(500, new
                {
                    success = false,

                    message =
                        "Có lỗi xảy ra khi cập nhật đánh giá."
                });
            }
        }
    }
}