namespace ApplicationCore.Domain.DTOs
{
    public class StripeCheckoutResponseDto
    {
        public string SessionId { get; set; } = string.Empty;
        public string UrlCheckout { get; set; } = string.Empty;
        public string PaymentIntentId { get; set; } = string.Empty;
    }
}