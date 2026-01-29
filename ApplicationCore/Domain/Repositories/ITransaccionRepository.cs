using ApplicationCore.Domain.EN;

namespace ApplicationCore.Domain.Repositories;

public interface ITransaccionRepository : IRepository<Transaccion, long>
{
    Transaccion? GetByStripeSessionId(string sessionId);
    Transaccion? GetByStripePaymentIntentId(string paymentIntentId);
    IEnumerable<Transaccion> GetByEstadoStripe(string estado);
    void UpdateEstadoStripe(long transaccionId, string nuevoEstado);
}
