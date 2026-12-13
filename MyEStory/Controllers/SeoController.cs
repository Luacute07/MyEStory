using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyEStory.Services;

namespace MyEStory.Controllers;

[Authorize(Roles = "Admin")]
public class SeoController : Controller
{
    private readonly SeoDataService _seoDataService;

    public SeoController(SeoDataService seoDataService)
    {
        _seoDataService = seoDataService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate()
    {
        int soLuong =
            await _seoDataService.GenerateSeoDataAsync();

        TempData["SeoSuccess"] =
            $"Đã cập nhật SEO cho {soLuong} sản phẩm.";

        return RedirectToAction(nameof(Index));
    }
}