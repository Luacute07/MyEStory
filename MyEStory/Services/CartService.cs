using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;

        private readonly IHttpContextAccessor
            _httpContextAccessor;


        public CartService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;

            _httpContextAccessor =
                httpContextAccessor;
        }


        // =====================================
        // 1. LAY SESSION
        // =====================================

        private ISession Session =>
            _httpContextAccessor.HttpContext?.Session
            ?? throw new InvalidOperationException(
                "Không tìm thấy Session."
            );


        // =====================================
        // 2. TAO KEY THEO TAI KHOAN
        // =====================================

        private string GetCartKey()
        {
            var user =
                _httpContextAccessor.HttpContext?.User;

            var userId = user?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;

            if (user?.Identity?.IsAuthenticated != true ||
                string.IsNullOrWhiteSpace(userId))
            {
                throw new InvalidOperationException(
                    "Bạn cần đăng nhập để sử dụng giỏ hàng."
                );
            }

            return $"MYESTORE_CART_{userId}";
        }


        // =====================================
        // 3. DU LIEU LUU TRONG SESSION
        // =====================================

        private sealed class CartSessionItem
        {
            public int MaSanPham { get; set; }

            public int SoLuong { get; set; }

            public bool DuocChon { get; set; } = true;
        }


        // =====================================
        // 4. DOC GIO HANG TU SESSION
        // =====================================

        private async Task<List<CartSessionItem>>
            LoadAsync()
        {
            await Session.LoadAsync();

            var json =
                Session.GetString(GetCartKey());

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<CartSessionItem>();
            }

            try
            {
                return JsonSerializer
                    .Deserialize<List<CartSessionItem>>(json)
                    ?? new List<CartSessionItem>();
            }
            catch (JsonException)
            {
                Session.Remove(GetCartKey());

                return new List<CartSessionItem>();
            }
        }


        // =====================================
        // 5. LUU GIO HANG VAO SESSION
        // =====================================

        private async Task SaveAsync(
            List<CartSessionItem> items)
        {
            var json =
                JsonSerializer.Serialize(items);

            Session.SetString(
                GetCartKey(),
                json
            );

            await Session.CommitAsync();
        }


        // =====================================
        // 6. LAY THONG TIN SAN PHAM TU DATABASE
        // =====================================

        private async Task<CartItemViewModel?>
            GetProductAsync(int maSanPham)
        {
            return await _context.Set<SanPham>()

                .AsNoTracking()

                .Where(x =>
                    x.MaSanPham == maSanPham)

                .Select(x => new CartItemViewModel
                {
                    MaSanPham = x.MaSanPham,

                    TenSanPham = x.TenSanPham,

                    TenDanhMuc =
                        x.MaDanhMucNavigation.TenDanhMuc,

                    HinhAnh = x.HinhAnh,

                    DonGia = x.DonGia,

                    GiaKhuyenMai = x.GiaKhuyenMai,

                    TrangThai =
                        x.TrangThai &&
                        x.MaDanhMucNavigation.TrangThai,

                    SoLuongTon =
                        x.TonKho == null
                            ? 0
                            : x.TonKho.SoLuongTon
                })

                .FirstOrDefaultAsync();
        }


        // =====================================
        // 7. LAY TOAN BO GIO HANG
        // =====================================

        public async Task<CartViewModel> GetCartAsync()
        {
            var sessionItems = await LoadAsync();

            var model = new CartViewModel();

            if (sessionItems.Count == 0)
            {
                return model;
            }

            var ids = sessionItems

                .Select(x => x.MaSanPham)

                .Distinct()

                .ToList();


            var products = await _context.Set<SanPham>()

                .AsNoTracking()

                .Where(x =>
                    ids.Contains(x.MaSanPham))

                .Select(x => new CartItemViewModel
                {
                    MaSanPham = x.MaSanPham,

                    TenSanPham = x.TenSanPham,

                    TenDanhMuc =
                        x.MaDanhMucNavigation.TenDanhMuc,

                    HinhAnh = x.HinhAnh,

                    DonGia = x.DonGia,

                    GiaKhuyenMai = x.GiaKhuyenMai,

                    TrangThai =
                        x.TrangThai &&
                        x.MaDanhMucNavigation.TrangThai,

                    SoLuongTon =
                        x.TonKho == null
                            ? 0
                            : x.TonKho.SoLuongTon
                })

                .ToListAsync();


            var productDictionary = products

                .ToDictionary(x => x.MaSanPham);


            foreach (var item in sessionItems)
            {
                if (productDictionary.TryGetValue(
                    item.MaSanPham,
                    out var product))
                {
                    product.SoLuong =
                        item.SoLuong;

                    product.DuocChon =
                        item.DuocChon;

                    model.Items.Add(product);
                }
                else
                {
                    // San pham da bi xoa khoi database

                    model.Items.Add(
                        new CartItemViewModel
                        {
                            MaSanPham =
                                item.MaSanPham,

                            TenSanPham =
                                "Sản phẩm không còn tồn tại",

                            SoLuong =
                                item.SoLuong,

                            SoLuongTon = 0,

                            TrangThai = false,

                            DuocChon =
                                item.DuocChon
                        }
                    );
                }
            }

            return model;
        }


        // =====================================
        // 8. THEM SAN PHAM VAO GIO HANG
        // =====================================

        public async Task<(bool Success, string Message)>
            AddAsync(int maSanPham, int soLuong)
        {
            if (maSanPham <= 0 || soLuong <= 0)
            {
                return (
                    false,
                    "Sản phẩm hoặc số lượng không hợp lệ."
                );
            }

            var product =
                await GetProductAsync(maSanPham);

            if (product == null || !product.TrangThai)
            {
                return (
                    false,
                    "Sản phẩm không còn kinh doanh."
                );
            }

            if (product.SoLuongTon <= 0)
            {
                return (
                    false,
                    "Sản phẩm đã hết hàng."
                );
            }

            var items = await LoadAsync();

            var existing = items.FirstOrDefault(
                x => x.MaSanPham == maSanPham
            );

            var soLuongHienTai =
                existing?.SoLuong ?? 0;

            // Dung long de tranh tran so khi cong

            long soLuongMoi =
                (long)soLuongHienTai + soLuong;

            if (soLuongMoi > product.SoLuongTon)
            {
                return (
                    false,
                    $"Kho chỉ còn {product.SoLuongTon} sản phẩm. " +
                    $"Giỏ hàng hiện có {soLuongHienTai} sản phẩm."
                );
            }

            if (existing == null)
            {
                items.Add(
                    new CartSessionItem
                    {
                        MaSanPham = maSanPham,

                        SoLuong = soLuong,

                        DuocChon = true
                    }
                );
            }
            else
            {
                existing.SoLuong =
                    (int)soLuongMoi;

                existing.DuocChon = true;
            }

            await SaveAsync(items);

            return (
                true,
                "Đã thêm sản phẩm vào giỏ hàng."
            );
        }


        // =====================================
        // 9. CAP NHAT SO LUONG
        // =====================================

        public async Task<(bool Success, string Message)>
            UpdateAsync(int maSanPham, int soLuong)
        {
            if (maSanPham <= 0 || soLuong <= 0)
            {
                return (
                    false,
                    "Số lượng phải lớn hơn hoặc bằng 1."
                );
            }

            var items = await LoadAsync();

            var item = items.FirstOrDefault(
                x => x.MaSanPham == maSanPham
            );

            if (item == null)
            {
                return (
                    false,
                    "Không tìm thấy sản phẩm trong giỏ hàng."
                );
            }

            var product =
                await GetProductAsync(maSanPham);

            if (product == null || !product.TrangThai)
            {
                return (
                    false,
                    "Sản phẩm không còn kinh doanh."
                );
            }

            if (soLuong > product.SoLuongTon)
            {
                return (
                    false,
                    $"Kho chỉ còn {product.SoLuongTon} sản phẩm."
                );
            }

            item.SoLuong = soLuong;

            await SaveAsync(items);

            return (
                true,
                "Đã cập nhật số lượng."
            );
        }


        // =====================================
        // 10. XOA MOT SAN PHAM
        // =====================================

        public async Task RemoveAsync(int maSanPham)
        {
            var items = await LoadAsync();

            items.RemoveAll(
                x => x.MaSanPham == maSanPham
            );

            await SaveAsync(items);
        }


        // =====================================
        // 11. XOA TOAN BO GIO HANG
        // =====================================

        public async Task ClearAsync()
        {
            await Session.LoadAsync();

            Session.Remove(GetCartKey());

            await Session.CommitAsync();
        }


        // =====================================
        // 12. CHON MOT SAN PHAM
        // =====================================

        public async Task SelectAsync(
            int maSanPham,
            bool duocChon)
        {
            var items = await LoadAsync();

            var item = items.FirstOrDefault(
                x => x.MaSanPham == maSanPham
            );

            if (item != null)
            {
                item.DuocChon = duocChon;

                await SaveAsync(items);
            }
        }


        // =====================================
        // 13. CHON TAT CA SAN PHAM
        // =====================================

        public async Task SelectAllAsync(bool duocChon)
        {
            var items = await LoadAsync();

            foreach (var item in items)
            {
                item.DuocChon = duocChon;
            }

            await SaveAsync(items);
        }


        // =====================================
        // 14. DEM SO LUONG GIO HANG
        // =====================================

        public async Task<int> GetCountAsync()
        {
            var user =
                _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                return 0;
            }

            var items = await LoadAsync();

            return items.Sum(x => x.SoLuong);
        }
    }
}