using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApplicationCore.Domain.CP;
using ApplicationCore.Domain.Repositories;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using System.Security.Claims;
using GGS.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using ApplicationCore.Domain.EN;

namespace GGS.Controllers
{
    [Authorize]
    public class CompraController : BasicController
    {
        // POST: /Compra/Comprar
        [HttpPost]
        public IActionResult Comprar(long videojuegoId, decimal precio, string nombre, string email)
        {
            SessionInitialize();

            try
            {
                // 1. Obtener usuario actual
                var usuarioIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(usuarioIdStr))
                {
                    TempData["Error"] = "Usuario no identificado. Inicia sesión nuevamente.";
                    return RedirectToAction("Details", "Videojuego", new { id = videojuegoId });
                }

                if (!long.TryParse(usuarioIdStr, out long usuarioId) || usuarioId == 0)
                {
                    TempData["Error"] = "ID de usuario inválido";
                    return RedirectToAction("Details", "Videojuego", new { id = videojuegoId });
                }

                // 2. Crear repositorios
                var usuarioRepository = new UsuarioRepository(session);
                var videojuegoRepository = new VideojuegoRepository(session);
                var pedidoRepository = new PedidoRepository(session);
                var unitOfWork = new NHUnitOfWork(session);

                // 3. Verificar que el usuario y videojuego existen
                var usuario = usuarioRepository.GetById(usuarioId);
                if (usuario == null)
                {
                    TempData["Error"] = "Usuario no encontrado";
                    return RedirectToAction("Details", "Videojuego", new { id = videojuegoId });
                }

                var videojuego = videojuegoRepository.GetById(videojuegoId);
                if (videojuego == null)
                {
                    TempData["Error"] = "Videojuego no encontrado";
                    return RedirectToAction("Index", "Videojuego");
                }

                // 4. Crear pedido pendiente (sin añadir juegos al usuario todavía)
                unitOfWork.BeginTransaction();
                
                var pedido = new ApplicationCore.Domain.EN.Pedido
                {
                    Usuario = usuario,
                    Total = precio
                };
                
                // Agregar videojuego al pedido (no al usuario aún)
                pedido.Videojuegos.Add(videojuego);
                pedidoRepository.Add(pedido);
                
                unitOfWork.Commit();
                
                var pedidoId = pedido.Id;

                SessionClose();

                // 5. Redirigir a la confirmación de pago con Stripe
                return RedirectToAction("ConfirmarPago", new
                {
                    pedidoId = pedidoId,
                    userEmail = email
                });
            }
            catch (Exception ex)
            {
                SessionClose();
                TempData["Error"] = $"Error al procesar la compra: {ex.Message}";
                return RedirectToAction("Details", "Videojuego", new { id = videojuegoId });
            }
        }

        // GET: /Compra/ConfirmarPago
        public IActionResult ConfirmarPago(long pedidoId, string userEmail)
        {
            try
            {
                SessionInitialize();

                // Obtener el pedido
                var pedidoRepository = new PedidoRepository(session);
                var pedido = pedidoRepository.GetById(pedidoId);

                if (pedido == null)
                {
                    SessionClose();
                    TempData["Error"] = "Pedido no encontrado";
                    return RedirectToAction("Index", "Videojuego");
                }

                SessionClose();

                // Redirigir a StripeTestController para crear la sesión de pago
                return RedirectToAction("CreateCheckout", "StripeTest", new
                {
                    pedidoId = pedidoId,
                    userEmail = userEmail,
                    total = pedido.Total
                });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al confirmar pago: {ex.Message}";
                return RedirectToAction("Index", "Videojuego");
            }
        }

        // GET: /Compra/Exito
        public async Task<IActionResult> Exito(long pedidoId, string session_id)
        {
            SessionInitialize();
            
            try
            {
                // 1. Verificar el pago con Stripe (inyectar el servicio si es necesario)
                var stripeService = HttpContext.RequestServices.GetService<ApplicationCore.Domain.Services.IStripeService>();
                
                bool pagoVerificado = false;
                if (stripeService != null && !string.IsNullOrEmpty(session_id))
                {
                    pagoVerificado = await stripeService.VerifyPaymentAsync(session_id);
                }
                
                if (!pagoVerificado)
                {
                    SessionClose();
                    TempData["Error"] = "El pago no pudo ser verificado. Por favor, contacta con soporte.";
                    return RedirectToAction("Cancelado", new { pedidoId });
                }
                
                // 2. Obtener el pedido
                var pedidoRepository = new PedidoRepository(session);
                var pedido = pedidoRepository.GetById(pedidoId);
                
                if (pedido == null)
                {
                    SessionClose();
                    TempData["Error"] = "Pedido no encontrado";
                    return RedirectToAction("Index", "Videojuego");
                }
                
                // 3. Añadir videojuegos al usuario solo si el pago fue exitoso
                var usuarioRepository = new UsuarioRepository(session);
                var usuario = usuarioRepository.GetById(pedido.Usuario.Id);
                
                if (usuario != null)
                {
                    // Inicializar la colección de videojuegos del pedido
                    NHibernate.NHibernateUtil.Initialize(pedido.Videojuegos);
                    
                    var unitOfWork = new NHUnitOfWork(session);
                    unitOfWork.BeginTransaction();
                    
                    foreach (var videojuego in pedido.Videojuegos)
                    {
                        // Verificar que el usuario no tenga ya el juego
                        if (!usuario.Videojuegos.Any(v => v.Id == videojuego.Id))
                        {
                            usuario.Videojuegos.Add(videojuego);
                        }
                    }
                    
                    usuarioRepository.Update(usuario);
                    unitOfWork.Commit();
                    
                    // 4. Verificar y asignar insignias después de añadir el juego
                    VerificarYAsignarInsignias(usuario.Id);
                }
                
                SessionClose();
                
                ViewBag.PedidoId = pedidoId;
                ViewBag.SessionId = session_id;
                ViewBag.Mensaje = "¡Compra completada con éxito!";
                return View();
            }
            catch (Exception ex)
            {
                SessionClose();
                TempData["Error"] = $"Error al procesar el pago: {ex.Message}";
                return RedirectToAction("Index", "Videojuego");
            }
        }

        // GET: /Compra/Cancelado
        public IActionResult Cancelado(long pedidoId)
        {
            ViewBag.PedidoId = pedidoId;
            ViewBag.Mensaje = "Compra cancelada";
            return View();
        }

        // Método auxiliar para verificar y asignar insignias automáticamente
        private void VerificarYAsignarInsignias(long usuarioId)
        {
            try
            {
                var usuarioRepository = new UsuarioRepository(session);
                var insigniaRepository = new InsigniaRepository(session);
                var uow = new NHUnitOfWork(session);

                var usuario = usuarioRepository.GetById(usuarioId);
                if (usuario == null) return;

                // Forzar inicialización de colecciones lazy
                NHibernate.NHibernateUtil.Initialize(usuario.Videojuegos);
                NHibernate.NHibernateUtil.Initialize(usuario.Insignias);

                // Constantes para los desafíos
                const int requiredPurchased = 3;
                const string rutaInsigniaComprados = "/Insignias/Juegos_comprados.jpg";

                // Verificar insignia por juegos comprados
                int purchasedCount = usuario.Videojuegos?.Count ?? 0;
                
                Console.WriteLine($"[DEBUG COMPRA] Usuario ID: {usuarioId}");
                Console.WriteLine($"[DEBUG COMPRA] Juegos comprados: {purchasedCount}");
                Console.WriteLine($"[DEBUG COMPRA] Insignias actuales: {usuario.Insignias?.Count ?? 0}");
                
                if (purchasedCount >= requiredPurchased)
                {
                    Console.WriteLine($"[DEBUG COMPRA] Buscando insignia con ruta: {rutaInsigniaComprados}");
                    var todasInsignias = insigniaRepository.GetAll().ToList();
                    Console.WriteLine($"[DEBUG COMPRA] Total insignias en BD: {todasInsignias.Count}");
                    foreach (var i in todasInsignias)
                    {
                        Console.WriteLine($"[DEBUG COMPRA] Insignia BD: ID={i.Id}, Ruta={i.RutaDelImg}");
                    }
                    
                    var insigniaComprados = insigniaRepository.GetAll()
                        .FirstOrDefault(i => i.RutaDelImg == rutaInsigniaComprados);
                    
                    if (insigniaComprados != null)
                    {
                        Console.WriteLine($"[DEBUG COMPRA] Insignia encontrada: ID={insigniaComprados.Id}");
                        bool yaLaTiene = usuario.Insignias.Any(x => x.Id == insigniaComprados.Id);
                        Console.WriteLine($"[DEBUG COMPRA] Usuario ya tiene la insignia: {yaLaTiene}");
                        
                        if (!yaLaTiene)
                        {
                            Console.WriteLine($"[DEBUG COMPRA] Asignando insignia...");
                            usuario.Insignias.Add(insigniaComprados);
                            usuarioRepository.Update(usuario);
                            uow.SaveChanges();
                            Console.WriteLine($"[DEBUG COMPRA] Insignia asignada y guardada!");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[DEBUG COMPRA] ERROR: Insignia NO encontrada en BD!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG COMPRA] ERROR: {ex.Message}");
                Console.WriteLine($"[DEBUG COMPRA] Stack: {ex.StackTrace}");
            }
        }
    }
}