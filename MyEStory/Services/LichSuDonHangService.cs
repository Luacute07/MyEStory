using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services;

public class LichSuDonHangService
    : ILichSuDonHangService
{
    private readonly ApplicationDbContext _context;

    public LichSuDonHangService(
        ApplicationDbContext context)
    {
        _context = context;
    }


    // ==========================================
    // 1. HANG SO TRANG THAI DON HANG
    // ==========================================

    private const int CHO_XAC_NHAN = 1;

    private const int DA_XAC_NHAN = 2;

    private const int DANG_CHUAN_BI = 3;

    private const int DANG_GIAO_HANG = 4;

    private const int HOAN_THANH = 5;

    private const int DA_HUY = 6;


    // ==========================================
    // 2. LAY DANH SACH DON HANG
    // ==========================================

    public async Task<LichSuDonHangViewModel>
        LayDanhSachAsync(
            int maNguoiDung,
            string? keyword = null,
            int? maTrangThai = null,
            int page = 1,
            int pageSize = 10)
    {
        // KIEM TRA NGUOI DUNG

        if (maNguoiDung <= 0)
        {
            return new LichSuDonHangViewModel();
        }


        // CHUAN HOA PHAN TRANG

        page = Math.Max(1, page);

        pageSize = Math.Clamp(pageSize, 1, 50);


        // CHUAN HOA TU KHOA

        keyword = keyword?.Trim();

        if (keyword?.Length > 100)
        {
            keyword = keyword.Substring(0, 100);
        }


        // CHUAN HOA TRANG THAI

        if (maTrangThai.HasValue &&
            (maTrangThai.Value < CHO_XAC_NHAN ||
             maTrangThai.Value > DA_HUY))
        {
            maTrangThai = null;
        }


        // CHI LAY DON HANG CUA NGUOI DUNG

        var query = _context.Set<DonHang>()
            .AsNoTracking()
            .Where(x =>
                x.MaNguoiDung == maNguoiDung);


        // ======================================
        // 2.1. THONG KE DON HANG
        // ======================================

        var thongKe = await query

            .GroupBy(x => x.MaTrangThai)

            .Select(g => new
            {
                MaTrangThai = g.Key,

                SoLuong = g.Count()
            })

            .ToListAsync();


        int DemTheoTrangThai(int trangThai)
        {
            return thongKe

                .Where(x =>
                    x.MaTrangThai == trangThai)

                .Sum(x => x.SoLuong);
        }


        var model = new LichSuDonHangViewModel
        {
            Keyword = keyword,

            MaTrangThai = maTrangThai,

            TrangHienTai = page,

            KichThuocTrang = pageSize,

            TongDonHang =
                thongKe.Sum(x => x.SoLuong),

            ChoXacNhan =
                DemTheoTrangThai(CHO_XAC_NHAN),

            DaXacNhan =
                DemTheoTrangThai(DA_XAC_NHAN),

            DangChuanBi =
                DemTheoTrangThai(DANG_CHUAN_BI),

            DangGiaoHang =
                DemTheoTrangThai(DANG_GIAO_HANG),

            HoanThanh =
                DemTheoTrangThai(HOAN_THANH),

            DaHuy =
                DemTheoTrangThai(DA_HUY)
        };


        // ======================================
        // 2.2. TIM KIEM DON HANG
        // ======================================

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var tuKhoa = keyword;

            // HO TRO TIM DH#5, #5 HOAC 5

            var maDonHangText = tuKhoa;

            if (maDonHangText.StartsWith(
                "DH",
                StringComparison.OrdinalIgnoreCase))
            {
                maDonHangText =
                    maDonHangText.Substring(2);
            }

            maDonHangText =
                maDonHangText.TrimStart('#').Trim();


            bool laMaDonHang =
                long.TryParse(
                    maDonHangText,
                    out long maDonHangTimKiem);


            query = query.Where(x =>

                (laMaDonHang &&
                 x.MaDonHang == maDonHangTimKiem)

                ||

                x.ChiTietDonHangs.Any(ct =>
                    ct.MaSanPhamNavigation
                        .TenSanPham.Contains(tuKhoa))
            );
        }


        // ======================================
        // 2.3. LOC THEO TRANG THAI
        // ======================================

        if (maTrangThai.HasValue)
        {
            query = query.Where(x =>
                x.MaTrangThai == maTrangThai.Value);
        }


        // ======================================
        // 2.4. DEM KET QUA VA PHAN TRANG
        // ======================================

        model.TongKetQua =
            await query.CountAsync();

        int tongSoTrang =
            Math.Max(1, model.TongSoTrang);

        page = Math.Min(page, tongSoTrang);

        model.TrangHienTai = page;


        // ======================================
        // 2.5. LAY DU LIEU DON HANG
        // ======================================

        var danhSach = await query

            .Include(x =>
                x.MaTrangThaiNavigation)

            .Include(x =>
                x.ThanhToans)

            .Include(x =>
                x.ChiTietDonHangs)

                .ThenInclude(x =>
                    x.MaSanPhamNavigation)

            .AsSplitQuery()

            .OrderByDescending(x =>
                x.NgayDat)

            .ThenByDescending(x =>
                x.MaDonHang)

            .Skip((page - 1) * pageSize)

            .Take(pageSize)

            .ToListAsync();


        // CHUYEN ENTITY SANG VIEWMODEL

        model.DonHangs = danhSach

            .Select(x =>
                ChuyenDonHang(x))

            .ToList();
        // BO SUNG THONG TIN DANH GIA

        await BoSungDanhGiaAsync(
            maNguoiDung,
            model.DonHangs
        );

        return model;
    }


    // ==========================================
    // 3. LAY CHI TIET DON HANG
    // ==========================================

    public async Task<ChiTietDonHangCuaToiViewModel?>
        LayChiTietAsync(
            int maNguoiDung,
            long maDonHang)
    {
        if (maNguoiDung <= 0 ||
            maDonHang <= 0)
        {
            return null;
        }


        // LAY DON HANG VA KIEM TRA QUYEN SO HUU

        var donHang = await _context.Set<DonHang>()

            .AsNoTracking()

            .Include(x =>
                x.MaTrangThaiNavigation)

            .Include(x =>
                x.ThanhToans)

            .Include(x =>
                x.ChiTietDonHangs)

                .ThenInclude(x =>
                    x.MaSanPhamNavigation)

            .Include(x =>
                x.VanChuyen)

            .Include(x =>
                x.SuDungMaGiamGium)

                .ThenInclude(x =>
                    x!.MaVoucherNavigation)

            .AsSplitQuery()

            .FirstOrDefaultAsync(x =>

                x.MaDonHang == maDonHang

                &&

                x.MaNguoiDung == maNguoiDung);


        // KHONG TIM THAY HOAC KHONG CO QUYEN

        if (donHang == null)
        {
            return null;
        }


        // LAY THONG TIN THANH TOAN

        var thanhToan =
            LayThanhToan(donHang);


        // LAY THONG TIN CO BAN

        var thongTin =
            ChuyenDonHang(donHang);


        // ======================================
        // 3.1. KHOI TAO VIEWMODEL CHI TIET
        // ======================================

        var model =
            new ChiTietDonHangCuaToiViewModel
            {
                MaDonHang =
                thongTin.MaDonHang,

                NgayDat =
                thongTin.NgayDat,

                MaTrangThai =
                thongTin.MaTrangThai,

                TenTrangThai =
                thongTin.TenTrangThai,

                TongTienHang =
                thongTin.TongTienHang,

                PhiVanChuyen =
                thongTin.PhiVanChuyen,

                TienGiamGia =
                thongTin.TienGiamGia,

                TongThanhToan =
                thongTin.TongThanhToan,

                PhuongThuc =
                thongTin.PhuongThuc,

                TrangThaiThanhToan =
                thongTin.TrangThaiThanhToan,

                SanPhams =
                thongTin.SanPhams,


                // THONG TIN NGUOI NHAN

                TenNguoiNhan =
                donHang.TenNguoiNhan,

                SoDienThoai =
                donHang.SoDienThoai,

                DiaChiGiaoHang =
                donHang.DiaChiGiaoHang,

                GhiChu =
                donHang.GhiChu,


                // MA GIAM GIA

                MaGiamGia =
                donHang.SuDungMaGiamGium?
                    .MaVoucherNavigation?
                    .TenMaGiamGia,


                // THONG TIN THANH TOAN

                MaGiaoDich =
                thanhToan?.MaGiaoDich,

                NgayThanhToan =
                thanhToan?.NgayThanhToan,

                SoTienNgoaiTe =
                thanhToan?.SoTienNgoaiTe,

                LoaiTienTe =
                thanhToan?.LoaiTienTe,

                TyGia =
                thanhToan?.TyGia
            };


        // ======================================
        // 3.2. THONG TIN VAN CHUYEN
        // ======================================

        if (donHang.VanChuyen != null)
        {
            var vc = donHang.VanChuyen;

            model.VanChuyen =
                new VanChuyenCuaToiViewModel
                {
                    DonViVanChuyen =
                    vc.DonViVanChuyen,

                    MaVanDon =
                    vc.MaVanDon,

                    NgayGiaoHang =
                    vc.NgayGiaoHang,

                    NgayNhanHang =
                    vc.NgayNhanHang,

                    TrangThai =
                    vc.TrangThai
                };
        }


        // ======================================
        // 3.3. TAO TIEN TRINH DON HANG
        // ======================================

        model.TienTrinh =
            TaoTienTrinh(donHang);
        // BO SUNG THONG TIN DANH GIA

        await BoSungDanhGiaAsync(
            maNguoiDung,
            new[] { model }
        );

        return model;
    }


    // ==========================================
    // 4. DEM DON HANG DANG XU LY
    // ==========================================

    public async Task<int>
        DemDonHangDangXuLyAsync(
            int maNguoiDung)
    {
        if (maNguoiDung <= 0)
        {
            return 0;
        }

        return await _context.Set<DonHang>()

            .AsNoTracking()

            .CountAsync(x =>

                x.MaNguoiDung == maNguoiDung

                &&

                x.MaTrangThai >= CHO_XAC_NHAN

                &&

                x.MaTrangThai <= DANG_GIAO_HANG);
    }


    // ==========================================
    // 5. KIEM TRA QUYEN SO HUU DON HANG
    // ==========================================

    public async Task<bool>
        KiemTraQuyenSoHuuAsync(
            int maNguoiDung,
            long maDonHang)
    {
        if (maNguoiDung <= 0 ||
            maDonHang <= 0)
        {
            return false;
        }

        return await _context.Set<DonHang>()

            .AsNoTracking()

            .AnyAsync(x =>

                x.MaNguoiDung == maNguoiDung

                &&

                x.MaDonHang == maDonHang);
    }


    // ==========================================
    // 6. LAY BAN GHI THANH TOAN
    // ==========================================

    private static ThanhToan? LayThanhToan(
        DonHang donHang)
    {
        // UU TIEN BAN GHI DA THANH TOAN

        return donHang.ThanhToans

            .OrderByDescending(x =>
                x.TrangThai == "Đã thanh toán")

            .ThenByDescending(x =>
                x.MaThanhToan)

            .FirstOrDefault();
    }
    // ==========================================
    // BO SUNG THONG TIN DANH GIA SAN PHAM
    // ==========================================

    private async Task BoSungDanhGiaAsync(
        int maNguoiDung,
        IEnumerable<DonHangCuaToiItemViewModel> donHangs)
    {
        var danhSachDonHang = donHangs.ToList();

        var maSanPhams = danhSachDonHang
            .SelectMany(x => x.SanPhams)
            .Select(x => x.MaSanPham)
            .Distinct()
            .ToList();

        if (maSanPhams.Count == 0)
            return;

        // CHI LAY DANH GIA CUA KHACH HANG HIEN TAI

        var danhGias = await _context.Set<DanhGium>()
            .AsNoTracking()
            .Where(x =>
                x.MaNguoiDung == maNguoiDung &&
                maSanPhams.Contains(x.MaSanPham))
            .ToDictionaryAsync(x => x.MaSanPham);

        foreach (var donHang in danhSachDonHang)
        {
            foreach (var sanPham in donHang.SanPhams)
            {
                // CHI CHO PHEP DANH GIA DON HOAN THANH

                sanPham.CoTheDanhGia =
                    donHang.MaTrangThai == HOAN_THANH;

                if (danhGias.TryGetValue(
                    sanPham.MaSanPham,
                    out var danhGia))
                {
                    sanPham.MaDanhGia =
                        danhGia.MaDanhGia;

                    sanPham.SoSaoDanhGia =
                        danhGia.SoSao;

                    sanPham.NoiDungDanhGia =
                        danhGia.NoiDung;

                    sanPham.NgayDanhGia =
                        danhGia.NgayDanhGia;

                    sanPham.TrangThaiDanhGia =
                        danhGia.TrangThai;
                }
            }
        }
    }

    // ==========================================
    // 7. CHUYEN DON HANG SANG VIEWMODEL
    // ==========================================

    private static DonHangCuaToiItemViewModel
        ChuyenDonHang(DonHang donHang)
    {
        var thanhToan =
            LayThanhToan(donHang);


        return new DonHangCuaToiItemViewModel
        {
            MaDonHang =
                donHang.MaDonHang,

            NgayDat =
                donHang.NgayDat,

            MaTrangThai =
                donHang.MaTrangThai,

            TenTrangThai =
                donHang.MaTrangThaiNavigation?
                    .TenTrangThai
                ?? "Chưa cập nhật",

            TongTienHang =
                donHang.TongTienHang,

            PhiVanChuyen =
                donHang.PhiVanChuyen,

            TienGiamGia =
                donHang.TienGiamGia,

            TongThanhToan =
                donHang.TongThanhToan
                ?? Math.Max(
                    0m,
                    donHang.TongTienHang
                    + donHang.PhiVanChuyen
                    - donHang.TienGiamGia),

            PhuongThuc =
                thanhToan?.PhuongThuc
                ?? "Chưa cập nhật",

            TrangThaiThanhToan =
                thanhToan?.TrangThai
                ?? "Chưa cập nhật",


            // DANH SACH SAN PHAM

            SanPhams = donHang.ChiTietDonHangs

                .OrderBy(x =>
                    x.MaChiTiet)

                .Select(x =>
                    new SanPhamDaMuaViewModel
                    {
                        MaSanPham =
                            x.MaSanPham,

                        TenSanPham =
                            x.MaSanPhamNavigation?
                                .TenSanPham
                            ?? "Sản phẩm không còn tồn tại",

                        HinhAnh =
                            x.MaSanPhamNavigation?
                                .HinhAnh,

                        SoLuong =
                            x.SoLuong,

                        DonGia =
                            x.DonGia,

                        GiamGia =
                            x.GiamGia,

                        ThanhTien =
                            x.ThanhTien
                            ?? ((x.DonGia - x.GiamGia)
                                * x.SoLuong)
                    })

                .ToList()
        };
    }


    // ==========================================
    // 8. TAO TIEN TRINH DON HANG
    // ==========================================

    private static List<TienTrinhDonHangViewModel>
        TaoTienTrinh(DonHang donHang)
    {
        // DON HANG DA HUY

        if (donHang.MaTrangThai == DA_HUY)
        {
            return new List<TienTrinhDonHangViewModel>
            {
                new TienTrinhDonHangViewModel
                {
                    MaTrangThai = CHO_XAC_NHAN,

                    TieuDe = "Đã đặt hàng",

                    MoTa =
                        "Đơn hàng đã được tạo.",

                    Icon = "bi-bag-check",

                    ThoiGian =
                        donHang.NgayDat,

                    DaHoanThanh = true
                },

                new TienTrinhDonHangViewModel
                {
                    MaTrangThai = DA_HUY,

                    TieuDe = "Đơn hàng đã hủy",

                    MoTa =
                        "Đơn hàng không tiếp tục xử lý.",

                    Icon = "bi-x-circle",

                    DangThucHien = true
                }
            };
        }


        // DANH SACH CAC BUOC XU LY

        var cacBuoc =
            new List<TienTrinhDonHangViewModel>
        {
            new TienTrinhDonHangViewModel
            {
                MaTrangThai = CHO_XAC_NHAN,

                TieuDe = "Chờ xác nhận",

                MoTa =
                    "Đơn hàng đã được gửi đến MYEStore.",

                Icon = "bi-bag-check",

                ThoiGian =
                    donHang.NgayDat
            },

            new TienTrinhDonHangViewModel
            {
                MaTrangThai = DA_XAC_NHAN,

                TieuDe = "Đã xác nhận",

                MoTa =
                    "Cửa hàng đã xác nhận đơn hàng.",

                Icon = "bi-check-circle"
            },

            new TienTrinhDonHangViewModel
            {
                MaTrangThai = DANG_CHUAN_BI,

                TieuDe = "Đang chuẩn bị hàng",

                MoTa =
                    "Cửa hàng đang đóng gói sản phẩm.",

                Icon = "bi-box-seam"
            },

            new TienTrinhDonHangViewModel
            {
                MaTrangThai = DANG_GIAO_HANG,

                TieuDe = "Đang giao hàng",

                MoTa =
                    "Đơn hàng đang được vận chuyển.",

                Icon = "bi-truck",

                ThoiGian =
                    donHang.VanChuyen?
                        .NgayGiaoHang
            },

            new TienTrinhDonHangViewModel
            {
                MaTrangThai = HOAN_THANH,

                TieuDe = "Hoàn thành",

                MoTa =
                    "Đơn hàng đã hoàn tất.",

                Icon = "bi-check-circle-fill",

                ThoiGian =
                    donHang.VanChuyen?
                        .NgayNhanHang
            }
        };


        // XAC DINH TRANG THAI TUNG BUOC

        foreach (var buoc in cacBuoc)
        {
            buoc.DaHoanThanh =

                donHang.MaTrangThai == HOAN_THANH

                ||

                buoc.MaTrangThai <
                    donHang.MaTrangThai;


            buoc.DangThucHien =

                !buoc.DaHoanThanh

                &&

                buoc.MaTrangThai ==
                    donHang.MaTrangThai;
        }


        return cacBuoc;
    }
}