using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers
{
    [Authorize]
    public class CuaHangController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const int PageSize = 12;

        public CuaHangController(
            ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================
        // 1. DANH SACH SAN PHAM
        // =========================================
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            int? maDanhMuc,
            decimal? giaTu,
            decimal? giaDen,
            bool conHang = false,
            bool khuyenMai = false,
            string sapXep = "moinhat",
            int trang = 1)
        {
            // =====================================
            // 2. CHUAN HOA THAM SO
            // =====================================

            keyword = keyword?.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                keyword = null;
            }

            if (trang < 1)
            {
                trang = 1;
            }

            sapXep = sapXep?.Trim().ToLowerInvariant()
                     ?? "moinhat";

            var kieuSapXepHopLe = new[]
            {
                "moinhat",
                "phobien",
                "giatang",
                "giagiam",
                "giamgianhieu"
            };

            if (!kieuSapXepHopLe.Contains(sapXep))
            {
                sapXep = "moinhat";
            }


            // =====================================
            // 3. KHOI TAO VIEWMODEL
            // =====================================

            var model = new DanhSachSanPhamViewModel
            {
                Keyword = keyword,

                MaDanhMuc = maDanhMuc,

                GiaTu = giaTu,

                GiaDen = giaDen,

                ConHang = conHang,

                KhuyenMai = khuyenMai,

                SapXep = sapXep,

                TrangHienTai = trang,

                KichThuocTrang = PageSize
            };


            // =====================================
            // 4. LAY DANH MUC DANG HOAT DONG
            // =====================================

            model.DanhMucs = await _context.Set<DanhMuc>()
                .AsNoTracking()
                .Where(x => x.TrangThai)
                .OrderBy(x => x.TenDanhMuc)
                .ToListAsync();


            // =====================================
            // 5. KIEM TRA BO LOC
            // =====================================

            if (!ModelState.IsValid)
            {
                model.ThongBao =
                    "Thông tin bộ lọc không hợp lệ.";

                return View(model);
            }

            if (
                (giaTu.HasValue && giaTu.Value < 0) ||
                (giaDen.HasValue && giaDen.Value < 0)
            )
            {
                model.ThongBao =
                    "Khoảng giá không được âm.";

                return View(model);
            }

            if (
                giaTu.HasValue &&
                giaDen.HasValue &&
                giaTu.Value > giaDen.Value
            )
            {
                model.ThongBao =
                    "Giá thấp nhất không được lớn hơn giá cao nhất.";

                return View(model);
            }

            if (maDanhMuc.HasValue)
            {
                var danhMuc = model.DanhMucs
                    .FirstOrDefault(x =>
                        x.MaDanhMuc == maDanhMuc.Value);

                if (danhMuc == null)
                {
                    model.ThongBao =
                        "Danh mục không tồn tại hoặc đã ngừng hoạt động.";

                    return View(model);
                }

                model.TenDanhMucDangChon =
                    danhMuc.TenDanhMuc;
            }


            // =====================================
            // 6. TRUY VAN SAN PHAM
            // =====================================

            var query = _context.Set<SanPham>()
                .AsNoTracking()
                .Where(x =>
                    x.TrangThai &&
                    x.MaDanhMucNavigation.TrangThai);


            // =====================================
            // 7. TIM KIEM THEO TEN
            // =====================================

            if (keyword != null)
            {
                query = query.Where(x =>
                    x.TenSanPham.Contains(keyword));
            }


            // =====================================
            // 8. LOC THEO DANH MUC
            // =====================================

            if (maDanhMuc.HasValue)
            {
                query = query.Where(x =>
                    x.MaDanhMuc == maDanhMuc.Value);
            }


            // =====================================
            // 9. TINH GIA BAN THUC TE
            // =====================================

            var products = query.Select(x => new
            {
                x.MaSanPham,

                x.MaDanhMuc,

                x.TenSanPham,
                x.Slug,

                TenDanhMuc =
                    x.MaDanhMucNavigation.TenDanhMuc,

                x.HinhAnh,

                x.DonGia,

                x.GiaKhuyenMai,

                x.SoLuotXem,

                x.NgayTao,

                // DANH GIA SAN PHAM
                DiemTrungBinh = x.DanhGia
                .Where(d => d.TrangThai)
                .Average(d => (double?)d.SoSao) ?? 0,

                            TongDanhGia = x.DanhGia
                .Count(d => d.TrangThai),

                            SoLuongTon = x.TonKho == null
                ? 0
                : x.TonKho.SoLuongTon,
                CoKhuyenMai =
                    x.GiaKhuyenMai.HasValue &&
                    x.GiaKhuyenMai.Value >= 0 &&
                    x.GiaKhuyenMai.Value < x.DonGia,

                GiaBan =
                    x.GiaKhuyenMai.HasValue &&
                    x.GiaKhuyenMai.Value >= 0 &&
                    x.GiaKhuyenMai.Value < x.DonGia

                    ? x.GiaKhuyenMai.Value

                    : x.DonGia
            });


            // =====================================
            // 10. LOC THEO KHOANG GIA
            // =====================================

            if (giaTu.HasValue)
            {
                products = products.Where(x =>
                    x.GiaBan >= giaTu.Value);
            }

            if (giaDen.HasValue)
            {
                products = products.Where(x =>
                    x.GiaBan <= giaDen.Value);
            }


            // =====================================
            // 11. LOC SAN PHAM CON HANG
            // =====================================

            if (conHang)
            {
                products = products.Where(x =>
                    x.SoLuongTon > 0);
            }


            // =====================================
            // 12. LOC SAN PHAM KHUYEN MAI
            // =====================================

            if (khuyenMai)
            {
                products = products.Where(x =>
                    x.CoKhuyenMai);
            }


            // =====================================
            // 13. DEM TONG SAN PHAM SAU KHI LOC
            // =====================================

            model.TongSanPham =
                await products.CountAsync();


            // =====================================
            // 14. KIEM TRA TRANG HIEN TAI
            // =====================================

            var tongTrang = Math.Max(
                1,
                model.TongSoTrang
            );

            if (trang > tongTrang)
            {
                trang = tongTrang;
            }

            model.TrangHienTai = trang;


            // =====================================
            // 15. SAP XEP SAN PHAM
            // =====================================

            products = sapXep switch
            {
                "phobien" => products
                    .OrderByDescending(x => x.SoLuotXem)
                    .ThenByDescending(x => x.MaSanPham),

                "giatang" => products
                    .OrderBy(x => x.GiaBan)
                    .ThenBy(x => x.MaSanPham),

                "giagiam" => products
                    .OrderByDescending(x => x.GiaBan)
                    .ThenByDescending(x => x.MaSanPham),

                "giamgianhieu" => products
                    .OrderByDescending(x =>
                        x.CoKhuyenMai && x.DonGia > 0

                        ? (x.DonGia - x.GiaBan)
                          / x.DonGia * 100

                        : 0)
                    .ThenByDescending(x => x.MaSanPham),

                _ => products
                    .OrderByDescending(x => x.NgayTao)
                    .ThenByDescending(x => x.MaSanPham)
            };


            // =====================================
            // 16. PHAN TRANG
            // =====================================

            model.SanPhams = await products

                .Skip((trang - 1) * PageSize)

                .Take(PageSize)

                .Select(x => new HomeProductViewModel
                {
                    MaSanPham = x.MaSanPham,

                    MaDanhMuc = x.MaDanhMuc,

                    TenSanPham = x.TenSanPham,

                    Slug = x.Slug,
                    TenDanhMuc = x.TenDanhMuc,

                    HinhAnh = x.HinhAnh,

                    DonGia = x.DonGia,

                    GiaKhuyenMai = x.GiaKhuyenMai,

                    SoLuongTon = x.SoLuongTon,

                    SoLuotXem = x.SoLuotXem,

                    NgayTao = x.NgayTao,

                    // DANH GIA SAN PHAM
                    DiemTrungBinh = x.DiemTrungBinh,

                    TongDanhGia = x.TongDanhGia
                })

                .ToListAsync();

            return View(model);
        }
        // =========================================
        // PHAN 21 - CHI TIET SAN PHAM
        // =========================================

        // =========================================
        // URL CU - CHUYEN HUONG 301
        // =========================================

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var sanPham = await _context.Set<SanPham>()
                .AsNoTracking()
                .Where(x =>
                    x.MaSanPham == id &&
                    x.TrangThai &&
                    x.MaDanhMucNavigation.TrangThai)
                .Select(x => new
                {
                    x.MaSanPham,
                    x.Slug
                })
                .FirstOrDefaultAsync();

            if (sanPham == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(sanPham.Slug))
            {
                return RedirectToRoutePermanent(
                    "ChiTietSanPhamSeo",
                    new { slug = sanPham.Slug });
            }

            // Neu chua co Slug, van xem duoc san pham
            return await HienThiChiTiet(id);
        }


        // =========================================
        // URL THAN THIEN - SEO
        // =========================================

        [AllowAnonymous]
        [HttpGet("/san-pham/{slug}", Name = "ChiTietSanPhamSeo")]
        public async Task<IActionResult> DetailsBySlug(
    string slug)
        {
            // 1. KIEM TRA SLUG DAU VAO

            if (string.IsNullOrWhiteSpace(slug))
                return NotFound();

            // 2. TIM SAN PHAM THEO SLUG HIEN TAI

            var sanPham = await _context.Set<SanPham>()
                .AsNoTracking()
                .Where(x =>
                    x.Slug == slug &&
                    x.TrangThai &&
                    x.MaDanhMucNavigation.TrangThai)
                .Select(x => new
                {
                    x.MaSanPham,
                    x.Slug
                })
                .FirstOrDefaultAsync();

            // 3. NEU TIM THAY SLUG HIEN TAI

            if (sanPham != null)
            {
                // Chuan hoa chu hoa, chu thuong

                if (!string.Equals(
                    slug,
                    sanPham.Slug,
                    StringComparison.Ordinal))
                {
                    return RedirectToRoutePermanent(
                        "ChiTietSanPhamSeo",
                        new { slug = sanPham.Slug });
                }

                return await HienThiChiTiet(
                    sanPham.MaSanPham);
            }

            // 4. TIM TRONG LICH SU SLUG CU

            var lichSu = await _context.Set<LichSuSlug>()
                .AsNoTracking()
                .Where(x =>
                    x.SlugCu == slug &&
                    x.MaSanPhamNavigation.TrangThai &&
                    x.MaSanPhamNavigation
                        .MaDanhMucNavigation.TrangThai)
                .Select(x => new
                {
                    SlugMoi =
                        x.MaSanPhamNavigation.Slug
                })
                .FirstOrDefaultAsync();

            // 5. CHUYEN HUONG 301 SANG SLUG MOI

            if (lichSu != null &&
                !string.IsNullOrWhiteSpace(lichSu.SlugMoi) &&
                !string.Equals(
                    slug,
                    lichSu.SlugMoi,
                    StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent(
                    "ChiTietSanPhamSeo",
                    new { slug = lichSu.SlugMoi });
            }

            // 6. KHONG TIM THAY SAN PHAM

            return NotFound();
        }

        // =========================================
        // HAM XU LY CHI TIET SAN PHAM DUNG CHUNG
        // =========================================

        private async Task<IActionResult> HienThiChiTiet(int id)
        {
            // =====================================
            // 1. KIEM TRA MA SAN PHAM
            // =====================================

            if (id <= 0)
                {
                    return NotFound();
                }


                // =====================================
                // 2. LAY THONG TIN SAN PHAM
                // =====================================

                var model = await _context.Set<SanPham>()

                    .AsNoTracking()

                    .Where(x =>
                        x.MaSanPham == id &&
                        x.TrangThai &&
                        x.MaDanhMucNavigation.TrangThai)

                    .Select(x => new ChiTietSanPhamViewModel
                    {
                        MaSanPham = x.MaSanPham,

                        TenSanPham = x.TenSanPham,
                        // THONG TIN SEO
                        Slug = x.Slug,

                        SeoTitle = x.SeoTitle,

                        SeoDescription = x.SeoDescription,
                        MoTa = x.MoTa,

                        MaDanhMuc = x.MaDanhMuc,

                        TenDanhMuc =
                            x.MaDanhMucNavigation.TenDanhMuc,

                        TenNhaCungCap =
                            x.MaNhaCungCapNavigation == null
                                ? null
                                : x.MaNhaCungCapNavigation
                                    .TenNhaCungCap,

                        DonGia = x.DonGia,

                        GiaKhuyenMai = x.GiaKhuyenMai,

                        HinhAnh = x.HinhAnh,

                        HinhAnhPhu =
                            x.HinhAnhSanPham == null
                                ? null
                                : x.HinhAnhSanPham.DuongDan,

                        SoLuongTon =
                            x.TonKho == null
                                ? 0
                                : x.TonKho.SoLuongTon,

                        SoLuotXem = x.SoLuotXem,

                        NgayTao = x.NgayTao
                    })

                    .FirstOrDefaultAsync();


                // =====================================
                // 3. KIEM TRA SAN PHAM TON TAI
                // =====================================

                if (model == null)
                {
                    return NotFound();
                }


                // =====================================
                // 4. CAP NHAT LUOT XEM
                // =====================================

                var soDongCapNhat = await _context.Set<SanPham>()

                    .Where(x =>
                        x.MaSanPham == id &&
                        x.TrangThai &&
                        x.MaDanhMucNavigation.TrangThai)

                    .ExecuteUpdateAsync(setters => setters

                        .SetProperty(
                            x => x.SoLuotXem,
                            x => x.SoLuotXem + 1
                        )
                    );

                if (soDongCapNhat == 0)
                {
                    return NotFound();
                }

                model.SoLuotXem++;


                // =====================================
                // 5. LAY SAN PHAM LIEN QUAN
                // =====================================

                model.SanPhamLienQuan =
                    await _context.Set<SanPham>()

                    .AsNoTracking()

                    .Where(x =>
                        x.MaSanPham != id &&
                        x.MaDanhMuc == model.MaDanhMuc &&
                        x.TrangThai &&
                        x.MaDanhMucNavigation.TrangThai &&
                        x.TonKho != null &&
                        x.TonKho.SoLuongTon > 0)

                    .OrderByDescending(x => x.SoLuotXem)

                    .ThenByDescending(x => x.NgayTao)

                    .ThenByDescending(x => x.MaSanPham)

                    .Take(4)

                    .Select(x => new HomeProductViewModel
                    {
                        MaSanPham = x.MaSanPham,

                        MaDanhMuc = x.MaDanhMuc,

                        TenSanPham = x.TenSanPham,
                        Slug = x.Slug,

                        TenDanhMuc =
                            x.MaDanhMucNavigation.TenDanhMuc,

                        HinhAnh = x.HinhAnh,

                        DonGia = x.DonGia,

                        GiaKhuyenMai = x.GiaKhuyenMai,

                        SoLuongTon =
                            x.TonKho == null
                                ? 0
                                : x.TonKho.SoLuongTon,

                        SoLuotXem = x.SoLuotXem,

                        NgayTao = x.NgayTao,

                        // DANH GIA SAN PHAM
                        DiemTrungBinh = x.DanhGia
                        .Where(d => d.TrangThai)
                        .Average(d => (double?)d.SoSao) ?? 0,

                                            TongDanhGia = x.DanhGia
                        .Count(d => d.TrangThai)
                                        })

                    .ToListAsync();

            // =====================================
            // 6. TRA VE GIAO DIEN
            // =====================================

            return View("Details", model);
        }
            
        }
    }
