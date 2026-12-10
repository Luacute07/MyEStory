using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services
{
    public interface IDonHangService
    {
        // DANH SACH DON HANG

        Task<List<DonHangViewModel>> LayDanhSachAsync(
            string? keyword = null,
            int? maTrangThai = null,
            string? phuongThuc = null,
            DateTime? tuNgay = null,
            DateTime? denNgay = null);

        // CHI TIET DON HANG

        Task<ChiTietDonHangViewModel?> LayChiTietAsync(
            long id);

        // DANH SACH TRANG THAI

        Task<List<SelectListItem>> LayTrangThaiAsync();

        // DU LIEU CHINH SUA

        Task<CapNhatDonHangViewModel?> LayCapNhatAsync(
            long id);

        // CAP NHAT DON HANG

        Task<(bool ThanhCong, string ThongBao)>
            CapNhatAsync(CapNhatDonHangViewModel model);
    }
}