using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace MyEStory.Services
{
    public class VnPayService : IVnPayService
    {
        private readonly IConfiguration _configuration;

        public VnPayService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // 1. Doc cau hinh VNPay
        private string GetConfig(string key)
        {
            var value = _configuration[$"VnPay:{key}"];

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"Thiếu cấu hình VnPay:{key}");
            }

            return value;
        }

        // 2. Tao URL thanh toan
        public string CreatePaymentUrl(
            long maThanhToan,
            decimal soTien,
            string ipAddress)
        {
            if (maThanhToan <= 0)
            {
                throw new ArgumentException(
                    "Mã thanh toán không hợp lệ.");
            }

            if (soTien <= 0 ||
                soTien != decimal.Truncate(soTien) ||
                soTien * 100 > 999999999999m)
            {
                throw new ArgumentException(
                    "Số tiền thanh toán không hợp lệ.");
            }

            // Mui gio Viet Nam UTC+7
            var now = DateTimeOffset.UtcNow
                .ToOffset(TimeSpan.FromHours(7));

            var data = new SortedDictionary<string, string>(
                StringComparer.Ordinal)
            {
                ["vnp_Version"] = GetConfig("Version"),

                ["vnp_Command"] = GetConfig("Command"),

                ["vnp_TmnCode"] = GetConfig("TmnCode"),

                ["vnp_Amount"] = (soTien * 100)
                    .ToString("0", CultureInfo.InvariantCulture),

                ["vnp_CurrCode"] = GetConfig("CurrCode"),

                ["vnp_TxnRef"] = maThanhToan
                    .ToString(CultureInfo.InvariantCulture),

                ["vnp_OrderInfo"] =
                    $"Thanh toan MYEStore {maThanhToan}",

                ["vnp_OrderType"] = "other",

                ["vnp_Locale"] = GetConfig("Locale"),

                ["vnp_ReturnUrl"] = GetConfig("ReturnUrl"),

                ["vnp_IpAddr"] = ipAddress,

                ["vnp_CreateDate"] = now.ToString(
                    "yyyyMMddHHmmss",
                    CultureInfo.InvariantCulture),

                ["vnp_ExpireDate"] = now.AddMinutes(15)
                    .ToString(
                        "yyyyMMddHHmmss",
                        CultureInfo.InvariantCulture)
            };

            var queryString = BuildQueryString(data);

            var secureHash = HmacSha512(
                GetConfig("HashSecret"),
                queryString);

            return GetConfig("BaseUrl")
                + "?"
                + queryString
                + "&vnp_SecureHash="
                + secureHash;
        }

        // 3. Kiem tra chu ky VNPay tra ve
        public bool ValidateSignature(IQueryCollection query)
        {
            if (!query.TryGetValue(
                    "vnp_SecureHash", out var hashValues)
                || hashValues.Count != 1)
            {
                return false;
            }

            var receivedHash = hashValues.ToString();

            if (receivedHash.Length != 128)
            {
                return false;
            }

            var data = new SortedDictionary<string, string>(
                StringComparer.Ordinal);

            foreach (var item in query)
            {
                if (!item.Key.StartsWith(
                        "vnp_", StringComparison.Ordinal))
                {
                    continue;
                }

                if (item.Value.Count != 1)
                {
                    return false;
                }

                if (item.Key == "vnp_SecureHash" ||
                    item.Key == "vnp_SecureHashType")
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(
                        item.Value.ToString()))
                {
                    data.Add(
                        item.Key,
                        item.Value.ToString());
                }
            }

            var signData = BuildQueryString(data);

            var expectedHash = HmacSha512(
                GetConfig("HashSecret"),
                signData);

            try
            {
                return CryptographicOperations.FixedTimeEquals(
                    Convert.FromHexString(receivedHash),
                    Convert.FromHexString(expectedHash));
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // 4. Sap xep va ma hoa tham so
        private static string BuildQueryString(
            SortedDictionary<string, string> data)
        {
            return string.Join("&",
                data
                    .Where(x => !string.IsNullOrEmpty(x.Value))
                    .Select(x =>
                        WebUtility.UrlEncode(x.Key)
                        + "="
                        + WebUtility.UrlEncode(x.Value)));
        }

        // 5. Tao chu ky HMAC SHA512
        private static string HmacSha512(
            string key,
            string inputData)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);

            var inputBytes =
                Encoding.UTF8.GetBytes(inputData);

            using var hmac = new HMACSHA512(keyBytes);

            var hashBytes = hmac.ComputeHash(inputBytes);

            return Convert.ToHexString(hashBytes)
                .ToLowerInvariant();
        }
    }
}