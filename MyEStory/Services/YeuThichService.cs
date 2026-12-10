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

public class YeuThichService : IYeuThichService
{
	private readonly ApplicationDbContext _context;

	public YeuThichService(
		ApplicationDbContext context)
	{
		_context = context;
	}


	// ==========================================
	// 1. LAY DANH SACH SAN PHAM YEU THICH
	// ==========================================

	public async Task<YeuThichViewModel> LayDanhSachAsync(
		int maNguoiDung,
		string? keyword = null,
		string sapXep = "moi-nhat",
		int page = 1,
		int pageSize = 12)
	{
		// CHUAN HOA THAM SO

		page = Math.Max(1, page);

		pageSize = Math.Clamp(pageSize, 1, 48);

		keyword = keyword?.Trim();

		sapXep = sapXep?.Trim().ToLowerInvariant()
			?? "moi-nhat";

		if (sapXep != "moi-nhat"
			&& sapXep != "cu-nhat"
			&& sapXep != "gia-tang"
			&& sapXep != "gia-giam"
			&& sapXep != "ten-az"
			&& sapXep != "ten-za")
		{
			sapXep = "moi-nhat";
		}

		var model = new YeuThichViewModel
		{
			Keyword = keyword,
			SapXep = sapXep,
			TrangHienTai = page,
			KichThuocTrang = pageSize
		};

		if (maNguoiDung <= 0)
		{
			return model;
		}


		// TRUY VAN THEO TAI KHOAN

		var query = _context
			.Set<SanPhamYeuThich>()
			.AsNoTracking()
			.Where(x =>
				x.MaNguoiDung == maNguoiDung)
			.Select(x =>
				new SanPhamYeuThichItemViewModel
				{
					MaYeuThich = x.MaYeuThich,

					MaSanPham = x.MaSanPham,

					MaDanhMuc =
						x.MaSanPhamNavigation.MaDanhMuc,

					TenSanPham =
						x.MaSanPhamNavigation.TenSanPham,

					TenDanhMuc =
						x.MaSanPhamNavigation
							.MaDanhMucNavigation
							.TenDanhMuc,

					HinhAnh =
						x.MaSanPhamNavigation.HinhAnh,

					DonGia =
						x.MaSanPhamNavigation.DonGia,

					GiaKhuyenMai =
						x.MaSanPhamNavigation.GiaKhuyenMai,

					SoLuongTon =
						x.MaSanPhamNavigation.TonKho != null
							? x.MaSanPhamNavigation
								.TonKho.SoLuongTon
							: 0,

					SoLuotXem =
						x.MaSanPhamNavigation.SoLuotXem,

					TrangThaiSanPham =
						x.MaSanPhamNavigation.TrangThai,

					TrangThaiDanhMuc =
						x.MaSanPhamNavigation
							.MaDanhMucNavigation.TrangThai,

					NgayThem = x.NgayThem
				});


		// ======================================
		// THONG KE TOAN BO DANH SACH
		// ======================================

		model.TongYeuThich =
			await query.CountAsync();

		model.TongConHang =
			await query.CountAsync(x =>
				x.TrangThaiSanPham
				&& x.TrangThaiDanhMuc
				&& x.SoLuongTon > 0);

		model.TongHetHang =
			await query.CountAsync(x =>
				x.TrangThaiSanPham
				&& x.TrangThaiDanhMuc
				&& x.SoLuongTon <= 0);

		model.TongNgungBan =
			await query.CountAsync(x =>
				!x.TrangThaiSanPham
				|| !x.TrangThaiDanhMuc);

		model.TongKhuyenMai =
			await query.CountAsync(x =>
				x.TrangThaiSanPham
				&& x.TrangThaiDanhMuc
				&& x.GiaKhuyenMai.HasValue
				&& x.GiaKhuyenMai.Value >= 0
				&& x.GiaKhuyenMai.Value < x.DonGia);


		// ======================================
		// TIM KIEM SAN PHAM
		// ======================================

		if (!string.IsNullOrWhiteSpace(keyword))
		{
			query = query.Where(x =>
				x.TenSanPham.Contains(keyword)
				|| x.TenDanhMuc.Contains(keyword));
		}


		// ======================================
		// DEM KET QUA SAU KHI TIM KIEM
		// ======================================

		model.TongKetQua =
			await query.CountAsync();


		// ======================================
		// SAP XEP SAN PHAM
		// ======================================

		switch (sapXep)
		{
			case "cu-nhat":

				query = query
					.OrderBy(x => x.NgayThem)
					.ThenBy(x => x.MaYeuThich);

				break;


			case "gia-tang":

				query = query
					.OrderBy(x =>
						x.GiaKhuyenMai.HasValue
						&& x.GiaKhuyenMai.Value >= 0
						&& x.GiaKhuyenMai.Value < x.DonGia

							? x.GiaKhuyenMai.Value

							: x.DonGia)
					.ThenBy(x => x.MaYeuThich);

				break;


			case "gia-giam":

				query = query
					.OrderByDescending(x =>
						x.GiaKhuyenMai.HasValue
						&& x.GiaKhuyenMai.Value >= 0
						&& x.GiaKhuyenMai.Value < x.DonGia

							? x.GiaKhuyenMai.Value

							: x.DonGia)
					.ThenBy(x => x.MaYeuThich);

				break;


			case "ten-az":

				query = query
					.OrderBy(x => x.TenSanPham)
					.ThenBy(x => x.MaYeuThich);

				break;


			case "ten-za":

				query = query
					.OrderByDescending(x => x.TenSanPham)
					.ThenBy(x => x.MaYeuThich);

				break;


			default:

				query = query
					.OrderByDescending(x => x.NgayThem)
					.ThenByDescending(x => x.MaYeuThich);

				break;
		}


		// ======================================
		// PHAN TRANG
		// ======================================

		int tongSoTrang = Math.Max(
			1,
			model.TongSoTrang);

		page = Math.Min(page, tongSoTrang);

		model.TrangHienTai = page;

		model.SanPhams = await query
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync();

		return model;
	}


	// ==========================================
	// 2. THEM SAN PHAM YEU THICH
	// ==========================================

	public async Task<YeuThichResultViewModel> ThemAsync(
		int maNguoiDung,
		int maSanPham)
	{
		if (maNguoiDung <= 0 || maSanPham <= 0)
		{
			return new YeuThichResultViewModel
			{
				Success = false,

				Message =
					"Thông tin yêu thích không hợp lệ.",

				MaSanPham = maSanPham
			};
		}


		// KIEM TRA DA YEU THICH HAY CHUA

		bool daTonTai = await KiemTraYeuThichAsync(
			maNguoiDung,
			maSanPham);

		if (daTonTai)
		{
			return new YeuThichResultViewModel
			{
				Success = true,

				Message =
					"Sản phẩm đã có trong danh sách yêu thích.",

				MaSanPham = maSanPham,

				DaYeuThich = true,

				TongYeuThich =
					await DemYeuThichAsync(maNguoiDung)
			};
		}


		// KIEM TRA TAI KHOAN

		bool taiKhoanHopLe = await _context
			.Set<NguoiDung>()
			.AnyAsync(x =>
				x.MaNguoiDung == maNguoiDung
				&& x.TrangThai
				&& x.MaVaiTroNavigation.TrangThai
				&& x.MaVaiTroNavigation.TenVaiTro
					== "KhachHang");

		if (!taiKhoanHopLe)
		{
			return new YeuThichResultViewModel
			{
				Success = false,

				Message =
					"Tài khoản không hợp lệ.",

				MaSanPham = maSanPham
			};
		}


		// KIEM TRA SAN PHAM

		bool sanPhamHopLe = await _context
			.Set<SanPham>()
			.AnyAsync(x =>
				x.MaSanPham == maSanPham
				&& x.TrangThai
				&& x.MaDanhMucNavigation.TrangThai);

		if (!sanPhamHopLe)
		{
			return new YeuThichResultViewModel
			{
				Success = false,

				Message =
					"Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.",

				MaSanPham = maSanPham,

				DaYeuThich = false,

				TongYeuThich =
					await DemYeuThichAsync(maNguoiDung)
			};
		}


		// TAO DOI TUONG YEU THICH

		var yeuThich = new SanPhamYeuThich
		{
			MaNguoiDung = maNguoiDung,

			MaSanPham = maSanPham,

			NgayThem = DateTime.Now
		};

		_context
			.Set<SanPhamYeuThich>()
			.Add(yeuThich);


		// LUU DATABASE

		try
		{
			await _context.SaveChangesAsync();
		}
		catch (DbUpdateException ex)
			when (ex.InnerException is SqlException sqlEx
				&& (sqlEx.Number == 2601
					|| sqlEx.Number == 2627))
		{
			// XU LY TRUONG HOP THEM TRUNG
			// DO GUI NHIEU REQUEST CUNG LUC

			_context.Entry(yeuThich).State =
				EntityState.Detached;

			bool tonTai = await KiemTraYeuThichAsync(
				maNguoiDung,
				maSanPham);

			if (!tonTai)
			{
				throw;
			}

			return new YeuThichResultViewModel
			{
				Success = true,

				Message =
					"Sản phẩm đã có trong danh sách yêu thích.",

				MaSanPham = maSanPham,

				DaYeuThich = true,

				TongYeuThich =
					await DemYeuThichAsync(maNguoiDung)
			};
		}


		// TRA KET QUA

		return new YeuThichResultViewModel
		{
			Success = true,

			Message =
				"Đã thêm sản phẩm vào danh sách yêu thích.",

			MaSanPham = maSanPham,

			DaYeuThich = true,

			TongYeuThich =
				await DemYeuThichAsync(maNguoiDung)
		};
	}


	// ==========================================
	// 3. XOA SAN PHAM YEU THICH
	// ==========================================

	public async Task<YeuThichResultViewModel> XoaAsync(
		int maNguoiDung,
		int maSanPham)
	{
		if (maNguoiDung <= 0 || maSanPham <= 0)
		{
			return new YeuThichResultViewModel
			{
				Success = false,

				Message =
					"Thông tin yêu thích không hợp lệ.",

				MaSanPham = maSanPham
			};
		}


		// XOA THEO SAN PHAM VA TAI KHOAN
		// KHONG XOA DU LIEU CUA NGUOI KHAC

		int soDongDaXoa = await _context
			.Set<SanPhamYeuThich>()
			.Where(x =>
				x.MaNguoiDung == maNguoiDung
				&& x.MaSanPham == maSanPham)
			.ExecuteDeleteAsync();


		return new YeuThichResultViewModel
		{
			Success = true,

			Message = soDongDaXoa > 0

				? "Đã xóa sản phẩm khỏi danh sách yêu thích."

				: "Sản phẩm không còn trong danh sách yêu thích.",

			MaSanPham = maSanPham,

			DaYeuThich = false,

			TongYeuThich =
				await DemYeuThichAsync(maNguoiDung)
		};
	}


	// ==========================================
	// 4. CAP NHAT TRANG THAI YEU THICH
	// ==========================================

	public async Task<YeuThichResultViewModel>
		CapNhatTrangThaiAsync(
			int maNguoiDung,
			int maSanPham,
			bool daYeuThich)
	{
		if (daYeuThich)
		{
			return await ThemAsync(
				maNguoiDung,
				maSanPham);
		}

		return await XoaAsync(
			maNguoiDung,
			maSanPham);
	}


	// ==========================================
	// 5. KIEM TRA SAN PHAM DA YEU THICH
	// ==========================================

	public async Task<bool> KiemTraYeuThichAsync(
		int maNguoiDung,
		int maSanPham)
	{
		if (maNguoiDung <= 0 || maSanPham <= 0)
		{
			return false;
		}

		return await _context
			.Set<SanPhamYeuThich>()
			.AsNoTracking()
			.AnyAsync(x =>
				x.MaNguoiDung == maNguoiDung
				&& x.MaSanPham == maSanPham);
	}


	// ==========================================
	// 6. LAY DANH SACH MA SAN PHAM YEU THICH
	// ==========================================

	public async Task<HashSet<int>>
		LayDanhSachMaSanPhamAsync(
			int maNguoiDung)
	{
		if (maNguoiDung <= 0)
		{
			return new HashSet<int>();
		}

		var danhSach = await _context
			.Set<SanPhamYeuThich>()
			.AsNoTracking()
			.Where(x =>
				x.MaNguoiDung == maNguoiDung)
			.Select(x => x.MaSanPham)
			.ToListAsync();

		return danhSach.ToHashSet();
	}


	// ==========================================
	// 7. DEM TONG SO SAN PHAM YEU THICH
	// ==========================================

	public async Task<int> DemYeuThichAsync(
		int maNguoiDung)
	{
		if (maNguoiDung <= 0)
		{
			return 0;
		}

		return await _context
			.Set<SanPhamYeuThich>()
			.AsNoTracking()
			.CountAsync(x =>
				x.MaNguoiDung == maNguoiDung);
	}
}