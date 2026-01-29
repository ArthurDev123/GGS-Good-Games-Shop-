using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Repositories;
using NHibernate;

namespace Infrastructure.Repositories;

public class TransaccionRepository : ITransaccionRepository
{
    private readonly ISession _session;

    public TransaccionRepository(ISession session)
    {
        _session = session;
    }

    public Transaccion? GetById(long id)
    {
        return _session.Get<Transaccion>(id);
    }

    public IEnumerable<Transaccion> GetAll()
    {
      var query = _session.CreateQuery("FROM Transaccion");
      return query.List<Transaccion>();
    }

    public void Add(Transaccion entity)
    {
        _session.Save(entity);
    }

    public void Update(Transaccion entity)
    {
        _session.Update(entity);
    }

    public void Delete(Transaccion entity)
    {
 _session.Delete(entity);
    }
    // Nuevos métodos para Stripe
    public Transaccion? GetByStripeSessionId(string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return null;

        var query = _session.CreateQuery("FROM Transaccion WHERE StripeSessionId = :sessionId");
        query.SetParameter("sessionId", sessionId);
        query.SetMaxResults(1);

        return query.UniqueResult<Transaccion>();
    }

    public Transaccion? GetByStripePaymentIntentId(string paymentIntentId)
    {
        if (string.IsNullOrWhiteSpace(paymentIntentId))
            return null;

        var query = _session.CreateQuery("FROM Transaccion WHERE StripePaymentIntentId = :paymentIntentId");
        query.SetParameter("paymentIntentId", paymentIntentId);
        query.SetMaxResults(1);

        return query.UniqueResult<Transaccion>();
    }

    public IEnumerable<Transaccion> GetByEstadoStripe(string estado)
    {
        if (string.IsNullOrWhiteSpace(estado))
            return Enumerable.Empty<Transaccion>();

        var query = _session.CreateQuery("FROM Transaccion WHERE EstadoStripe = :estado");
        query.SetParameter("estado", estado);

        return query.List<Transaccion>();
    }

    public void UpdateEstadoStripe(long transaccionId, string nuevoEstado)
    {
        var transaccion = GetById(transaccionId);
        if (transaccion != null)
        {
            transaccion.EstadoStripe = nuevoEstado;
            Update(transaccion);
        }
    }
}
