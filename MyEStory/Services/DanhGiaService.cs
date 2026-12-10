using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services;

public class DanhGiaService : IDanhGiaService
{
    private readonly ApplicationDbContext _context;

    private const int TrangThaiHoanThanh = 5;

    public DanhGiaService(ApplicationDbContext context)
    {
        _context = context;
    }


    // ==========================================
    // 1. KIEM TRA TAI KHOAN KHACH HANG
    // ==========================================

    private async Task<bool> KiemTraKhachHangAsync(
        int maNguoiDung)
    {
        if (maNguoiDung <= 0)
            return false;

        return await _context.Set<NguoiDung>()
            .AsNoTracking()
            .AnyAsync(x =>
                x.MaNguoiDung == maNguoiDung &&
                x.TrangThai &&
                x.MaVaiTroNavigation.TrangThai &&
                x.MaVaiTroNavigation.TenVaiTro == "KhachHang"
            );
    }


    // ==========================================
    // 2. KIEM TRA SAN PHAM
    // ==========================================

    private async Task<bool> KiemTraSanPhamAsync(
        int maSanPham)
    {
        return await _context.Set<SanPham>()
            .AsNoTracking()
            .AnyAsync(x =>
                x.MaSanPham == maSanPham &&
                x.TrangThai &&
                x.MaDanhMucNavigation.TrangThai
            );
    }


    // ==========================================
    // 3. KIEM TRA KHACH HANG DA MUA SAN PHAM
    // ==========================================

    public async Task<bool> KiemTraDaMuaHangAsync(
        int maNguoiDung,
        int maSanPham)
    {
        if (maNguoiDung <= 0 || maSanPham <= 0)
            return false;

        return await _context.Set<ChiTietDonHang>()
            .AsNoTracking()
            .AnyAsync(x =>
                x.MaSanPham == maSanPham &&
                x.MaDonHangNavigation.MaNguoiDung
                    == maNguoiDung &&
                x.MaDonHangNavigation.MaTrangThai
                    == TrangThaiHoanThanh
            );
    }


    // ==========================================
    // 4. KIEM TRA DANH GIA TRUNG LAP
    // ==========================================

    public async Task<bool> KiemTraDaDanhGiaAsync(
        int maNguoiDung,
        int maSanPham)
    {
        return await _context.Set<DanhGium>()
            .AsNoTracking()
            .AnyAsync(x =>
                x.MaNguoiDung == maNguoiDung &&
                x.MaSanPham == maSanPham
            );
    }


    // ==========================================
    // 5. THONG KE DANH GIA MOT SAN PHAM
    // ==========================================

    public async Task<ThongKeDanhGiaViewModel>
        LayThongKeAsync(int maSanPham)
    {
        var thongKe = await _context.Set<DanhGium>()
            .AsNoTracking()
            .Where(x =>
                x.MaSanPham == maSanPham &&
                x.TrangThai
            )
            .GroupBy(x => x.MaSanPham)
            .Select(g => new ThongKeDanhGiaViewModel
            {
                MaSanPham = g.Key,

                TongDanhGia = g.Count(),

                DiemTrungBinh =
                    g.Average(x => (double)x.SoSao),

                Tong5Sao = g.Count(x => x.SoSao == 5),

                Tong4Sao = g.Count(x => x.SoSao == 4),

                Tong3Sao = g.Count(x => x.SoSao == 3),

                Tong2Sao = g.Count(x => x.SoSao == 2),

                Tong1Sao = g.Count(x => x.SoSao == 1)
            })
            .FirstOrDefaultAsync();

        thongKe ??= new ThongKeDanhGiaViewModel
        {
            MaSanPham = maSanPham
        };

        thongKe.DiemTrungBinh = Math.Round(
            thongKe.DiemTrungBinh, 1
        );

        return thongKe;
    }


    // ==========================================
    // 6. THONG KE NHIEU SAN PHAM
    // ==========================================

    public async Task<
        Dictionary<int, ThongKeDanhGiaViewModel>>
        LayThongKeNhieuSanPhamAsync(
            IEnumerable<int> maSanPhams)
    {
        var ids = maSanPhams
            .Where(x => x > 0)
            .Distinct()
            .ToList();

        if (ids.Count == 0)
        {
            return new Dictionary<
                int, ThongKeDanhGiaViewModel>();
        }

        var danhSach = await _context.Set<DanhGium>()
            .AsNoTracking()
            .Where(x =>
                ids.Contains(x.MaSanPham) &&
                x.TrangThai
            )
            .GroupBy(x => x.MaSanPham)
            .Select(g => new ThongKeDanhGiaViewModel
            {
                MaSanPham = g.Key,

                TongDanhGia = g.Count(),

                DiemTrungBinh =
                    g.Average(x => (double)x.SoSao),

                Tong5Sao = g.Count(x => x.SoSao == 5),

                Tong4Sao = g.Count(x => x.SoSao == 4),

                Tong3Sao = g.Count(x => x.SoSao == 3),

                Tong2Sao = g.Count(x => x.SoSao == 2),

                Tong1Sao = g.Count(x => x.SoSao == 1)
            })
            .ToListAsync();

        var ketQua = danhSach.ToDictionary(
            x => x.MaSanPham
        );

        foreach (var item in ketQua.Values)
        {
            item.DiemTrungBinh = Math.Round(
                item.DiemTrungBinh, 1
            );
        }

        foreach (var id in ids)
        {
            if (!ketQua.ContainsKey(id))
            {
                ketQua[id] =
                    new ThongKeDanhGiaViewModel
                    {
                        MaSanPham = id
                    };
            }
        }

        return ketQua;
    }


    // ==========================================
    // 7. CHUYEN DOI ENTITY SANG VIEWMODEL
    // ==========================================

    private IQueryable<DanhGiaItemViewModel>
        TaoTruyVanDanhGia(
            IQueryable<DanhGium> query,
            int? maNguoiDung)
    {
        return query.Select(x =>
            new DanhGiaItemViewModel
            {
                MaDanhGia = x.MaDanhGia,

                MaNguoiDung = x.MaNguoiDung,

                MaSanPham = x.MaSanPham,

                HoTen =
                    x.MaNguoiDungNavigation.HoTen,

                AnhDaiDien =
                    x.MaNguoiDungNavigation.AnhDaiDien,

                SoSao = x.SoSao,

                NoiDung = x.NoiDung,

                NgayDanhGia = x.NgayDanhGia,

                TrangThai = x.TrangThai,

                LaDanhGiaCuaToi =
                    maNguoiDung.HasValue &&
                    x.MaNguoiDung == maNguoiDung.Value,

                DaMuaHang =
                    _context.Set<ChiTietDonHang>()
                        .Any(ct =>
                            ct.MaSanPham == x.MaSanPham &&
                            ct.MaDonHangNavigation.MaNguoiDung
                                == x.MaNguoiDung &&
                            ct.MaDonHangNavigation.MaTrangThai
                                == TrangThaiHoanThanh
                        )
            });
    }


    // ==========================================
    // 8. LAY DANH SACH DANH GIA SAN PHAM
    // ==========================================

    public async Task<DanhGiaViewModel>
        LayDanhSachAsync(
            int maSanPham,
            int? maNguoiDung = null,
            int? locSoSao = null,
            string sapXep = "moi-nhat",
            int page = 1,
            int pageSize = 5)
    {
        page = Math.Max(1, page);

        pageSize = Math.Clamp(pageSize, 1, 50);

        if (locSoSao.HasValue &&
            (locSoSao.Value < 1 || locSoSao.Value > 5))
        {
            locSoSao = null;
        }

        sapXep = sapXep switch
        {
            "cu-nhat" => "cu-nhat",
            "sao-cao" => "sao-cao",
            "sao-thap" => "sao-thap",
            _ => "moi-nhat"
        };

        var sanPham = await _context.Set<SanPham>()
            .AsNoTracking()
            .Where(x => x.MaSanPham == maSanPham)
            .Select(x => new
            {
                x.MaSanPham,
                x.TenSanPham,

                DangBan =
                    x.TrangThai &&
                    x.MaDanhMucNavigation.TrangThai
            })
            .FirstOrDefaultAsync();

        var model = new DanhGiaViewModel
        {
            MaSanPham = maSanPham,

            TenSanPham =
                sanPham?.TenSanPham ?? string.Empty,

            DaDangNhap = maNguoiDung.HasValue,

            LocSoSao = locSoSao,

            SapXep = sapXep,

            TrangHienTai = page,

            KichThuocTrang = pageSize
        };

        if (sanPham == null)
        {
            model.ThongBao = "Sản phẩm không tồn tại.";

            return model;
        }


        // THONG KE TAT CA DANH GIA DANG HIEN THI

        var thongKe = await LayThongKeAsync(maSanPham);

        model.DiemTrungBinh = thongKe.DiemTrungBinh;

        model.TongDanhGia = thongKe.TongDanhGia;

        model.Tong5Sao = thongKe.Tong5Sao;

        model.Tong4Sao = thongKe.Tong4Sao;

        model.Tong3Sao = thongKe.Tong3Sao;

        model.Tong2Sao = thongKe.Tong2Sao;

        model.Tong1Sao = thongKe.Tong1Sao;


        // DANH SACH DANH GIA CONG KHAI

        var query = _context.Set<DanhGium>()
            .AsNoTracking()
            .Where(x =>
                x.MaSanPham == maSanPham &&
                x.TrangThai
            );

        if (locSoSao.HasValue)
        {
            query = query.Where(
                x => x.SoSao == locSoSao.Value
            );
        }

        model.TongKetQua = await query.CountAsync();

        var tongSoTrang = Math.Max(
            1,
            (int)Math.Ceiling(
                (double)model.TongKetQua / pageSize
            )
        );

        page = Math.Min(page, tongSoTrang);

        model.TrangHienTai = page;


        // SAP XEP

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


        // PHAN TRANG

        model.DanhGias = await TaoTruyVanDanhGia(
                query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize),
                maNguoiDung
            )
            .ToListAsync();


        // KIEM TRA QUYEN DANH GIA

        if (!maNguoiDung.HasValue)
        {
            model.ThongBao =
                "Vui lòng đăng nhập để đánh giá sản phẩm.";

            return model;
        }

        var laKhachHang =
            await KiemTraKhachHangAsync(
                maNguoiDung.Value
            );

        if (!laKhachHang)
        {
            model.ThongBao =
                "Chức năng đánh giá dành cho khách hàng.";

            return model;
        }

        model.DaMuaHang =
            await KiemTraDaMuaHangAsync(
                maNguoiDung.Value,
                maSanPham
            );


        // LAY DANH GIA CUA KHACH HANG HIEN TAI
        // BAO GOM CA DANH GIA DA BI AN

        model.DanhGiaCuaToi =
            await TaoTruyVanDanhGia(
                _context.Set<DanhGium>()
                    .AsNoTracking()
                    .Where(x =>
                        x.MaSanPham == maSanPham &&
                        x.MaNguoiDung == maNguoiDung.Value
                    ),
                maNguoiDung
            )
            .FirstOrDefaultAsync();

        model.DaDanhGia =
            model.DanhGiaCuaToi != null;

        model.CoTheDanhGia =
            sanPham.DangBan &&
            model.DaMuaHang &&
            !model.DaDanhGia;

        if (!sanPham.DangBan)
        {
            model.ThongBao =
                "Sản phẩm đã ngừng kinh doanh.";
        }
        else if (!model.DaMuaHang)
        {
            model.ThongBao =
                "Bạn cần hoàn thành đơn hàng có sản phẩm này để đánh giá.";
        }
        else if (model.DaDanhGia)
        {
            model.ThongBao =
                model.DanhGiaCuaToi!.TrangThai
                    ? "Bạn đã đánh giá sản phẩm này."
                    : "Đánh giá của bạn đang bị ẩn.";
        }
        else
        {
            model.ThongBao =
                "Bạn có thể đánh giá sản phẩm này.";
        }

        return model;
    }


    // ==========================================
    // 9. KIEM TRA DU LIEU DANH GIA
    // ==========================================

    private string? KiemTraDuLieu(
        DanhGiaRequestViewModel model)
    {
        if (model.MaSanPham <= 0)
        {
            return "Sản phẩm không hợp lệ.";
        }

        if (model.SoSao < 1 || model.SoSao > 5)
        {
            return "Số sao phải nằm trong khoảng từ 1 đến 5.";
        }

        if (model.NoiDung != null &&
            model.NoiDung.Length > 2000)
        {
            return "Nội dung không được vượt quá 2000 ký tự.";
        }

        return null;
    }


    // ==========================================
    // 10. TAO KET QUA THAT BAI
    // ==========================================

    private DanhGiaResultViewModel TaoLoi(
        int maSanPham,
        string message)
    {
        return new DanhGiaResultViewModel
        {
            Success = false,

            MaSanPham = maSanPham,

            Message = message
        };
    }


    // ==========================================
    // 11. TAO KET QUA THANH CONG
    // ==========================================

    private async Task<DanhGiaResultViewModel>
        TaoKetQuaAsync(
            int maSanPham,
            long? maDanhGia,
            string message,
            bool daDanhGia,
            bool coTheDanhGia)
    {
        var thongKe = await LayThongKeAsync(maSanPham);

        return new DanhGiaResultViewModel
        {
            Success = true,

            Message = message,

            MaDanhGia = maDanhGia,

            MaSanPham = maSanPham,

            DiemTrungBinh = thongKe.DiemTrungBinh,

            TongDanhGia = thongKe.TongDanhGia,

            DaDanhGia = daDanhGia,

            CoTheDanhGia = coTheDanhGia
        };
    }


    // ==========================================
    // 12. THEM DANH GIA MOI
    // ==========================================

    public async Task<DanhGiaResultViewModel>
        ThemAsync(
            int maNguoiDung,
            DanhGiaRequestViewModel model)
    {
        var loi = KiemTraDuLieu(model);

        if (loi != null)
        {
            return TaoLoi(model.MaSanPham, loi);
        }

        if (!await KiemTraKhachHangAsync(maNguoiDung))
        {
            return TaoLoi(
                model.MaSanPham,
                "Tài khoản khách hàng không hợp lệ."
            );
        }

        if (!await KiemTraSanPhamAsync(model.MaSanPham))
        {
            return TaoLoi(
                model.MaSanPham,
                "Sản phẩm không tồn tại hoặc đã ngừng bán."
            );
        }

        if (!await KiemTraDaMuaHangAsync(
                maNguoiDung,
                model.MaSanPham))
        {
            return TaoLoi(
                model.MaSanPham,
                "Bạn chưa hoàn thành đơn hàng có sản phẩm này."
            );
        }

        if (await KiemTraDaDanhGiaAsync(
                maNguoiDung,
                model.MaSanPham))
        {
            return TaoLoi(
                model.MaSanPham,
                "Bạn đã đánh giá sản phẩm này."
            );
        }

        var danhGia = new DanhGium
        {
            MaNguoiDung = maNguoiDung,

            MaSanPham = model.MaSanPham,

            SoSao = model.SoSao,

            NoiDung =
                string.IsNullOrWhiteSpace(model.NoiDung)
                    ? null
                    : model.NoiDung.Trim(),

            NgayDanhGia = DateTime.Now,

            TrangThai = true
        };

        _context.Set<DanhGium>().Add(danhGia);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlEx &&
                  (sqlEx.Number == 2601 ||
                   sqlEx.Number == 2627))
        {
            _context.Entry(danhGia).State =
                EntityState.Detached;

            return TaoLoi(
                model.MaSanPham,
                "Bạn đã đánh giá sản phẩm này."
            );
        }

        return await TaoKetQuaAsync(
            model.MaSanPham,
            danhGia.MaDanhGia,
            "Gửi đánh giá thành công.",
            true,
            false
        );
    }


    // ==========================================
    // 13. CAP NHAT DANH GIA
    // ==========================================

    public async Task<DanhGiaResultViewModel>
        CapNhatAsync(
            int maNguoiDung,
            DanhGiaRequestViewModel model)
    {
        var loi = KiemTraDuLieu(model);

        if (loi != null)
        {
            return TaoLoi(model.MaSanPham, loi);
        }

        if (!await KiemTraKhachHangAsync(maNguoiDung))
        {
            return TaoLoi(
                model.MaSanPham,
                "Tài khoản khách hàng không hợp lệ."
            );
        }

        if (!await KiemTraDaMuaHangAsync(
                maNguoiDung,
                model.MaSanPham))
        {
            return TaoLoi(
                model.MaSanPham,
                "Bạn không đủ điều kiện đánh giá sản phẩm."
            );
        }

        var danhGia = await _context.Set<DanhGium>()
            .FirstOrDefaultAsync(x =>
                x.MaNguoiDung == maNguoiDung &&
                x.MaSanPham == model.MaSanPham
            );

        if (danhGia == null)
        {
            return TaoLoi(
                model.MaSanPham,
                "Không tìm thấy đánh giá của bạn."
            );
        }

        danhGia.SoSao = model.SoSao;

        danhGia.NoiDung =
            string.IsNullOrWhiteSpace(model.NoiDung)
                ? null
                : model.NoiDung.Trim();

        danhGia.NgayDanhGia = DateTime.Now;

        // KHONG TU DONG DOI TRANG THAI
        // NEU ADMIN DA AN DANH GIA

        await _context.SaveChangesAsync();

        var message = danhGia.TrangThai
            ? "Cập nhật đánh giá thành công."
            : "Đã cập nhật nội dung. Đánh giá vẫn đang bị ẩn.";

        return await TaoKetQuaAsync(
            model.MaSanPham,
            danhGia.MaDanhGia,
            message,
            true,
            false
        );
    }


    // ==========================================
    // 14. XOA DANH GIA CUA KHACH HANG
    // ==========================================

    public async Task<DanhGiaResultViewModel>
        XoaAsync(
            int maNguoiDung,
            int maSanPham)
    {
        if (!await KiemTraKhachHangAsync(maNguoiDung))
        {
            return TaoLoi(
                maSanPham,
                "Tài khoản khách hàng không hợp lệ."
            );
        }

        var danhGia = await _context.Set<DanhGium>()
            .FirstOrDefaultAsync(x =>
                x.MaNguoiDung == maNguoiDung &&
                x.MaSanPham == maSanPham
            );

        if (danhGia == null)
        {
            return TaoLoi(
                maSanPham,
                "Không tìm thấy đánh giá của bạn."
            );
        }

        // KHONG CHO XOA DANH GIA DA BI ADMIN AN
        // DE TRANH XOA ROI TAO LAI NHAM VUOT KIEM DUYET

        if (!danhGia.TrangThai)
        {
            return TaoLoi(
                maSanPham,
                "Đánh giá đang bị ẩn. Vui lòng liên hệ quản trị viên."
            );
        }

        var soDong = await _context.Set<DanhGium>()
            .Where(x =>
                x.MaDanhGia == danhGia.MaDanhGia &&
                x.MaNguoiDung == maNguoiDung &&
                x.TrangThai
            )
            .ExecuteDeleteAsync();

        _context.Entry(danhGia).State =
            EntityState.Detached;

        if (soDong == 0)
        {
            return TaoLoi(
                maSanPham,
                "Đánh giá đã thay đổi. Vui lòng tải lại trang."
            );
        }

        var coTheDanhGia =
            await KiemTraSanPhamAsync(maSanPham) &&
            await KiemTraDaMuaHangAsync(
                maNguoiDung,
                maSanPham
            );

        return await TaoKetQuaAsync(
            maSanPham,
            null,
            "Đã xóa đánh giá thành công.",
            false,
            coTheDanhGia
        );
    }


    // ==========================================
    // 15. DANH SACH QUAN LY DANH GIA ADMIN
    // ==========================================

    public async Task<QuanLyDanhGiaViewModel>
        LayDanhSachAdminAsync(
            string? keyword = null,
            int? soSao = null,
            bool? trangThai = null,
            int page = 1,
            int pageSize = 10)
    {
        page = Math.Max(1, page);

        pageSize = Math.Clamp(pageSize, 1, 50);

        keyword = keyword?.Trim();

        if (soSao.HasValue &&
            (soSao.Value < 1 || soSao.Value > 5))
        {
            soSao = null;
        }

        var query = _context.Set<DanhGium>()
            .AsNoTracking();

        var model = new QuanLyDanhGiaViewModel
        {
            Keyword = keyword,

            SoSao = soSao,

            TrangThai = trangThai,

            TrangHienTai = page,

            KichThuocTrang = pageSize
        };


        // THONG KE TONG QUAN

        model.TongDanhGia = await query.CountAsync();

        model.TongDangHienThi = await query
            .CountAsync(x => x.TrangThai);

        model.TongDaAn = await query
            .CountAsync(x => !x.TrangThai);

        model.DiemTrungBinh = Math.Round(
            await query
                .Where(x => x.TrangThai)
                .AverageAsync(x => (double?)x.SoSao)
                ?? 0,
            1
        );


        // TIM KIEM

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(x =>
                x.MaNguoiDungNavigation.HoTen
                    .Contains(keyword) ||

                x.MaSanPhamNavigation.TenSanPham
                    .Contains(keyword) ||

                (x.NoiDung != null &&
                 x.NoiDung.Contains(keyword))
            );
        }


        // LOC SO SAO

        if (soSao.HasValue)
        {
            query = query.Where(
                x => x.SoSao == soSao.Value
            );
        }


        // LOC TRANG THAI

        if (trangThai.HasValue)
        {
            query = query.Where(
                x => x.TrangThai == trangThai.Value
            );
        }


        // PHAN TRANG

        model.TongKetQua = await query.CountAsync();

        var tongSoTrang = Math.Max(
            1,
            (int)Math.Ceiling(
                (double)model.TongKetQua / pageSize
            )
        );

        page = Math.Min(page, tongSoTrang);

        model.TrangHienTai = page;

        model.DanhGias = await query
            .OrderByDescending(x => x.NgayDanhGia)
            .ThenByDescending(x => x.MaDanhGia)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new QuanLyDanhGiaItemViewModel
            {
                MaDanhGia = x.MaDanhGia,

                MaNguoiDung = x.MaNguoiDung,

                MaSanPham = x.MaSanPham,

                HoTen =
                    x.MaNguoiDungNavigation.HoTen,

                AnhDaiDien =
                    x.MaNguoiDungNavigation.AnhDaiDien,

                TenSanPham =
                    x.MaSanPhamNavigation.TenSanPham,

                HinhAnhSanPham =
                    x.MaSanPhamNavigation.HinhAnh,

                SoSao = x.SoSao,

                NoiDung = x.NoiDung,

                NgayDanhGia = x.NgayDanhGia,

                TrangThai = x.TrangThai,

                DaMuaHang =
                    _context.Set<ChiTietDonHang>()
                        .Any(ct =>
                            ct.MaSanPham == x.MaSanPham &&
                            ct.MaDonHangNavigation.MaNguoiDung
                                == x.MaNguoiDung &&
                            ct.MaDonHangNavigation.MaTrangThai
                                == TrangThaiHoanThanh
                        )
            })
            .ToListAsync();

        return model;
    }


    // ==========================================
    // 16. ADMIN AN HOAC HIEN THI DANH GIA
    // ==========================================

    public async Task<DanhGiaResultViewModel>
        CapNhatTrangThaiAsync(
            long maDanhGia,
            bool trangThai)
    {
        var danhGia = await _context.Set<DanhGium>()
            .FirstOrDefaultAsync(
                x => x.MaDanhGia == maDanhGia
            );

        if (danhGia == null)
        {
            return TaoLoi(
                0,
                "Không tìm thấy đánh giá."
            );
        }

        danhGia.TrangThai = trangThai;

        await _context.SaveChangesAsync();

        return await TaoKetQuaAsync(
            danhGia.MaSanPham,
            danhGia.MaDanhGia,
            trangThai
                ? "Đã hiển thị đánh giá."
                : "Đã ẩn đánh giá.",
            true,
            false
        );
    }
}