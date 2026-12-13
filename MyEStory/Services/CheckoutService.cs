using Microsoft.EntityFrameworkCore;
using MyEStory.Data;
using MyEStory.Models.Entities;
using MyEStory.Models.ViewModels;
using System.Data;

namespace MyEStory.Services;

public class CheckoutService : ICheckoutService
{
    private readonly ApplicationDbContext _context;
    private readonly ICartService _cartService;
    private readonly ILogger<CheckoutService> _logger;

    private const decimal PHI_VAN_CHUYEN = 30000m;

    private const int TRANG_THAI_CHO_XAC_NHAN = 1;

    public CheckoutService(
        ApplicationDbContext context,
        ICartService cartService,
        ILogger<CheckoutService> logger)
    {
        _context = context;
        _cartService = cartService;
        _logger = logger;
    }


    // ==========================================
    // 1. LAY THONG TIN TRANG DAT HANG
    // ==========================================

    public async Task<CheckoutViewModel> GetCheckoutAsync(
        int maNguoiDung)
    {
        var model = new CheckoutViewModel();

        var nguoiDung = await _context.Set<NguoiDung>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.MaNguoiDung == maNguoiDung &&
                x.TrangThai);

        if (nguoiDung == null)
        {
            throw new InvalidOperationException(
                "Tài khoản không hợp lệ.");
        }

        model.TenNguoiNhan = nguoiDung.HoTen;

        model.SoDienThoai =
            nguoiDung.SoDienThoai ?? string.Empty;


        // LAY DIA CHI DA LUU

        var diaChi = await _context.Set<DiaChi>()
            .AsNoTracking()
            .Where(x => x.MaNguoiDung == maNguoiDung)
            .OrderByDescending(x => x.MacDinh)
            .FirstOrDefaultAsync();

        if (diaChi != null)
        {
            model.TenNguoiNhan = diaChi.TenNguoiNhan;
            model.SoDienThoai = diaChi.SoDienThoai;
            model.TinhThanh = diaChi.TinhThanh;
            model.PhuongXa = diaChi.PhuongXa;
            model.DiaChiChiTiet = diaChi.DiaChiChiTiet;
        }


        // LAY SAN PHAM DA CHON TRONG GIO HANG

        var cart = await _cartService.GetCartAsync();

        if (!cart.CoTheDatHang)
        {
            return model;
        }

        model.Items = cart.Items
            .Where(x => x.DuocChon && x.HopLe)
            .Select(x => new CheckoutItemViewModel
            {
                MaSanPham = x.MaSanPham,
                TenSanPham = x.TenSanPham,
                HinhAnh = x.HinhAnh,
                SoLuong = x.SoLuong,
                SoLuongTon = x.SoLuongTon,
                DonGia = x.DonGia,
                GiaBan = x.GiaBan
            })
            .ToList();

        model.PhiVanChuyen =
            model.Items.Count > 0
                ? PHI_VAN_CHUYEN
                : 0;

        return model;
    }


    // ==========================================
    // 2. KIEM TRA MA GIAM GIA
    // ==========================================

    public async Task<VoucherResultViewModel>
        ValidateVoucherAsync(
            string? maGiamGia,
            decimal tongTienHang)
    {
        if (string.IsNullOrWhiteSpace(maGiamGia))
        {
            return new VoucherResultViewModel
            {
                Success = true,
                Message = "Chưa áp dụng mã giảm giá.",
                TienGiamGia = 0
            };
        }

        var code = maGiamGia.Trim().ToUpper();

        var voucher = await _context.Set<MaGiamGium>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TenMaGiamGia == code);

        return CalculateVoucher(
            voucher,
            tongTienHang);
    }


    // ==========================================
    // 3. TINH GIA TRI VOUCHER
    // ==========================================

    private static VoucherResultViewModel CalculateVoucher(
        MaGiamGium? voucher,
        decimal tongTienHang)
    {
        var now = DateTime.Now;

        if (voucher == null)
        {
            return VoucherError(
                "Mã giảm giá không tồn tại.");
        }

        if (!voucher.TrangThai)
        {
            return VoucherError(
                "Mã giảm giá đã ngừng hoạt động.");
        }

        if (now < voucher.NgayBatDau)
        {
            return VoucherError(
                "Mã giảm giá chưa đến thời gian sử dụng.");
        }

        if (now >= voucher.NgayKetThuc)
        {
            return VoucherError(
                "Mã giảm giá đã hết hạn.");
        }

        if (voucher.SoLuong <= 0)
        {
            return VoucherError(
                "Mã giảm giá đã hết lượt sử dụng.");
        }

        if (tongTienHang < voucher.DonHangToiThieu)
        {
            return VoucherError(
                $"Đơn hàng phải từ " +
                $"{voucher.DonHangToiThieu:N0} đ.");
        }

        decimal tienGiam;

        if (voucher.LoaiGiamGia == "PhanTram")
        {
            tienGiam = tongTienHang
                * voucher.GiaTriGiam / 100m;

            if (voucher.GiamToiDa.HasValue)
            {
                tienGiam = Math.Min(
                    tienGiam,
                    voucher.GiamToiDa.Value);
            }
        }
        else if (voucher.LoaiGiamGia == "SoTien")
        {
            tienGiam = voucher.GiaTriGiam;
        }
        else
        {
            return VoucherError(
                "Loại mã giảm giá không hợp lệ.");
        }

        tienGiam = Math.Max(
            0,
            Math.Min(tienGiam, tongTienHang));

        tienGiam = Math.Round(
            tienGiam,
            2,
            MidpointRounding.AwayFromZero);

        return new VoucherResultViewModel
        {
            Success = true,
            Message = "Áp dụng mã giảm giá thành công.",
            MaVoucher = voucher.MaVoucher,
            TienGiamGia = tienGiam
        };
    }


    private static VoucherResultViewModel VoucherError(
        string message)
    {
        return new VoucherResultViewModel
        {
            Success = false,
            Message = message,
            TienGiamGia = 0
        };
    }


    // ==========================================
    // 4. TAO DON HANG
    // ==========================================

    public async Task<CheckoutResultViewModel> PlaceOrderAsync(
        int maNguoiDung,
        CheckoutViewModel model)
    {
        if (model.PhuongThucThanhToan != "COD" &&
            model.PhuongThucThanhToan != "PayPal" &&
            model.PhuongThucThanhToan != "VNPay")
        {
            return OrderError(
                "Phương thức thanh toán không hợp lệ.");
        }


        // KIEM TRA TOKEN VA DON HANG DA TON TAI
        if (!Guid.TryParseExact(model.CheckoutToken, "N", out _))
        {
            return OrderError("Token đặt hàng không hợp lệ.");
        }

        var ketQuaCu = await FindExistingOrderAsync(
            maNguoiDung, model.CheckoutToken!);

        if (ketQuaCu != null)
        {
            return ketQuaCu;
        }

        // LAY GIO HANG TU SESSION

        var cart = await _cartService.GetCartAsync();

        if (!cart.CoTheDatHang)
        {
            return OrderError(
                "Giỏ hàng không đủ điều kiện đặt hàng.");
        }

        var selectedItems = cart.Items
            .Where(x => x.DuocChon)
            .OrderBy(x => x.MaSanPham)
            .ToList();

        if (selectedItems.Count == 0)
        {
            return OrderError(
                "Bạn chưa chọn sản phẩm đặt mua.");
        }

        if (selectedItems.Any(x =>
            !x.HopLe || x.SoLuong <= 0))
        {
            return OrderError(
                "Giỏ hàng có sản phẩm không hợp lệ.");
        }


        // BAT DAU TRANSACTION

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            // KIEM TRA LAI TOKEN TRONG TRANSACTION
            ketQuaCu = await FindExistingOrderAsync(
                maNguoiDung, model.CheckoutToken!);

            if (ketQuaCu != null)
            {
                await transaction.CommitAsync();
                return ketQuaCu;
            }

            var now = DateTime.Now;


            // ==================================
            // 4.1 KIEM TRA KHACH HANG
            // ==================================

            var nguoiDung =
                await _context.Set<NguoiDung>()
                    .FirstOrDefaultAsync(x =>
                        x.MaNguoiDung == maNguoiDung &&
                        x.TrangThai);

            if (nguoiDung == null)
            {
                throw new InvalidOperationException(
                    "Tài khoản không hợp lệ.");
            }


            // ==================================
            // 4.2 KIEM TRA SAN PHAM VA TON KHO
            // ==================================

            var danhSachChiTiet =
                new List<ChiTietDonHang>();

            decimal tongTienHang = 0;

            foreach (var item in selectedItems)
            {
                var sanPham =
                    await _context.Set<SanPham>()
                        .Include(x => x.TonKho)
                        .Include(x => x.MaDanhMucNavigation)
                        .FirstOrDefaultAsync(x =>
                            x.MaSanPham == item.MaSanPham);

                if (sanPham == null ||
                    !sanPham.TrangThai ||
                    !sanPham.MaDanhMucNavigation.TrangThai)
                {
                    throw new InvalidOperationException(
                        $"Sản phẩm {item.TenSanPham} " +
                        "không còn được kinh doanh.");
                }

                var tonKho = sanPham.TonKho;

                if (tonKho == null ||
                    tonKho.SoLuongTon < item.SoLuong)
                {
                    throw new InvalidOperationException(
                        $"Sản phẩm {sanPham.TenSanPham} " +
                        "không đủ tồn kho.");
                }


                // TINH GIA BAN TU DATABASE

                decimal donGia = sanPham.DonGia;

                decimal giaBan = donGia;

                if (sanPham.GiaKhuyenMai.HasValue &&
                    sanPham.GiaKhuyenMai.Value >= 0 &&
                    sanPham.GiaKhuyenMai.Value < donGia)
                {
                    giaBan =
                        sanPham.GiaKhuyenMai.Value;
                }

                if (giaBan != item.GiaBan)
                {
                    throw new InvalidOperationException(
                        $"Giá sản phẩm {sanPham.TenSanPham} " +
                        "đã thay đổi. Vui lòng kiểm tra lại.");
                }

                decimal giamGia = donGia - giaBan;

                decimal thanhTien =
                    giaBan * item.SoLuong;

                tongTienHang += thanhTien;


                // TAO CHI TIET DON HANG

                danhSachChiTiet.Add(
                    new ChiTietDonHang
                    {
                        MaSanPham = sanPham.MaSanPham,
                        SoLuong = item.SoLuong,
                        DonGia = donGia,
                        GiamGia = giamGia
                    });


                // TRU TON KHO

                tonKho.SoLuongTon -= item.SoLuong;

                tonKho.NgayCapNhat = now;
            }


            // ==================================
            // 4.3 KIEM TRA VOUCHER
            // ==================================

            MaGiamGium? voucher = null;

            decimal tienGiamGia = 0;

            if (!string.IsNullOrWhiteSpace(model.MaGiamGia))
            {
                var code =
                    model.MaGiamGia.Trim().ToUpper();

                voucher =
                    await _context.Set<MaGiamGium>()
                        .FirstOrDefaultAsync(x =>
                            x.TenMaGiamGia == code);

                var voucherResult =
                    CalculateVoucher(
                        voucher,
                        tongTienHang);

                if (!voucherResult.Success)
                {
                    throw new InvalidOperationException(
                        voucherResult.Message);
                }

                tienGiamGia =
                    voucherResult.TienGiamGia;
            }


            // ==================================
            // 4.4 TINH TONG THANH TOAN
            // ==================================

            decimal phiVanChuyen =
                PHI_VAN_CHUYEN;

            decimal tongThanhToan =
                tongTienHang
                + phiVanChuyen
                - tienGiamGia;


            // ==================================
            // 4.5 TAO DON HANG
            // ==================================

            var donHang = new DonHang
            {
                MaNguoiDung = maNguoiDung,

                MaTrangThai =
                    TRANG_THAI_CHO_XAC_NHAN,

                NgayDat = now,

                TenNguoiNhan =
                    model.TenNguoiNhan.Trim(),

                SoDienThoai =
                    model.SoDienThoai.Trim(),

                DiaChiGiaoHang =
                    $"{model.DiaChiChiTiet.Trim()}, " +
                    $"{model.PhuongXa.Trim()}, " +
                    $"{model.TinhThanh.Trim()}",

                TongTienHang = tongTienHang,

                PhiVanChuyen = phiVanChuyen,

                TienGiamGia = tienGiamGia,

                GhiChu = model.GhiChu?.Trim(),
                CheckoutToken = model.CheckoutToken,
            };

            _context.Set<DonHang>().Add(donHang);

            await _context.SaveChangesAsync();


            // ==================================
            // 4.6 LUU CHI TIET DON HANG
            // ==================================

            foreach (var chiTiet in danhSachChiTiet)
            {
                chiTiet.MaDonHang =
                    donHang.MaDonHang;

                _context.Set<ChiTietDonHang>()
                    .Add(chiTiet);
            }


            // ==================================
            // 4.7 GHI NHAN SU DUNG VOUCHER
            // ==================================

            if (voucher != null)
            {
                voucher.SoLuong -= 1;

                var suDungVoucher =
                    new SuDungMaGiamGium
                    {
                        MaVoucher = voucher.MaVoucher,

                        MaNguoiDung = maNguoiDung,

                        MaDonHang = donHang.MaDonHang,

                        NgaySuDung = now
                    };

                _context.Set<SuDungMaGiamGium>()
                    .Add(suDungVoucher);
            }


            // ==================================
            // 4.8 TAO THONG TIN THANH TOAN
            // ==================================

            var thanhToan = new ThanhToan
            {
                MaDonHang = donHang.MaDonHang,

                PhuongThuc = model.PhuongThucThanhToan,
                SoTien = tongThanhToan,
                TrangThai = "Chờ thanh toán",

                MaGiaoDich = null,

                NgayThanhToan = null,

                PayPalOrderId = null,

                SoTienNgoaiTe = null,

                LoaiTienTe = null,

                TyGia = null
            };

            _context.Set<ThanhToan>()
                .Add(thanhToan);


            // ==================================
            // 4.9 LUU DIA CHI NEU DUOC CHON
            // ==================================

            if (model.LuuDiaChi)
            {
                var diaChi =
                    await _context.Set<DiaChi>()
                        .FirstOrDefaultAsync(x =>
                            x.MaNguoiDung == maNguoiDung);

                if (diaChi == null)
                {
                    diaChi = new DiaChi
                    {
                        MaNguoiDung = maNguoiDung
                    };

                    _context.Set<DiaChi>()
                        .Add(diaChi);
                }

                diaChi.TenNguoiNhan =
                    model.TenNguoiNhan.Trim();

                diaChi.SoDienThoai =
                    model.SoDienThoai.Trim();

                diaChi.TinhThanh =
                    model.TinhThanh.Trim();

                diaChi.PhuongXa =
                    model.PhuongXa.Trim();

                diaChi.DiaChiChiTiet =
                    model.DiaChiChiTiet.Trim();

                diaChi.MacDinh = true;
            }


            // ==================================
            // 4.10 LUU VA COMMIT TRANSACTION
            // ==================================

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new CheckoutResultViewModel
            {
                Success = true,

                Message = "Đặt hàng thành công.",

                MaDonHang = donHang.MaDonHang,

                PhuongThucThanhToan =
                    model.PhuongThucThanhToan,

                TongThanhToan = tongThanhToan,

                SanPhamDaMua = selectedItems
                    .Select(x => x.MaSanPham)
                    .ToList()
            };
        }

        catch (InvalidOperationException ex)
        {
            await transaction.RollbackAsync();

            _context.ChangeTracker.Clear();

            return OrderError(ex.Message);
        }

        catch (Exception ex)
        {
            try
            {
                await transaction.RollbackAsync();
            }
            catch (Exception rollbackEx)
            {
                _logger.LogWarning(rollbackEx,
                    "Không thể rollback transaction đặt hàng.");
            }

            await transaction.DisposeAsync();
            _context.ChangeTracker.Clear();

            // KIEM TRA DON HANG SAU LOI UNIQUE INDEX / DEADLOCK
            try
            {
                ketQuaCu = await FindExistingOrderAsync(
                    maNguoiDung, model.CheckoutToken!);

                if (ketQuaCu != null)
                {
                    return ketQuaCu;
                }
            }
            catch (Exception lookupEx)
            {
                _logger.LogWarning(lookupEx,
                    "Không thể kiểm tra lại token đặt hàng.");
            }

            _logger.LogError(ex,
                "Lỗi tạo đơn hàng của người dùng {UserId}",
                maNguoiDung);

            return OrderError(
                "Không thể tạo đơn hàng. " +
                "Vui lòng kiểm tra và thử lại.");
        }
    }


    // TIM DON HANG DA TAO THEO TOKEN VA CHU SO HUU
    private async Task<CheckoutResultViewModel?> FindExistingOrderAsync(
        int maNguoiDung, string token)
    {
        var donHang = await _context.Set<DonHang>()
            .AsNoTracking()
            .Include(x => x.ThanhToans)
            .FirstOrDefaultAsync(x =>
                x.MaNguoiDung == maNguoiDung &&
                x.CheckoutToken == token);

        if (donHang == null)
        {
            return null;
        }

        var thanhToan = donHang.ThanhToans
            .OrderByDescending(x => x.MaThanhToan)
            .FirstOrDefault();

        if (thanhToan == null)
        {
            return OrderError("Không tìm thấy thông tin thanh toán.");
        }

        return new CheckoutResultViewModel
        {
            Success = true,
            Message = "Đơn hàng đã được tạo trước đó.",
            MaDonHang = donHang.MaDonHang,
            PhuongThucThanhToan = thanhToan.PhuongThuc,
            TongThanhToan = thanhToan.SoTien,
            SanPhamDaMua = new List<int>()
        };
    }


    // ==========================================
    // 5. TRA VE LOI DAT HANG
    // ==========================================

    private static CheckoutResultViewModel OrderError(
        string message)
    {
        return new CheckoutResultViewModel
        {
            Success = false,
            Message = message
        };
    }
}