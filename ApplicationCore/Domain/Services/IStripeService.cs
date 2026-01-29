using System.Threading.Tasks;
using ApplicationCore.Domain.DTOs;

namespace ApplicationCore.Domain.Services
{
    public interface IStripeService
    {
        Task<StripeCheckoutResponseDto> CreateCheckoutSessionAsync(
            decimal amount,
            string customerEmail,
            string successUrl,
            string cancelUrl);

        Task<bool> VerifyPaymentAsync(string sessionId);
    }
}