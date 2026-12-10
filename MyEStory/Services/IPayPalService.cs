using System.Text.Json;

namespace MyEStory.Services;

public interface IPayPalService
{
    // 1. Chuyen doi VND sang USD
    decimal ConvertToUsd(decimal amountVnd);

    // 2. Lay Access Token tu PayPal
    Task<string> GetAccessTokenAsync();

    // 3. Tao giao dich PayPal
    Task<JsonElement> CreateOrderAsync(
        long maDonHang,
        long maThanhToan,
        decimal amountUsd,
        string returnUrl,
        string cancelUrl);

    // 4. Lay thong tin giao dich PayPal
    Task<JsonElement> GetOrderAsync(
        string paypalOrderId);

    // 5. Xac nhan va thu tien
    Task<JsonElement> CaptureOrderAsync(
        string paypalOrderId,
        long maThanhToan);
}