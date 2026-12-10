using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyEStory.Services;

namespace MyEStory.ViewComponents;

public class DanhGiaSanPhamViewComponent : ViewComponent
{
    private readonly IDanhGiaService _danhGiaService;

    public DanhGiaSanPhamViewComponent(
        IDanhGiaService danhGiaService)
    {
        _danhGiaService = danhGiaService;
    }

    public async Task<IViewComponentResult> InvokeAsync(
        int maSanPham)
    {
        int? maNguoiDung = null;

        var user = HttpContext.User;

        if (user.Identity?.IsAuthenticated == true &&
            user.IsInRole("KhachHang"))
        {
            var claim = user.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (int.TryParse(claim, out int id) && id > 0)
            {
                maNguoiDung = id;
            }
        }

        var model = await _danhGiaService
            .LayDanhSachAsync(
                maSanPham,
                maNguoiDung
            );

        return View(
            "~/Views/DanhGia/_DanhGiaSanPham.cshtml",
            model
        );
    }
}