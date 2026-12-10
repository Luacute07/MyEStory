using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyEStory.Services;

namespace MyEStory.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;


        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }


        // =====================================
        // 1. TRANG GIO HANG
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model =
                await _cartService.GetCartAsync();

            return View(model);
        }


        // =====================================
        // 2. THEM SAN PHAM
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            int maSanPham,
            int soLuong = 1,
            bool muaNgay = false)
        {
            var result =
                await _cartService.AddAsync(
                    maSanPham,
                    soLuong
                );

            var count =
                await _cartService.GetCountAsync();

            return Json(new
            {
                success = result.Success,

                message = result.Message,

                cartCount = count,

                redirectUrl =
                    result.Success && muaNgay
                        ? Url.Action("Index", "Cart")
                        : null
            });
        }


        // =====================================
        // 3. CAP NHAT SO LUONG
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
            int maSanPham,
            int soLuong)
        {
            var result =
                await _cartService.UpdateAsync(
                    maSanPham,
                    soLuong
                );

            TempData[
                result.Success ? "Success" : "Error"
            ] = result.Message;

            return RedirectToAction(nameof(Index));
        }


        // =====================================
        // 4. XOA MOT SAN PHAM
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(
            int maSanPham)
        {
            await _cartService.RemoveAsync(maSanPham);

            TempData["Success"] =
                "Đã xóa sản phẩm khỏi giỏ hàng.";

            return RedirectToAction(nameof(Index));
        }


        // =====================================
        // 5. XOA TOAN BO
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearAsync();

            TempData["Success"] =
                "Đã xóa toàn bộ giỏ hàng.";

            return RedirectToAction(nameof(Index));
        }


        // =====================================
        // 6. CHON SAN PHAM
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Select(
            int maSanPham,
            bool duocChon)
        {
            await _cartService.SelectAsync(
                maSanPham,
                duocChon
            );

            return RedirectToAction(nameof(Index));
        }


        // =====================================
        // 7. CHON TAT CA
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SelectAll(
            bool duocChon)
        {
            await _cartService.SelectAllAsync(
                duocChon
            );

            return RedirectToAction(nameof(Index));
        }


        // =====================================
        // 8. DEM SO LUONG GIO HANG
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Count()
        {
            var count =
                await _cartService.GetCountAsync();

            return Json(new
            {
                cartCount = count
            });
        }


        // =====================================
        // 9. CHUAN BI DAT HANG
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout()
        {
            var cart = await _cartService.GetCartAsync();

            if (!cart.CoTheDatHang)
            {
                TempData["Error"] =
                    "Vui lòng chọn sản phẩm hợp lệ " +
                    "trước khi đặt hàng.";

                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(
                "Index",
                "Checkout");
        }
    }
}