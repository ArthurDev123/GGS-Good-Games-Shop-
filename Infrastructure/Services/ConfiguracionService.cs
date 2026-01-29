using Microsoft.Extensions.Configuration;
using ApplicationCore.Domain.Services;

namespace Infrastructure.Services
{
    public class ConfiguracionService : IConfiguracionService
    {
        private readonly IConfiguration _configuration;

        public ConfiguracionService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetStripeSecretKey()
        {
            return _configuration["Stripe:SecretKey"]
                ?? throw new InvalidOperationException("Stripe SecretKey no configurada");
        }

        public string GetBaseUrl()
        {
            return _configuration["AppSettings:BaseUrl"] ?? "https://localhost:44337";
        }
    }
}