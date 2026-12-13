using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;

namespace MyEStory.Helpers;

public static class SlugHelper

{
    private const int MaxSlugLength = 45;
    // 1. CHUYEN TEN SAN PHAM THANH SLUG
    public static string GenerateSlug(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "san-pham";

        text = text.Trim().ToLowerInvariant();

        // Xu ly chu d tieng Viet
        text = text.Replace("đ", "d");

        // Tach dau tieng Viet
        var normalized = text.Normalize(
            NormalizationForm.FormD);

        var builder = new StringBuilder();

        foreach (char character in normalized)
        {
            var category =
                CharUnicodeInfo.GetUnicodeCategory(character);

            if (category != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        text = builder.ToString()
            .Normalize(NormalizationForm.FormC);

        // Thay ky tu dac biet bang dau gach ngang
        text = Regex.Replace(text, @"[^a-z0-9]+", "-");

        // Xoa dau gach ngang o hai dau
        text = text.Trim('-');

        if (string.IsNullOrWhiteSpace(text))
            text = "san-pham";

        // Gioi han do dai
        // Gioi han do dai slug
        return LimitSlug(text, MaxSlugLength);

        return text;
    }
    // GIOI HAN SLUG, UU TIEN KHONG CAT NGANG TU
    private static string LimitSlug(
        string slug,
        int maxLength)
    {
        if (slug.Length <= maxLength)
            return slug;

        int lastDash = slug.LastIndexOf(
            '-', maxLength - 1);

        if (lastDash > 0)
        {
            return slug[..lastDash].TrimEnd('-');
        }

        return slug[..maxLength].TrimEnd('-');
    }
    // 2. TAO SLUG KHONG TRUNG LAP
    public static async Task<string> GenerateUniqueSlugAsync(
        ApplicationDbContext context,
        string tenSanPham,
        int? maSanPham = null)
    {
        string baseSlug = GenerateSlug(tenSanPham);

        string slug = baseSlug;

        int counter = 2;

        while (
            await context.Set<SanPham>()
                .AnyAsync(x =>
                    x.Slug == slug &&
                    (!maSanPham.HasValue ||
                     x.MaSanPham != maSanPham.Value))

            ||

            await context.Set<LichSuSlug>()
                .AnyAsync(x => x.SlugCu == slug)
        )
        {
            string suffix = $"-{counter}";

            string shortSlug = LimitSlug(
                baseSlug,
                MaxSlugLength - suffix.Length);

            slug = shortSlug + suffix;

            counter++; ;
        }

        return slug;
    }
}