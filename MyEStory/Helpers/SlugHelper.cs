using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;

namespace MyEStory.Helpers;

public static class SlugHelper
{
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
        if (text.Length > 240)
            text = text[..240].TrimEnd('-');

        return text;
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

        while (await context.Set<SanPham>()
            .AnyAsync(x =>
                x.Slug == slug &&
                (!maSanPham.HasValue ||
                 x.MaSanPham != maSanPham.Value)))
        {
            slug = $"{baseSlug}-{counter}";

            counter++;
        }

        return slug;
    }
}