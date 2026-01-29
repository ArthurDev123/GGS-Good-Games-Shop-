namespace ApplicationCore.Domain.Services
{
    public interface IConfiguracionService
    {
        string GetStripeSecretKey();
        string GetBaseUrl();
    }
}