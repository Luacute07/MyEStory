using MyEStory.Models.ViewModels;

namespace MyEStory.Services
{
    public interface ICartService
    {
        Task<CartViewModel> GetCartAsync();

        Task<(bool Success, string Message)>
            AddAsync(int maSanPham, int soLuong);

        Task<(bool Success, string Message)>
            UpdateAsync(int maSanPham, int soLuong);

        Task RemoveAsync(int maSanPham);

        Task ClearAsync();

        Task SelectAsync(
            int maSanPham,
            bool duocChon
        );

        Task SelectAllAsync(bool duocChon);

        Task<int> GetCountAsync();
    }
}