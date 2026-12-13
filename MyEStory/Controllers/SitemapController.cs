using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using System.Xml.Linq;

namespace MyEStory.Controllers
{
    [AllowAnonymous]
    public class SitemapController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const string WebsiteUrl =
            "https://myestory-production.up.railway.app";

        public SitemapController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================
        // TAO SITEMAP TU DONG
        // =====================================

        [HttpGet("/sitemap.xml")]
        public async Task<IActionResult> Index()
        {
            // 1. Khai bao namespace XML

            XNamespace ns =
                "http://www.sitemaps.org/schemas/sitemap/0.9";

            // 2. Tao danh sach URL

            var urls = new List<XElement>();

            // 3. Them trang chu

            urls.Add(
                new XElement(ns + "url",
                    new XElement(
                        ns + "loc",
                        WebsiteUrl + "/")
                )
            );

            // 4. Them trang cua hang

            urls.Add(
                new XElement(ns + "url",
                    new XElement(
                        ns + "loc",
                        WebsiteUrl + "/CuaHang")
                )
            );

            // 5. Lay san pham dang kinh doanh

            var products = await _context.Set<SanPham>()
                .AsNoTracking()
                .Where(x =>
                    x.TrangThai &&
                    x.MaDanhMucNavigation.TrangThai &&
                    x.Slug != null &&
                    x.Slug != "")
                .OrderBy(x => x.MaSanPham)
                .Select(x => new
                {
                    x.Slug
                })
                .ToListAsync();

            // 6. Tao URL cho tung san pham

            foreach (var product in products)
            {
                if (string.IsNullOrWhiteSpace(product.Slug))
                {
                    continue;
                }

                var productPath = Url.RouteUrl(
                    "ChiTietSanPhamSeo",
                    new { slug = product.Slug });

                if (string.IsNullOrWhiteSpace(productPath))
                {
                    continue;
                }

                var productUrl =
                    WebsiteUrl + productPath;

                urls.Add(
                    new XElement(ns + "url",
                        new XElement(
                            ns + "loc",
                            productUrl)
                    )
                );
            }

            // 7. Tao tai lieu XML

            var sitemap = new XDocument(
                new XDeclaration(
                    "1.0",
                    "utf-8",
                    null),

                new XElement(
                    ns + "urlset",
                    urls)
            );

            // 8. Tra ve Sitemap XML

            return Content(
                sitemap.ToString(),
                "application/xml; charset=utf-8");
        }
    }
}