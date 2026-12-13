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
    private const int MaxTitleLength = 60;

    private const int MaxDescriptionLength = 160;

    private const string BrandSuffix = " | MYEStore";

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
                sp.SeoTitle =
                    GenerateSeoTitle(sp.TenSanPham);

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
                sp.SeoDescription =
                LimitText(moTa, MaxDescriptionLength); sp.SeoDescription = LimitText(moTa, 160);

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
            ? GenerateSeoTitle(sanPham.TenSanPham)
            : LimitText(
                CleanText(seoTitle),
                MaxTitleLength);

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
                LimitText(moTa, MaxDescriptionLength);
        }
        else
        {
            sanPham.SeoDescription =
                LimitText(
                    CleanText(seoDescription),
                    MaxDescriptionLength);
        }
    }
    // TAO TIEU DE SEO TU DONG
    private static string GenerateSeoTitle(
        string tenSanPham)
    {
        string ten = CleanText(tenSanPham);

        if (string.IsNullOrWhiteSpace(ten))
            ten = "Sản phẩm";

        int maxNameLength =
            MaxTitleLength - BrandSuffix.Length;

        return LimitText(ten, maxNameLength)
            + BrandSuffix;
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
    private static string LimitText(
        string text,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = text.Trim();

        if (maxLength <= 0)
            return string.Empty;

        if (text.Length <= maxLength)
            return text;

        if (maxLength <= 3)
            return text[..maxLength];

        int cutLength = maxLength - 3;

        int lastSpace =
            text.LastIndexOf(' ', cutLength);

        if (lastSpace <= 0)
            lastSpace = cutLength;

        return text[..lastSpace].TrimEnd() + "...";
    }
}