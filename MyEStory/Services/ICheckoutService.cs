using MyEStory.Models.ViewModels;

namespace MyEStory.Services;

public interface ICheckoutService
{
    Task<CheckoutViewModel> GetCheckoutAsync(
        int maNguoiDung);

    Task<VoucherResultViewModel> ValidateVoucherAsync(
        string? maGiamGia,
        decimal tongTienHang);

    Task<CheckoutResultViewModel> PlaceOrderAsync(
        int maNguoiDung,
        CheckoutViewModel model);
}