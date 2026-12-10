using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MyEStory.Models.Settings;

namespace MyEStory.Services;

public class PayPalService : IPayPalService
{
    private readonly HttpClient _httpClient;
    private readonly PayPalSettings _settings;

    public PayPalService(
        HttpClient httpClient,
        IOptions<PayPalSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }


    // =========================================
    // 1. CHUYEN DOI VND SANG USD
    // =========================================

    public decimal ConvertToUsd(decimal amountVnd)
    {
        if (_settings.ExchangeRate <= 0)
        {
            throw new InvalidOperationException(
                "Tỷ giá PayPal không hợp lệ.");
        }

        if (amountVnd <= 0)
        {
            throw new InvalidOperationException(
                "Số tiền thanh toán phải lớn hơn 0.");
        }

        var amountUsd = Math.Round(
            amountVnd / _settings.ExchangeRate,
            2,
            MidpointRounding.AwayFromZero);

        if (amountUsd < 0.01m)
        {
            throw new InvalidOperationException(
                "Số tiền thanh toán PayPal quá nhỏ.");
        }

        return amountUsd;
    }


    // =========================================
    // 2. LAY ACCESS TOKEN TU PAYPAL
    // =========================================

    public async Task<string> GetAccessTokenAsync()
    {
        if (string.IsNullOrWhiteSpace(_settings.ClientId)
            || string.IsNullOrWhiteSpace(
                _settings.ClientSecret))
        {
            throw new InvalidOperationException(
                "Chưa cấu hình Client ID hoặc Client Secret.");
        }

        var credentials =
            $"{_settings.ClientId}:{_settings.ClientSecret}";

        var encodedCredentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(credentials));

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "v1/oauth2/token");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Basic",
                encodedCredentials);

        request.Content = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials"
            });

        using var response =
            await _httpClient.SendAsync(request);

        var content =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Không thể xác thực PayPal. HTTP " +
                $"{(int)response.StatusCode}");
        }

        using var json = JsonDocument.Parse(content);

        return json.RootElement
            .GetProperty("access_token")
            .GetString()
            ?? throw new InvalidOperationException(
                "PayPal không trả về Access Token.");
    }


    // =========================================
    // 3. TAO GIAO DICH PAYPAL
    // =========================================

    public async Task<JsonElement> CreateOrderAsync(
        long maDonHang,
        long maThanhToan,
        decimal amountUsd,
        string returnUrl,
        string cancelUrl)
    {
        if (maDonHang <= 0 || maThanhToan <= 0)
        {
            throw new ArgumentException(
                "Mã đơn hàng hoặc mã thanh toán không hợp lệ.");
        }

        if (amountUsd < 0.01m)
        {
            throw new ArgumentException(
                "Số tiền thanh toán không hợp lệ.");
        }

        if (_settings.Currency != "USD")
        {
            throw new InvalidOperationException(
                "MYEStore hiện chỉ hỗ trợ PayPal bằng USD.");
        }

        var body = new
        {
            intent = "CAPTURE",

            purchase_units = new[]
            {
                new
                {
                    reference_id =
                        maDonHang.ToString(),

                    custom_id =
                        maThanhToan.ToString(),

                    description =
                        $"Thanh toán đơn hàng MYEStore #{maDonHang}",

                    amount = new
                    {
                        currency_code = _settings.Currency,

                        value = amountUsd.ToString(
                            "F2",
                            CultureInfo.InvariantCulture)
                    }
                }
            },

            payment_source = new
            {
                paypal = new
                {
                    experience_context = new
                    {
                        brand_name = "MYEStore",

                        shipping_preference = "NO_SHIPPING",

                        user_action = "PAY_NOW",

                        return_url = returnUrl,

                        cancel_url = cancelUrl
                    }
                }
            }
        };

        return await SendRequestAsync(
            HttpMethod.Post,
            "v2/checkout/orders",
            body,
            $"MYE-CREATE-{maThanhToan}");
    }


    // =========================================
    // 4. KIEM TRA GIAO DICH PAYPAL
    // =========================================

    public async Task<JsonElement> GetOrderAsync(
        string paypalOrderId)
    {
        if (string.IsNullOrWhiteSpace(paypalOrderId))
        {
            throw new ArgumentException(
                "PayPal Order ID không hợp lệ.");
        }

        return await SendRequestAsync(
            HttpMethod.Get,

            "v2/checkout/orders/" +
            Uri.EscapeDataString(paypalOrderId));
    }


    // =========================================
    // 5. CAPTURE - XAC NHAN VA THU TIEN
    // =========================================

    public async Task<JsonElement> CaptureOrderAsync(
        string paypalOrderId,
        long maThanhToan)
    {
        if (string.IsNullOrWhiteSpace(paypalOrderId))
        {
            throw new ArgumentException(
                "PayPal Order ID không hợp lệ.");
        }

        if (maThanhToan <= 0)
        {
            throw new ArgumentException(
                "Mã thanh toán không hợp lệ.");
        }

        return await SendRequestAsync(
            HttpMethod.Post,

            "v2/checkout/orders/" +
            Uri.EscapeDataString(paypalOrderId) +
            "/capture",

            new { },

            $"MYE-CAPTURE-{maThanhToan}");
    }


    // =========================================
    // 6. HAM GUI REQUEST CHUNG DEN PAYPAL
    // =========================================

    private async Task<JsonElement> SendRequestAsync(
        HttpMethod method,
        string endpoint,
        object? body = null,
        string? requestId = null)
    {
        var accessToken =
            await GetAccessTokenAsync();

        using var request = new HttpRequestMessage(
            method,
            endpoint);

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                accessToken);

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue(
                "application/json"));

        if (!string.IsNullOrWhiteSpace(requestId))
        {
            request.Headers.Add(
                "PayPal-Request-Id",
                requestId);
        }

        request.Headers.Add(
            "Prefer",
            "return=representation");

        if (body != null)
        {
            request.Content =
                JsonContent.Create(body);
        }

        using var response =
            await _httpClient.SendAsync(request);

        var content =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            var debugId =
                response.Headers.TryGetValues(
                    "PayPal-Debug-Id",
                    out var values)
                ? values.FirstOrDefault()
                : null;

            throw new HttpRequestException(
                $"PayPal API trả về lỗi HTTP " +
                $"{(int)response.StatusCode}. " +
                $"Debug ID: {debugId ?? "N/A"}");
        }

        using var json =
            JsonDocument.Parse(content);

        return json.RootElement.Clone();
    }
}