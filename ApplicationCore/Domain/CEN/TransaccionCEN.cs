using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Repositories;
using ApplicationCore.Domain.Enums;

namespace ApplicationCore.Domain.CEN;

public class TransaccionCEN
{
    private readonly ITransaccionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public TransaccionCEN(ITransaccionRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    // ============== CRUD OPERATIONS ==============

    /// <summary>
    /// New - Crea una nueva transacción
    /// </summary>
    public long New(DateTime fecha, decimal total, string metodoPago, TipoOperacion tipoOperacion, Usuario usuario)
    {
        if (total <= 0)
            throw new ArgumentException("El total debe ser mayor que 0.");
        if (string.IsNullOrWhiteSpace(metodoPago))
            throw new ArgumentException("El método de pago no puede estar vacío.");
        if (usuario == null)
            throw new ArgumentException("La transacción debe estar asociada a un usuario válido.");

        var transaccion = new Transaccion
        {
            Fecha = fecha,
            Total = total,
            MetodoPago = metodoPago,
            TipoOperacion = tipoOperacion,
            Usuario = usuario
        };

        _repository.Add(transaccion);
        _unitOfWork.SaveChanges();
        return transaccion.Id;
    }

    /// <summary>
    /// Modify - Modifica una transacción existente
    /// </summary>
    public void Modify(long id, DateTime fecha, decimal total, string metodoPago, TipoOperacion tipoOperacion)
    {
        var transaccion = _repository.GetById(id);
        if (transaccion == null)
            throw new Exception($"Transaccion con Id {id} no encontrada");

        if (total <= 0)
            throw new ArgumentException("El total debe ser positivo.");
        if (fecha > DateTime.Now)
            throw new ArgumentException("La fecha no puede ser futura.");

        transaccion.Fecha = fecha;
        transaccion.Total = total;
        transaccion.MetodoPago = metodoPago;
        transaccion.TipoOperacion = tipoOperacion;

        _repository.Update(transaccion);
        _unitOfWork.SaveChanges();
    }

    /// <summary>
    /// Destroy - Elimina una transacción
    /// </summary>
    public void Destroy(long id)
    {
        var transaccion = _repository.GetById(id);
        if (transaccion == null)
            throw new Exception($"Transaccion con Id {id} no encontrada");

        if (transaccion.Total > 10000)
            throw new InvalidOperationException("No se pueden eliminar transacciones mayores a 10000.");

        _repository.Delete(transaccion);
        _unitOfWork.SaveChanges();
    }

    /// <summary>
    /// ReadOID - Obtiene una transacción por su ID
    /// </summary>
    public Transaccion? ReadOID(long id) => _repository.GetById(id);

    /// <summary>
    /// ReadAll - Obtiene todas las transacciones
    /// </summary>
    public IEnumerable<Transaccion> ReadAll() => _repository.GetAll();

    // ============== READ FILTERS ==============

    /// <summary>
    /// ReadFilterByMetodoPago - Obtiene transacciones filtradas por método de pago
    /// </summary>
    public IEnumerable<Transaccion> ReadFilterByMetodoPago(string metodoPago)
    {
        if (string.IsNullOrWhiteSpace(metodoPago))
            throw new ArgumentException("Debe especificar un método de pago.");

        return _repository.GetAll().Where(t => t.MetodoPago.Equals(metodoPago, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// ReadFilterByTipoOperacion - Obtiene transacciones filtradas por tipo de operación
    /// </summary>
    public IEnumerable<Transaccion> ReadFilterByTipoOperacion(TipoOperacion tipoOperacion)
    {
        return _repository.GetAll().Where(t => t.TipoOperacion == tipoOperacion);
    }


    public long NewWithStripe(
       DateTime fecha,
       decimal total,
       TipoOperacion tipoOperacion,
       Usuario usuario,
       string stripeSessionId,
       string stripePaymentIntentId,
       string urlCheckout)
    {
        if (total <= 0)
            throw new ArgumentException("El total debe ser mayor que 0.");
        if (usuario == null)
            throw new ArgumentException("La transacción debe estar asociada a un usuario válido.");
        if (string.IsNullOrWhiteSpace(stripeSessionId))
            throw new ArgumentException("El sessionId de Stripe es requerido.");

        var transaccion = new Transaccion
        {
            Fecha = fecha,
            Total = total,
            MetodoPago = "Stripe",
            TipoOperacion = tipoOperacion,
            Usuario = usuario,
            StripeSessionId = stripeSessionId,
            StripePaymentIntentId = stripePaymentIntentId,
            UrlCheckout = urlCheckout,
            EstadoStripe = "pending"
        };

        _repository.Add(transaccion);
        _unitOfWork.SaveChanges();
        return transaccion.Id;
    }

    /// <summary>
    /// Actualizar estado de Stripe
    /// </summary>
    public void UpdateStripeStatus(long transaccionId, string nuevoEstado)
    {
        var estadosValidos = new[] { "pending", "paid", "failed", "refunded", "canceled" };

        if (!estadosValidos.Contains(nuevoEstado))
            throw new ArgumentException($"Estado no válido. Estados válidos: {string.Join(", ", estadosValidos)}");

        var transaccion = _repository.GetById(transaccionId);
        if (transaccion == null)
            throw new Exception($"Transacción con Id {transaccionId} no encontrada");

        // Solo actualizar si el método de pago es Stripe
        if (!transaccion.MetodoPago.Equals("Stripe", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Solo se puede actualizar estado Stripe en transacciones con método de pago Stripe");

        transaccion.EstadoStripe = nuevoEstado;

        // Si se marca como pagado, actualizar fecha
        if (nuevoEstado == "paid")
        {
            transaccion.Fecha = DateTime.Now;
        }

        _repository.Update(transaccion);
        _unitOfWork.SaveChanges();
    }

    /// <summary>
    /// Obtener transacción por sessionId de Stripe
    /// </summary>
    public Transaccion? GetByStripeSessionId(string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            throw new ArgumentException("El sessionId no puede estar vacío.");

        return _repository.GetByStripeSessionId(sessionId);
    }

    /// <summary>
    /// Obtener transacciones por estado de Stripe
    /// </summary>
    public IEnumerable<Transaccion> GetByEstadoStripe(string estado)
    {
        if (string.IsNullOrWhiteSpace(estado))
            throw new ArgumentException("El estado no puede estar vacío.");

        return _repository.GetByEstadoStripe(estado);
    }

    /// <summary>
    /// Obtener transacciones pendientes de pago
    /// </summary>
    public IEnumerable<Transaccion> GetTransaccionesPendientes()
    {
        return _repository.GetByEstadoStripe("pending");
    }

    /// <summary>
    /// Obtener transacciones pagadas
    /// </summary>
    public IEnumerable<Transaccion> GetTransaccionesPagadas()
    {
        return _repository.GetByEstadoStripe("paid");
    }
}
