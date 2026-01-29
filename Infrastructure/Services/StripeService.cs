using Stripe;
using Stripe.Checkout;
using ApplicationCore.Domain.Services;
using ApplicationCore.Domain.DTOs;

namespace Infrastructure.Services
{
    public class StripeService : IStripeService
    {
        private readonly IConfiguracionService _configService;

        public StripeService(IConfiguracionService configService)
        {
            _configService = configService;
            StripeConfiguration.ApiKey = _configService.GetStripeSecretKey();
        }

        public async Task<StripeCheckoutResponseDto> CreateCheckoutSessionAsync(
            decimal amount,
            string customerEmail,
            string successUrl,
            string cancelUrl)
        {
            try
            {
                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                Currency = "eur",
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = "Producto de Prueba",
                                    Description = "Descripción del producto de prueba"
                                },
                                UnitAmount = (long)(amount * 100) // Convertir a céntimos
                            },
                            Quantity = 1
                        }
                    },
                    Mode = "payment",
                    SuccessUrl = successUrl,
                    CancelUrl = cancelUrl,
                    CustomerEmail = customerEmail,
                    Metadata = new Dictionary<string, string>
                    {
                        { "test", "true" },
                        { "app", "GGS" }
                    }
                };

                var service = new SessionService();
                var session = await service.CreateAsync(options);

                return new StripeCheckoutResponseDto
                {
                    SessionId = session.Id,
                    UrlCheckout = session.Url,
                    PaymentIntentId = session.PaymentIntentId
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creando sesión de Stripe: {ex.Message}", ex);
            }
        }

        public async Task<bool> VerifyPaymentAsync(string sessionId)
        {
            try
            {
                var service = new SessionService();
                var session = await service.GetAsync(sessionId);
                return session.PaymentStatus == "paid";
            }
            catch
            {
                return false;
            }
        }
    }
}