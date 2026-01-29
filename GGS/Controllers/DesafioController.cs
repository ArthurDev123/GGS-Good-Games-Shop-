using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using GGS.Models;
using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Repositories;
using GGS.Assemblers;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace GGS.Controllers
{
    public class DesafioController : BasicController
    {
        // GET: /Desafio/MisDesafios
        [Authorize]
        public IActionResult MisDesafios()
        {
            // Construir la lista de desafíos reutilizando DesafioViewModel
            var desafios = new List<DesafioViewModel>
            {
                new DesafioViewModel
                {
                    Id = 1,
                    Nombre = "Juegos comprados",
                    Descripcion = "Compra 3 juegos para obtener la insignia"
                },
                new DesafioViewModel
                {
                    Id = 2,
                    Nombre = "Amo los videojuegos",
                    Descripcion = "Acumula 15 horas de juego"
                }
            };

            // Valores por defecto/umbral
            int purchasedCount = 0;
            double playHours = 0.0;
            const int requiredPurchased = 3;
            const double requiredPlayHours = 15.0;

            // Rutas de imagen usadas en el seed para identificar insignias
            const string rutaInsigniaComprados = "/Insignias/Juegos_comprados.jpg";
            const string rutaInsigniaAmoVJ = "/Insignias/Amos_los_videojuegos.jpg";

            // Si el usuario está autenticado, obtener datos reales desde la BD
            if (User?.Identity?.IsAuthenticated == true)
            {
                var usuarioIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(usuarioIdStr) && long.TryParse(usuarioIdStr, out long usuarioId))
                {
                    SessionInitialize();
                    try
                    {
                        var usuarioRepository = new UsuarioRepository(session);
                        var insigniaRepository = new InsigniaRepository(session);
                        var uow = new NHUnitOfWork(session);

                        var usuario = usuarioRepository.GetById(usuarioId);
                        if (usuario != null)
                        {
                            // Forzar inicialización de colecciones lazy
                            NHibernate.NHibernateUtil.Initialize(usuario.Videojuegos);
                            NHibernate.NHibernateUtil.Initialize(usuario.Insignias);

                            // Número de videojuegos comprados = colección Videojuegos del usuario
                            purchasedCount = usuario.Videojuegos?.Count ?? 0;

                            // Intentar obtener horas jugadas desde varias propiedades posibles (sin introducir dependencias nuevas)
                            var posiblesNombresHoras = new[] {
                                "HorasJugadas", "PlayHours", "TotalHorasJugadas",
                                "TotalPlayTimeHours", "TiempoJugadoHoras", "TotalPlayHours"
                            };

                            foreach (var nombre in posiblesNombresHoras)
                            {
                                var prop = usuario.GetType().GetProperty(nombre);
                                if (prop == null) continue;
                                var val = prop.GetValue(usuario);
                                if (val == null) continue;

                                if (val is double d) { playHours = d; break; }
                                if (val is float f) { playHours = f; break; }
                                if (val is int i) { playHours = i; break; }
                                if (double.TryParse(val.ToString(), out var parsed)) { playHours = parsed; break; }
                            }

                            // Asignación automática de insignia por "Juegos comprados"
                            if (purchasedCount >= requiredPurchased)
                            {
                                var insigniaComprados = insigniaRepository.GetAll().FirstOrDefault(i => i.RutaDelImg == rutaInsigniaComprados);
                                if (insigniaComprados != null && !usuario.Insignias.Any(x => x.Id == insigniaComprados.Id))
                                {
                                    usuario.Insignias.Add(insigniaComprados);
                                    usuarioRepository.Update(usuario);
                                    uow.SaveChanges();
                                }
                            }

                            // Asignación automática de insignia por "Amo los videojuegos" (horas)
                            if (playHours >= requiredPlayHours)
                            {
                                var insigniaAmo = insigniaRepository.GetAll().FirstOrDefault(i => i.RutaDelImg == rutaInsigniaAmoVJ);
                                if (insigniaAmo != null && !usuario.Insignias.Any(x => x.Id == insigniaAmo.Id))
                                {
                                    usuario.Insignias.Add(insigniaAmo);
                                    usuarioRepository.Update(usuario);
                                    uow.SaveChanges();
                                }
                            }
                        }
                    }
                    finally
                    {
                        SessionClose();
                    }
                }
            }

            ViewBag.PurchasedCount = purchasedCount;
            ViewBag.RequiredForPurchasedBadge = requiredPurchased;
            ViewBag.PlayHours = Math.Round(playHours, 2);
            ViewBag.RequiredPlayHours = requiredPlayHours;

            return View(desafios);
        }

        // GET: DesafioController
        public ActionResult Index()
        {
            SessionInitialize();
            DesafioRepository desRepository = new DesafioRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            DesafioCEN desCEN = new DesafioCEN(desRepository, uow);

            // ReadAll devuelve IEnumerable -> convertimos a IList
            IList<Desafio> listEN = desCEN.ReadAll().ToList(); // requiere using System.Linq;

            IEnumerable<DesafioViewModel> listDesafio = new DesafioAssembler().ConvertirListENToViewModel(listEN).ToList();
            SessionClose();
            return View(listDesafio);

        }

        // GET: DesafioController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            DesafioRepository desRepository = new DesafioRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            DesafioCEN desCEN = new DesafioCEN(desRepository, uow);

            Desafio desEN = desCEN.ReadOID(id);
            DesafioViewModel desView = new DesafioAssembler().ConvertirENToViewModel(desEN);
            SessionClose();
            return View(desView);
        }

        // GET: DesafioController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DesafioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DesafioViewModel des)
        {
            SessionInitialize();
            if (session == null)
                throw new Exception("Session es null después de SessionInitialize");
            else if (!session.IsOpen)
                throw new Exception("Session está cerrada después de SessionInitialize");


            try
            {
                // Crear repositorio y unit of work con la sesión válida
                DesafioRepository desRepo = new DesafioRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                if (uow == null)
                    throw new Exception("NHUnitOfWork es null");

                // Pasar la instancia de uow, nunca null
                DesafioCEN desafioCEN = new DesafioCEN(desRepo, uow);

                // Crear desafio
                desafioCEN.New(
                    des.Nombre,
                    des.Descripcion
                );

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(des);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creando nuevo desafio", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: DesafioController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            DesafioRepository desRepository = new DesafioRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            DesafioCEN desCEN = new DesafioCEN(desRepository, uow);

            Desafio desEN = desCEN.ReadOID(id);
            DesafioViewModel desView = new DesafioAssembler().ConvertirENToViewModel(desEN);
            SessionClose();
            return View(desView);
        }

        // POST: DesafioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, DesafioViewModel des)
        {
            SessionInitialize();
            try
            {
                DesafioRepository desRepository = new DesafioRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                DesafioCEN desCEN = new DesafioCEN(desRepository, uow);
                desCEN.Modify(id, des.Nombre, des.Descripcion);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(des);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar desafio", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: DesafioController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();

            try
            {
                DesafioRepository desRepository = new DesafioRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                DesafioCEN desCEN = new DesafioCEN(desRepository, uow);

                desCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: DesafioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
