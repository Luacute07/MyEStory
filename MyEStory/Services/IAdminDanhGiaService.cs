using System;
using System.Threading.Tasks;
using MyEStory.Models.ViewModels;

namespace MyEStory.Services
{
    public interface IAdminDanhGiaService
    {
        // LAY DANH SACH DANH GIA

        Task<AdminDanhGiaViewModel> LayDanhSachAsync(
            string? keyword = null,
            int? soSao = null,
            bool? trangThai = null,
            DateTime? tuNgay = null,
            DateTime? denNgay = null,
            string sapXep = "moi-nhat",
            int page = 1,
            int pageSize = 10
        );


        // LAY CHI TIET DANH GIA

        Task<AdminDanhGiaDetailsViewModel?> LayChiTietAsync(
            long maDanhGia
        );


        // AN HOAC HIEN DANH GIA

        Task<AdminDanhGiaResultViewModel> CapNhatTrangThaiAsync(
            long maDanhGia,
            bool trangThai
        );
    }
}