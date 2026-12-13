using Microsoft.AspNetCore.Http;

namespace MyEStory.Services
{
    public interface IVnPayService
    {
        string CreatePaymentUrl(
            long maThanhToan,
            decimal soTien,
            string ipAddress);

        bool ValidateSignature(IQueryCollection query);
    }
}