using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services
{
    public class DonHangService : IDonHangService
    {
        private readonly ApplicationDbContext _context;

        public DonHangService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // KHAI BAO TRANG THAI DON HANG
        // ==========================================

        private const string ChoXacNhan =
            "Chờ xác nhận";

        private const string DaXacNhan =
            "Đã xác nhận";

        private const string DangChuanBi =
            "Đang chuẩn bị hàng";

        private const string DangGiaoHang =
            "Đang giao hàng";

        private const string HoanThanh =
            "Hoàn thành";

        private const string DaHuy =
            "Đã hủy";

        // ==========================================
        // QUY TAC CHUYEN TRANG THAI
        // ==========================================

        private static readonly
            Dictionary<string, string[]> QuyTrinh =
            new()
            {
                [ChoXacNhan] = new[]
                {
                    DaXacNhan,
                    DaHuy
                },

                [DaXacNhan] = new[]
                {
                    DangChuanBi,
                    DaHuy
                },

                [DangChuanBi] = new[]
                {
                    DangGiaoHang,
                    DaHuy
                },

                [DangGiaoHang] = new[]
                {
                    HoanThanh
                },

                [HoanThanh] = Array.Empty<string>(),

                [DaHuy] = Array.Empty<string>()
            };

        // ==========================================
        // TRUY VAN THONG TIN DON HANG
        // ==========================================

        private IQueryable<DonHangViewModel>
            LayDuLieuDonHang()
        {
            return _context.Set<DonHang>()

                .AsNoTracking()

                .Select(x => new DonHangViewModel
                {
                    MaDonHang = x.MaDonHang,

                    NgayDat = x.NgayDat,

                    MaTrangThai = x.MaTrangThai,

                    TenTrangThai =
                        x.MaTrangThaiNavigation.TenTrangThai,

                    MaNguoiDung = x.MaNguoiDung,

                    HoTen =
                        x.MaNguoiDungNavigation.HoTen,

                    Email =
                        x.MaNguoiDungNavigation.Email,

                    AnhDaiDien =
                        x.MaNguoiDungNavigation.AnhDaiDien,

                    TenNguoiNhan = x.TenNguoiNhan,

                    SoDienThoai = x.SoDienThoai,

                    DiaChiGiaoHang = x.DiaChiGiaoHang,

                    SoLoaiSanPham =
                        x.ChiTietDonHangs.Count(),

                    TongSoLuong =
                        x.ChiTietDonHangs
                        .Sum(ct => (int?)ct.SoLuong) ?? 0,

                    TongTienHang = x.TongTienHang,

                    PhiVanChuyen = x.PhiVanChuyen,

                    TienGiamGia = x.TienGiamGia,

                    TongThanhToan = x.TongThanhToan,

                    PhuongThucThanhToan =
                        x.ThanhToans
                        .OrderByDescending(t => t.MaThanhToan)
                        .Select(t => t.PhuongThuc)
                        .FirstOrDefault(),

                    TrangThaiThanhToan =
                        x.ThanhToans
                        .OrderByDescending(t => t.MaThanhToan)
                        .Select(t => t.TrangThai)
                        .FirstOrDefault(),

                    DonViVanChuyen =
                        x.VanChuyen == null
                        ? null
                        : x.VanChuyen.DonViVanChuyen,

                    MaVanDon =
                        x.VanChuyen == null
                        ? null
                        : x.VanChuyen.MaVanDon,

                    TrangThaiVanChuyen =
                        x.VanChuyen == null
                        ? null
                        : x.VanChuyen.TrangThai,

                    GhiChu = x.GhiChu
                });
        }

        // ==========================================
        // 1. DANH SACH DON HANG
        // ==========================================

        public async Task<List<DonHangViewModel>>
            LayDanhSachAsync(
                string? keyword = null,
                int? maTrangThai = null,
                string? phuongThuc = null,
                DateTime? tuNgay = null,
                DateTime? denNgay = null)
        {
            var query = LayDuLieuDonHang();

            // TIM KIEM

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                string maDon = keyword;

                if (maDon.StartsWith(
                    "DH#",
                    StringComparison.OrdinalIgnoreCase))
                {
                    maDon = maDon.Substring(3);
                }

                bool laMaDon =
                    long.TryParse(maDon, out long id);

                query = query.Where(x =>

                    (laMaDon && x.MaDonHang == id)

                    || x.HoTen.Contains(keyword)

                    || x.Email.Contains(keyword)

                    || x.TenNguoiNhan.Contains(keyword)

                    || x.SoDienThoai.Contains(keyword)
                );
            }

            // LOC TRANG THAI

            if (maTrangThai.HasValue)
            {
                query = query.Where(x =>
                    x.MaTrangThai == maTrangThai.Value);
            }

            // LOC PHUONG THUC THANH TOAN

            if (!string.IsNullOrWhiteSpace(phuongThuc))
            {
                query = query.Where(x =>
                    x.PhuongThucThanhToan == phuongThuc);
            }

            // LOC TU NGAY

            if (tuNgay.HasValue)
            {
                var ngayBatDau = tuNgay.Value.Date;

                query = query.Where(x =>
                    x.NgayDat >= ngayBatDau);
            }

            // LOC DEN NGAY

            if (denNgay.HasValue)
            {
                var ngayKetThuc = denNgay.Value.Date;

                query = query.Where(x =>
                    x.NgayDat.Date <= ngayKetThuc);
            }

            return await query

                .OrderByDescending(x => x.NgayDat)

                .ThenByDescending(x => x.MaDonHang)

                .ToListAsync();
        }

        // ==========================================
        // 2. CHI TIET DON HANG
        // ==========================================

        public async Task<ChiTietDonHangViewModel?>
            LayChiTietAsync(long id)
        {
            var thongTin = await LayDuLieuDonHang()

                .FirstOrDefaultAsync(x =>
                    x.MaDonHang == id);

            if (thongTin == null)
            {
                return null;
            }

            // SAN PHAM TRONG DON HANG

            var sanPhams = await
                _context.Set<ChiTietDonHang>()

                .AsNoTracking()

                .Where(x => x.MaDonHang == id)

                .Select(x => new SanPhamDonHangViewModel
                {
                    MaChiTiet = x.MaChiTiet,

                    MaSanPham = x.MaSanPham,

                    TenSanPham =
                        x.MaSanPhamNavigation.TenSanPham,

                    HinhAnh =
                        x.MaSanPhamNavigation.HinhAnh,

                    SoLuong = x.SoLuong,

                    DonGia = x.DonGia,

                    GiamGia = x.GiamGia,

                    ThanhTien = x.ThanhTien
                })

                .ToListAsync();

            // LICH SU THANH TOAN

            var thanhToans = await
                _context.Set<ThanhToan>()

                .AsNoTracking()

                .Where(x => x.MaDonHang == id)

                .OrderByDescending(x => x.MaThanhToan)

                .Select(x => new ThanhToanDonHangViewModel
                {
                    MaThanhToan = x.MaThanhToan,

                    PhuongThuc = x.PhuongThuc,

                    SoTien = x.SoTien,

                    MaGiaoDich = x.MaGiaoDich,

                    TrangThai = x.TrangThai,

                    NgayThanhToan = x.NgayThanhToan
                })

                .ToListAsync();

            // THONG TIN VAN CHUYEN

            var vanChuyen = await
                _context.Set<VanChuyen>()

                .AsNoTracking()

                .Where(x => x.MaDonHang == id)

                .Select(x => new VanChuyenViewModel
                {
                    MaVanChuyen = x.MaVanChuyen,

                    MaDonHang = x.MaDonHang,

                    DonViVanChuyen = x.DonViVanChuyen,

                    MaVanDon = x.MaVanDon,

                    NgayGiaoHang = x.NgayGiaoHang,

                    NgayNhanHang = x.NgayNhanHang,

                    TrangThai = x.TrangThai
                })

                .FirstOrDefaultAsync();

            // MA GIAM GIA

            var maGiamGia = await
                _context.Set<SuDungMaGiamGium>()

                .AsNoTracking()

                .Where(x => x.MaDonHang == id)

                .Select(x =>
                    x.MaVoucherNavigation.TenMaGiamGia)

                .FirstOrDefaultAsync();

            return new ChiTietDonHangViewModel
            {
                ThongTin = thongTin,

                SanPhams = sanPhams,

                ThanhToans = thanhToans,

                VanChuyen = vanChuyen,

                TenMaGiamGia = maGiamGia
            };
        }

        // ==========================================
        // 3. DANH SACH TRANG THAI
        // ==========================================

        public async Task<List<SelectListItem>>
            LayTrangThaiAsync()
        {
            return await
                _context.Set<TrangThaiDonHang>()

                .AsNoTracking()

                .OrderBy(x => x.MaTrangThai)

                .Select(x => new SelectListItem
                {
                    Value = x.MaTrangThai.ToString(),

                    Text = x.TenTrangThai
                })

                .ToListAsync();
        }

        // ==========================================
        // 4. TRANG THAI DUOC PHEP CHUYEN
        // ==========================================

        private async Task<List<SelectListItem>>
            LayTrangThaiChoPhepAsync(
                string trangThaiHienTai,
                int maTrangThaiHienTai)
        {
            var danhSachTen = new List<string>
            {
                trangThaiHienTai
            };

            if (QuyTrinh.TryGetValue(
                trangThaiHienTai,
                out var trangThaiMoi))
            {
                danhSachTen.AddRange(trangThaiMoi.Where(x => x != DaHuy));
            }

            return await
                _context.Set<TrangThaiDonHang>()

                .AsNoTracking()

                .Where(x =>
                    danhSachTen.Contains(x.TenTrangThai))

                .OrderBy(x => x.MaTrangThai)

                .Select(x => new SelectListItem
                {
                    Value = x.MaTrangThai.ToString(),

                    Text = x.TenTrangThai,

                    Selected =
                        x.MaTrangThai == maTrangThaiHienTai
                })

                .ToListAsync();
        }

        // ==========================================
        // 5. LAY DU LIEU CHINH SUA
        // ==========================================

        public async Task<CapNhatDonHangViewModel?>
            LayCapNhatAsync(long id)
        {
            var chiTiet = await LayChiTietAsync(id);

            if (chiTiet == null)
            {
                return null;
            }

            var thongTin = chiTiet.ThongTin;

            return new CapNhatDonHangViewModel
            {
                MaDonHang = thongTin.MaDonHang,

                ThongTin = thongTin,

                MaTrangThaiHienTai =
                    thongTin.MaTrangThai,

                TenTrangThaiHienTai =
                    thongTin.TenTrangThai,

                MaTrangThaiMoi =
                    thongTin.MaTrangThai,

                GhiChu = thongTin.GhiChu,

                VanChuyen =
                    chiTiet.VanChuyen
                    ?? new VanChuyenViewModel
                    {
                        MaDonHang = id
                    },

                DanhSachTrangThai =
                    await LayTrangThaiChoPhepAsync(
                        thongTin.TenTrangThai,
                        thongTin.MaTrangThai)
            };
        }

        // ==========================================
        // 6. CAP NHAT DON HANG
        // ==========================================

        public async Task<(bool ThanhCong, string ThongBao)>
            CapNhatAsync(CapNhatDonHangViewModel model)
        {
            await using var transaction =
                await _context.Database
                .BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var donHang = await
                    _context.Set<DonHang>()

                    .Include(x =>
                        x.MaTrangThaiNavigation)

                    .Include(x =>
                        x.ThanhToans)

                    .Include(x =>
                        x.VanChuyen)

                    .FirstOrDefaultAsync(x =>
                        x.MaDonHang == model.MaDonHang);

                if (donHang == null)
                {
                    return (
                        false,
                        "Không tìm thấy đơn hàng."
                    );
                }

                // KIEM TRA TRANG THAI VUA THAY DOI

                if (donHang.MaTrangThai
                    != model.MaTrangThaiHienTai)
                {
                    return (
                        false,
                        "Đơn hàng vừa được cập nhật. " +
                        "Vui lòng tải lại trang."
                    );
                }

                var trangThaiMoi = await
                    _context.Set<TrangThaiDonHang>()

                    .FirstOrDefaultAsync(x =>
                        x.MaTrangThai
                        == model.MaTrangThaiMoi);

                if (trangThaiMoi == null)
                {
                    return (
                        false,
                        "Trạng thái không tồn tại."
                    );
                }

                string tenTrangThaiCu =
                    donHang.MaTrangThaiNavigation
                    .TenTrangThai;

                string tenTrangThaiMoi =
                    trangThaiMoi.TenTrangThai;

                // KIEM TRA DON DA KET THUC

                if (tenTrangThaiCu == HoanThanh
                    || tenTrangThaiCu == DaHuy)
                {
                    return (
                        false,
                        "Đơn hàng đã kết thúc, " +
                        "không thể chỉnh sửa."
                    );
                }

                // KIEM TRA QUY TRINH

                if (donHang.MaTrangThai
                    != model.MaTrangThaiMoi)
                {
                    if (!QuyTrinh.TryGetValue(
                        tenTrangThaiCu,
                        out var danhSachChoPhep)

                        || !danhSachChoPhep.Contains(
                            tenTrangThaiMoi))
                    {
                        return (
                            false,
                            "Không được phép chuyển " +
                            "sang trạng thái này."
                        );
                    }
                }

                // ==================================
                // TAM KHOA NGHIEP VU HUY DON
                // ==================================

                if (tenTrangThaiMoi == DaHuy)
                {
                    return (
                        false,
                        "Chức năng hủy đơn sẽ được " +
                        "kích hoạt sau khi tích hợp " +
                        "hoàn kho và hoàn tiền."
                    );
                }

                // ==================================
                // KIEM TRA HOAN THANH DON HANG
                // ==================================

                var thanhToan = donHang.ThanhToans
                    .OrderByDescending(x => x.MaThanhToan)
                    .FirstOrDefault();

                bool thanhToanHopLe = thanhToan != null
                    && donHang.TongThanhToan.HasValue
                    && thanhToan.SoTien == donHang.TongThanhToan.Value;

                bool daThanhToan = thanhToanHopLe
                    && thanhToan!.TrangThai == "Đã thanh toán";

                if (tenTrangThaiMoi == HoanThanh && !daThanhToan)
                {
                    return (false,
                        "Cần xác nhận thanh toán đầy đủ trước khi hoàn thành đơn hàng.");
                }

                // ==================================
                // CAP NHAT THONG TIN VAN CHUYEN
                // ==================================

                if (donHang.VanChuyen != null)
                {
                    donHang.VanChuyen.DonViVanChuyen =
                        string.IsNullOrWhiteSpace(
                            model.VanChuyen.DonViVanChuyen)
                        ? null
                        : model.VanChuyen
                            .DonViVanChuyen.Trim();

                    donHang.VanChuyen.MaVanDon =
                        string.IsNullOrWhiteSpace(
                            model.VanChuyen.MaVanDon)
                        ? null
                        : model.VanChuyen
                            .MaVanDon.Trim();
                }

                // ==================================
                // KIEM TRA TRUOC KHI GIAO HANG
                // ==================================

                if (tenTrangThaiMoi == DangGiaoHang
                    && tenTrangThaiCu != DangGiaoHang)
                {
                    if (!thanhToanHopLe || thanhToan == null)
                    {
                        return (false, "Thông tin thanh toán không hợp lệ.");
                    }

                    if (thanhToan.PhuongThuc == "PayPal" && !daThanhToan)
                    {
                        return (false, "Đơn PayPal phải thanh toán trước khi giao hàng.");
                    }

                    if (thanhToan.PhuongThuc == "COD")
                    {
                        if (thanhToan.TrangThai != "Chờ thanh toán" && !daThanhToan)
                            return (false, "Trạng thái thanh toán COD không hợp lệ.");
                    }
                    else if (thanhToan.PhuongThuc != "PayPal")
                    {
                        return (false, "Phương thức thanh toán không hợp lệ.");
                    }
                }

                // ==================================
                // CAP NHAT DON HANG
                // ==================================

                donHang.MaTrangThai =
                    model.MaTrangThaiMoi;

                donHang.GhiChu =
                    string.IsNullOrWhiteSpace(model.GhiChu)
                    ? null
                    : model.GhiChu.Trim();

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (
                    true,
                    "Cập nhật đơn hàng thành công!"
                );
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                _context.ChangeTracker.Clear();

                return (
                    false,
                    "Không thể cập nhật đơn hàng. " +
                    "Vui lòng kiểm tra dữ liệu."
                );
            }
        }
    }
}