namespace MyEStory.Models.Settings;

public class PayPalSettings
{
    // Ma dinh danh ung dung PayPal
    public string ClientId { get; set; } = string.Empty;

    // Khoa bi mat cua ung dung
    public string ClientSecret { get; set; } = string.Empty;

    // Duong dan API PayPal Sandbox
    public string BaseUrl { get; set; } =
        "https://api-m.sandbox.paypal.com/";

    // Don vi tien te thanh toan
    public string Currency { get; set; } = "USD";

    // Ty gia gia lap VND sang USD
    public decimal ExchangeRate { get; set; } = 25000m;
}