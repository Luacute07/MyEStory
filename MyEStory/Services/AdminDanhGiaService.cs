using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services
{
    public class AdminDanhGiaService
        : IAdminDanhGiaService
    {
        private readonly ApplicationDbContext _context;

        private const int HOAN_THANH = 5;

        public AdminDanhGiaService(
            ApplicationDbContext context)
        {
            _context = context;
        }


        // ==========================================
        // 1. LAY DANH SACH DANH GIA
        // ==========================================

        public async Task<AdminDanhGiaViewModel> LayDanhSachAsync(
            string? keyword = null,
            int? soSao = null,
            bool? trangThai = null,
            DateTime? tuNgay = null,
            DateTime? denNgay = null,
            string sapXep = "moi-nhat",
            int page = 1,
            int pageSize = 10)
        {
            // CHUAN HOA THAM SO

            keyword = keyword?.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                keyword = null;
            }

            if (soSao.HasValue &&
                (soSao.Value < 1 || soSao.Value > 5))
            {
                soSao = null;
            }

            page = Math.Max(1, page);

            pageSize = Math.Clamp(pageSize, 1, 100);

            tuNgay = tuNgay?.Date;

            denNgay = denNgay?.Date;

            sapXep = sapXep switch
            {
                "cu-nhat" => "cu-nhat",

                "sao-cao" => "sao-cao",

                "sao-thap" => "sao-thap",

                _ => "moi-nhat"
            };


            // KHOI TAO VIEWMODEL

            var model = new AdminDanhGiaViewModel
            {
                Keyword = keyword,

                SoSao = soSao,

                TrangThai = trangThai,

                TuNgay = tuNgay,

                DenNgay = denNgay,

                SapXep = sapXep,

                TrangHienTai = page,

                KichThuocTrang = pageSize
            };


            // ======================================
            // 2. THONG KE TONG QUAN
            // ======================================

            var allReviews = _context.Set<DanhGium>()
                .AsNoTracking();

            var thongKe = await allReviews
                .GroupBy(x => 1)
                .Select(g => new
                {
                    TongDanhGia = g.Count(),

                    DangHienThi =
                        g.Count(x => x.TrangThai),

                    DaBiAn =
                        g.Count(x => !x.TrangThai),

                    DiemTrungBinh = g
                        .Where(x => x.TrangThai)
                        .Average(x => (double?)x.SoSao),

                    Tong5Sao = g.Count(
                        x => x.TrangThai && x.SoSao == 5),

                    Tong4Sao = g.Count(
                        x => x.TrangThai && x.SoSao == 4),

                    Tong3Sao = g.Count(
                        x => x.TrangThai && x.SoSao == 3),

                    Tong2Sao = g.Count(
                        x => x.TrangThai && x.SoSao == 2),

                    Tong1Sao = g.Count(
                        x => x.TrangThai && x.SoSao == 1)
                })
                .FirstOrDefaultAsync();

            if (thongKe != null)
            {
                model.TongDanhGia =
                    thongKe.TongDanhGia;

                model.DangHienThi =
                    thongKe.DangHienThi;

                model.DaBiAn =
                    thongKe.DaBiAn;

                model.DiemTrungBinh =
                    Math.Round(
                        thongKe.DiemTrungBinh ?? 0,
                        1
                    );

                model.Tong5Sao = thongKe.Tong5Sao;

                model.Tong4Sao = thongKe.Tong4Sao;

                model.Tong3Sao = thongKe.Tong3Sao;

                model.Tong2Sao = thongKe.Tong2Sao;

                model.Tong1Sao = thongKe.Tong1Sao;
            }


            // ======================================
            // 3. KIEM TRA KHOANG NGAY
            // ======================================

            if (tuNgay.HasValue &&
                denNgay.HasValue &&
                tuNgay.Value > denNgay.Value)
            {
                model.ThongBao =
                    "Từ ngày không được lớn hơn đến ngày.";

                return model;
            }


            // ======================================
            // 4. TRUY VAN DANH GIA
            // ======================================

            var query = allReviews;


            // TIM KIEM

            if (keyword != null)
            {
                query = query.Where(x =>

                    x.MaNguoiDungNavigation.HoTen
                        .Contains(keyword)

                    || x.MaNguoiDungNavigation.Email
                        .Contains(keyword)

                    || x.MaSanPhamNavigation.TenSanPham
                        .Contains(keyword)

                    || (x.NoiDung != null &&
                        x.NoiDung.Contains(keyword))
                );
            }


            // LOC THEO SO SAO

            if (soSao.HasValue)
            {
                query = query.Where(
                    x => x.SoSao == soSao.Value
                );
            }


            // LOC THEO TRANG THAI

            if (trangThai.HasValue)
            {
                query = query.Where(
                    x => x.TrangThai == trangThai.Value
                );
            }


            // LOC TU NGAY

            if (tuNgay.HasValue)
            {
                query = query.Where(
                    x => x.NgayDanhGia >= tuNgay.Value
                );
            }


            // LOC DEN NGAY

            if (denNgay.HasValue &&
                denNgay.Value < DateTime.MaxValue.Date)
            {
                var ngayKetThuc =
                    denNgay.Value.AddDays(1);

                query = query.Where(
                    x => x.NgayDanhGia < ngayKetThuc
                );
            }


            // ======================================
            // 5. DEM KET QUA VA PHAN TRANG
            // ======================================

            model.TongKetQua =
                await query.CountAsync();

            var tongTrang =
                Math.Max(1, model.TongSoTrang);

            if (page > tongTrang)
            {
                page = tongTrang;
            }

            model.TrangHienTai = page;


            // ======================================
            // 6. SAP XEP
            // ======================================

            query = sapXep switch
            {
                "cu-nhat" => query
                    .OrderBy(x => x.NgayDanhGia)
                    .ThenBy(x => x.MaDanhGia),

                "sao-cao" => query
                    .OrderByDescending(x => x.SoSao)
                    .ThenByDescending(x => x.NgayDanhGia)
                    .ThenByDescending(x => x.MaDanhGia),

                "sao-thap" => query
                    .OrderBy(x => x.SoSao)
                    .ThenByDescending(x => x.NgayDanhGia)
                    .ThenByDescending(x => x.MaDanhGia),

                _ => query
                    .OrderByDescending(x => x.NgayDanhGia)
                    .ThenByDescending(x => x.MaDanhGia)
            };


            // ======================================
            // 7. CHUYEN DU LIEU SANG VIEWMODEL
            // ======================================

            model.DanhGias = await query

                .Skip((page - 1) * pageSize)

                .Take(pageSize)

                .Select(x => new AdminDanhGiaItemViewModel
                {
                    MaDanhGia = x.MaDanhGia,

                    MaNguoiDung = x.MaNguoiDung,

                    HoTen =
                        x.MaNguoiDungNavigation.HoTen,

                    Email =
                        x.MaNguoiDungNavigation.Email,

                    AnhDaiDien =
                        x.MaNguoiDungNavigation.AnhDaiDien,

                    MaSanPham = x.MaSanPham,

                    TenSanPham =
                        x.MaSanPhamNavigation.TenSanPham,

                    HinhAnh =
                        x.MaSanPhamNavigation.HinhAnh,

                    SoSao = x.SoSao,

                    NoiDung = x.NoiDung,

                    NgayDanhGia = x.NgayDanhGia,

                    TrangThai = x.TrangThai
                })

                .ToListAsync();

            return model;
        }


        // ==========================================
        // 8. LAY CHI TIET DANH GIA
        // ==========================================

        public async Task<AdminDanhGiaDetailsViewModel?>
            LayChiTietAsync(long maDanhGia)
        {
            if (maDanhGia <= 0)
            {
                return null;
            }

            var model = await _context.Set<DanhGium>()

                .AsNoTracking()

                .Where(x => x.MaDanhGia == maDanhGia)

                .Select(x => new AdminDanhGiaDetailsViewModel
                {
                    MaDanhGia = x.MaDanhGia,

                    MaNguoiDung = x.MaNguoiDung,

                    HoTen =
                        x.MaNguoiDungNavigation.HoTen,

                    Email =
                        x.MaNguoiDungNavigation.Email,

                    SoDienThoai =
                        x.MaNguoiDungNavigation.SoDienThoai,

                    AnhDaiDien =
                        x.MaNguoiDungNavigation.AnhDaiDien,

                    TrangThaiNguoiDung =
                        x.MaNguoiDungNavigation.TrangThai,

                    MaSanPham = x.MaSanPham,

                    TenSanPham =
                        x.MaSanPhamNavigation.TenSanPham,

                    HinhAnh =
                        x.MaSanPhamNavigation.HinhAnh,

                    TrangThaiSanPham =
                        x.MaSanPhamNavigation.TrangThai,

                    SoSao = x.SoSao,

                    NoiDung = x.NoiDung,

                    NgayDanhGia = x.NgayDanhGia,

                    TrangThai = x.TrangThai
                })

                .FirstOrDefaultAsync();

            if (model == null)
            {
                return null;
            }


            // KIEM TRA KHACH HANG DA MUA SAN PHAM

            model.DaMuaHang =
                await _context.Set<ChiTietDonHang>()

                    .AsNoTracking()

                    .AnyAsync(x =>

                        x.MaSanPham == model.MaSanPham

                        && x.MaDonHangNavigation.MaNguoiDung
                            == model.MaNguoiDung

                        && x.MaDonHangNavigation.MaTrangThai
                            == HOAN_THANH
                    );


            // THONG KE DANH GIA CUA SAN PHAM

            var thongKeSanPham =
                await _context.Set<DanhGium>()

                    .AsNoTracking()

                    .Where(x =>
                        x.MaSanPham == model.MaSanPham
                        && x.TrangThai)

                    .GroupBy(x => 1)

                    .Select(g => new
                    {
                        TongDanhGia = g.Count(),

                        DiemTrungBinh =
                            g.Average(x => (double)x.SoSao)
                    })

                    .FirstOrDefaultAsync();

            model.TongDanhGiaSanPham =
                thongKeSanPham?.TongDanhGia ?? 0;

            model.DiemTrungBinhSanPham =
                Math.Round(
                    thongKeSanPham?.DiemTrungBinh ?? 0,
                    1
                );


            // TONG DANH GIA CUA KHACH HANG

            model.TongDanhGiaKhachHang =
                await _context.Set<DanhGium>()

                    .AsNoTracking()

                    .CountAsync(x =>
                        x.MaNguoiDung == model.MaNguoiDung
                    );

            return model;
        }


        // ==========================================
        // 9. CAP NHAT TRANG THAI DANH GIA
        // ==========================================

        public async Task<AdminDanhGiaResultViewModel>
            CapNhatTrangThaiAsync(
                long maDanhGia,
                bool trangThai)
        {
            var result = new AdminDanhGiaResultViewModel
            {
                MaDanhGia = maDanhGia
            };

            if (maDanhGia <= 0)
            {
                result.Message =
                    "Mã đánh giá không hợp lệ.";

                return result;
            }

            var danhGia = await _context.Set<DanhGium>()

                .FirstOrDefaultAsync(
                    x => x.MaDanhGia == maDanhGia
                );

            if (danhGia == null)
            {
                result.Message =
                    "Không tìm thấy đánh giá.";

                return result;
            }

            result.MaSanPham = danhGia.MaSanPham;


            // KIEM TRA TRANG THAI HIEN TAI

            if (danhGia.TrangThai == trangThai)
            {
                result.Success = true;

                result.TrangThai = trangThai;

                result.Message = trangThai

                    ? "Đánh giá đang được hiển thị."

                    : "Đánh giá đã được ẩn trước đó.";

                return result;
            }


            // CHI THAY DOI TRANG THAI
            // KHONG SUA SO SAO VA NOI DUNG

            danhGia.TrangThai = trangThai;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                result.Message =
                    "Đánh giá đã thay đổi hoặc không còn tồn tại. "
                    + "Vui lòng tải lại trang.";

                return result;
            }

            result.Success = true;

            result.TrangThai = trangThai;

            result.Message = trangThai

                ? "Khôi phục đánh giá thành công!"

                : "Ẩn đánh giá thành công!";

            return result;
        }
    }
}