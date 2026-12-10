using System.Collections.Generic;
using System.Threading.Tasks;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services;

public interface IYeuThichService
{
	// ==========================================
	// 1. LAY DANH SACH SAN PHAM YEU THICH
	// ==========================================

	Task<YeuThichViewModel> LayDanhSachAsync(
		int maNguoiDung,
		string? keyword = null,
		string sapXep = "moi-nhat",
		int page = 1,
		int pageSize = 12);


	// ==========================================
	// 2. THEM SAN PHAM YEU THICH
	// ==========================================

	Task<YeuThichResultViewModel> ThemAsync(
		int maNguoiDung,
		int maSanPham);


	// ==========================================
	// 3. XOA SAN PHAM YEU THICH
	// ==========================================

	Task<YeuThichResultViewModel> XoaAsync(
		int maNguoiDung,
		int maSanPham);


	// ==========================================
	// 4. CAP NHAT TRANG THAI YEU THICH
	// ==========================================

	Task<YeuThichResultViewModel> CapNhatTrangThaiAsync(
		int maNguoiDung,
		int maSanPham,
		bool daYeuThich);


	// ==========================================
	// 5. KIEM TRA SAN PHAM DA YEU THICH
	// ==========================================

	Task<bool> KiemTraYeuThichAsync(
		int maNguoiDung,
		int maSanPham);


	// ==========================================
	// 6. LAY DANH SACH MA SAN PHAM YEU THICH
	// ==========================================

	Task<HashSet<int>> LayDanhSachMaSanPhamAsync(
		int maNguoiDung);


	// ==========================================
	// 7. DEM TONG SO SAN PHAM YEU THICH
	// ==========================================

	Task<int> DemYeuThichAsync(
		int maNguoiDung);
}