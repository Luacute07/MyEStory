using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Helpers;
using MyEStory.Models.Entities;
using System.Net;
using System.Text.RegularExpressions;
using System.Data;

namespace MyEStory.Services;

public class SeoDataService
{
    private readonly ApplicationDbContext _context;

    public SeoDataService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> GenerateSeoDataAsync()
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var sanPhams = await _context.Set<SanPham>()
            .OrderBy(x => x.MaSanPham)
            .ToListAsync();

        int soLuongCapNhat = 0;

        foreach (var sp in sanPhams)
        {
            bool daThayDoi = false;

            // 1. TAO SLUG
            if (string.IsNullOrWhiteSpace(sp.Slug))
            {
                sp.Slug =
                    await SlugHelper.GenerateUniqueSlugAsync(
                        _context,
                        sp.TenSanPham,
                        sp.MaSanPham);

                daThayDoi = true;
            }

            // 2. TAO SEO TITLE
            if (string.IsNullOrWhiteSpace(sp.SeoTitle))
            {
                sp.SeoTitle = LimitText(
                    $"{sp.TenSanPham} | MYEStore", 60);

                daThayDoi = true;
            }

            // 3. TAO SEO DESCRIPTION
            if (string.IsNullOrWhiteSpace(sp.SeoDescription))
            {
                string moTa = CleanText(sp.MoTa);

                if (string.IsNullOrWhiteSpace(moTa))
                {
                    moTa = $"Khám phá {sp.TenSanPham} " +
                           "tại MYEStore. Mua sắm trực tuyến " +
                           "dễ dàng và tiện lợi.";
                }

                sp.SeoDescription = LimitText(moTa, 160);

                daThayDoi = true;
            }

            // 4. LUU DU LIEU
            if (daThayDoi)
            {
                await _context.SaveChangesAsync();

                soLuongCapNhat++;
            }
        }

        await transaction.CommitAsync();

        return soLuongCapNhat;
    }
    public async Task ApplySeoAsync(
    SanPham sanPham,
    string? seoTitle,
    string? seoDescription)
    {
        // 1. CHI TAO SLUG KHI CHUA CO
        if (string.IsNullOrWhiteSpace(sanPham.Slug))
        {
            sanPham.Slug =
                await SlugHelper.GenerateUniqueSlugAsync(
                    _context,
                    sanPham.TenSanPham,
                    sanPham.MaSanPham == 0
                        ? null
                        : sanPham.MaSanPham);
        }

        // 2. TIEU DE SEO
        sanPham.SeoTitle =
            string.IsNullOrWhiteSpace(seoTitle)
            ? LimitText(
                $"{sanPham.TenSanPham} | MYEStore", 60)
            : seoTitle.Trim();

        // 3. MO TA SEO
        if (string.IsNullOrWhiteSpace(seoDescription))
        {
            string moTa = CleanText(sanPham.MoTa);

            if (string.IsNullOrWhiteSpace(moTa))
            {
                moTa = $"Khám phá {sanPham.TenSanPham} " +
                       "tại MYEStore. Mua sắm trực tuyến " +
                       "dễ dàng và tiện lợi.";
            }

            sanPham.SeoDescription =
                LimitText(moTa, 160);
        }
        else
        {
            sanPham.SeoDescription =
                seoDescription.Trim();
        }
    }

    // LOAI BO THE HTML VA KHOANG TRANG THUA
    private static string CleanText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = WebUtility.HtmlDecode(text);

        text = Regex.Replace(text, "<[^>]*>", " ");

        text = Regex.Replace(text, @"\s+", " ");

        return text.Trim();
    }

    // GIOI HAN DO DAI NOI DUNG
    private static string LimitText(string text, int maxLength)
    {
        if (text.Length <= maxLength)
            return text;

        int lastSpace = text.LastIndexOf(' ', maxLength - 3);

        if (lastSpace <= 0)
            lastSpace = maxLength - 3;

        return text[..lastSpace].TrimEnd() + "...";
    }
}