using Microsoft.AspNetCore.Mvc;
using ApplicationCore.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using ApplicationCore.Domain.EN;
using NHibernate;

namespace GGS.Controllers
{
    [AllowAnonymous]
    public class StripeTestController : BasicController
    {
        private readonly IStripeService _stripeService;

        public StripeTestController(IStripeService stripeService)
        {
            _stripeService = stripeService;
        }

        // GET: /StripeTest
        public IActionResult Index()
        {
            return View();
        }

        // POST: /StripeTest/CreateCheckout (para pruebas manuales)
        [HttpPost]
        public async Task<IActionResult> CreateCheckout()
        {
            try
            {
                var baseUrl = "https://localhost:44337";
                var customerEmail = "test@example.com";

                var response = await _stripeService.CreateCheckoutSessionAsync(
                    amount: 1.00m,
                    customerEmail: customerEmail,
                    successUrl: $"{baseUrl}/StripeTest/Success?session_id={{CHECKOUT_SESSION_ID}}",
                    cancelUrl: $"{baseUrl}/StripeTest/Cancel"
                );

                return Redirect(response.UrlCheckout);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // GET: /StripeTest/CreateCheckout?pedidoId=X&userEmail=X&total=X (para compras reales)
        [Authorize]
        public async Task<IActionResult> CreateCheckout(long pedidoId, string userEmail, decimal total)
        {
            try
            {
                var baseUrl = "https://localhost:44337";

                var response = await _stripeService.CreateCheckoutSessionAsync(
                    amount: total,
                    customerEmail: userEmail,
                    successUrl: $"{baseUrl}/Compra/Exito?pedidoId={pedidoId}&session_id={{CHECKOUT_SESSION_ID}}",
                    cancelUrl: $"{baseUrl}/Compra/Cancelado?pedidoId={pedidoId}"
                );

                // Buscar la transacción usando el pedido directamente
                SessionInitialize();
                try
                {
                    // Opción 1: Buscar el pedido y luego su transacción
                    var pedido = session.Get<Pedido>(pedidoId);
                    if (pedido?.Transaccion != null)
                    {
                        var transaccion = pedido.Transaccion;
                        transaccion.StripeSessionId = response.SessionId;
                        transaccion.StripePaymentIntentId = response.PaymentIntentId;
                        transaccion.UrlCheckout = response.UrlCheckout;

                        session.Update(transaccion);
                        session.Flush();
                    }
                }
                catch
                {
                    // Si falla, continuamos igual
                }
                finally
                {
                    SessionClose();
                }

                return Redirect(response.UrlCheckout);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error procesando el pago: {ex.Message}";
                return RedirectToAction("Index", "Videojuego");
            }
        }

        // Método alternativo si no puedes acceder directamente al pedido:
        private Transaccion? BuscarTransaccionPorPedidoId(NHibernate.ISession session, long pedidoId)
        {
            try
            {
                // Usar HQL para buscar transacción por pedido
                var query = session.CreateQuery("FROM Transaccion t WHERE t.Pedido.Id = :pedidoId");
                query.SetParameter("pedidoId", pedidoId);
                query.SetMaxResults(1);
                return query.UniqueResult<Transaccion>();
            }
            catch
            {
                // Si HQL no funciona, usar SQL nativo
                try
                {
                    var sqlQuery = session.CreateSQLQuery(
                        "SELECT * FROM Transaccion WHERE Pedido_Id = :pedidoId");
                    sqlQuery.AddEntity(typeof(Transaccion));
                    sqlQuery.SetParameter("pedidoId", pedidoId);
                    return sqlQuery.UniqueResult<Transaccion>();
                }
                catch
                {
                    return null;
                }
            }
        }

        // GET: /StripeTest/Success
        public async Task<IActionResult> Success(string session_id)
        {
            if (string.IsNullOrEmpty(session_id))
            {
                ViewBag.Message = "⚠️ No se proporcionó session_id";
                ViewBag.IsPaid = false;
            }
            else
            {
                try
                {
                    var isPaid = await _stripeService.VerifyPaymentAsync(session_id);
                    ViewBag.IsPaid = isPaid;
                    ViewBag.SessionId = session_id;
                    ViewBag.Message = isPaid
                        ? "✅ ¡Pago exitoso! Stripe funciona correctamente."
                        : "⚠️ Pago pendiente o fallido.";
                }
                catch
                {
                    ViewBag.Message = "⚠️ Error verificando el pago";
                    ViewBag.IsPaid = false;
                }
            }

            return View();
        }

        // GET: /StripeTest/Cancel
        public IActionResult Cancel()
        {
            ViewBag.Message = "⏹️ Pago cancelado por el usuario.";
            return View();
        }
    }
}