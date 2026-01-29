using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Enums;
using ApplicationCore.Domain.Repositories;
using GGS.Assemblers;
using GGS.Models;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GGS.Controllers
{
    public class ReporteController : BasicController
    {
        // GET: ReporteController
        public ActionResult Index()
        {
            if (!IsUserAuthenticated())
            {
                // Redirigir al login si no está autenticado
                return RedirectToAction("Login", "Usuario", new { returnUrl = Url.Action("Index", "Reporte") });
            }
            
            // Verificar que el usuario sea Admin
            if (!User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Home");
            }

            SessionInitialize();
            ReporteRepository repRepository = new ReporteRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            ReporteCEN repCEN = new ReporteCEN(repRepository, uow);

            // ReadAll devuelve IEnumerable -> convertimos a IList
            IList<Reporte> listEN = repCEN.ReadAll().ToList(); // requiere using System.Linq;

            IEnumerable<ReporteViewModel> listReporte = new ReporteAssembler().ConvertirListENToViewModel(listEN).ToList();
            
            ViewBag.IsAdmin = User.IsInRole("Admin");
            
            SessionClose();
            return View(listReporte);
        }

        // GET: ReporteController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            ReporteRepository repRepository = new ReporteRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            ReporteCEN repCEN = new ReporteCEN(repRepository, uow);

            Reporte? repEN = repCEN.ReadOID(id);
            if (repEN == null)
            {
                SessionClose();
                return NotFound();
            }
            ReporteViewModel repView = new ReporteAssembler().ConvertirENToViewModel(repEN);
            
            ViewBag.IsAdmin = User.IsInRole("Admin");
            
            SessionClose();
            return View(repView);
        }

        // GET: ReporteController/Create
        // GET: ReporteController/Create
        public ActionResult Create()
        {
            if (!IsUserAuthenticated())
            {
                // Redirigir al login si no está autenticado
                return RedirectToAction("Login", "Usuario", new { returnUrl = Url.Action("Create", "Reporte") });
            }

            SessionInitialize();

            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();

                IList<ReporteViewModel> reportesUsuario = new List<ReporteViewModel>();

                if (currentUserId > 0)
                {
                    ReporteRepository repRepository = new ReporteRepository(session);
                    NHUnitOfWork uow = new NHUnitOfWork(session);
                    ReporteCEN repCEN = new ReporteCEN(repRepository, uow);

                    // Obtener todos los reportes
                    var todosReportes = repCEN.ReadAll().ToList();

                    // Filtrar por el usuario actual
                    // Basado en el modelo Reporte.cs, tiene una propiedad Usuario
                    var reportesFiltrados = todosReportes
                        .Where(r => r.Usuario != null && r.Usuario.Id == currentUserId)
                        .ToList();

                    // Convertir a ViewModel
                    reportesUsuario = new ReporteAssembler().ConvertirListENToViewModel(reportesFiltrados);

                    // Pasar datos a la vista
                    ViewBag.CurrentUserId = currentUserId;
                    ViewBag.CurrentUserName = currentUserName;
                }
                else
                {
                    ViewBag.CurrentUserId = 0;
                    ViewBag.CurrentUserName = "";
                }

                ViewBag.ReportesUsuario = reportesUsuario;
                return View();
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: ReporteController/Create
        // POST: ReporteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize] // Asegurar que solo usuarios autenticados puedan crear reportes
        public ActionResult Create(ReporteViewModel rep)
        {
            if (!IsUserAuthenticated())
            {
                return RedirectToAction("Login", "Usuario");
            }

            SessionInitialize();

            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();

                if (currentUserId == 0)
                {
                    ModelState.AddModelError("", "Debe iniciar sesión para crear un reporte.");
                    return View(rep);
                }

                // Obtener el usuario desde la base de datos para asignarlo al reporte
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                var usuario = usuarioRepository.GetById(currentUserId);

                if (usuario == null)
                {
                    ModelState.AddModelError("", "Usuario no encontrado.");
                    return View(rep);
                }

                // Crear el reporte EN para asignar el usuario
                var reporteEN = new Reporte
                {
                    UsuarioReportado = rep.UsuarioReportado,
                    Motivo = rep.Motivo,
                    Fecha = DateTime.Now, // Fecha actual automática
                    Estado = ApplicationCore.Domain.Enums.EstadoReporte.SinSolucionar, // Estado por defecto
                    Usuario = usuario // Asignar el usuario que crea el reporte
                };

                ReporteRepository repRepo = new ReporteRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);

                // Guardar el reporte
                repRepo.Add(reporteEN);
                uow.SaveChanges();

                return RedirectToAction(nameof(Create));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(rep);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error creando el reporte: " + ex.Message);
                return View(rep);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: ReporteController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            ReporteRepository repRepository = new ReporteRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            ReporteCEN repCEN = new ReporteCEN(repRepository, uow);

            Reporte? repEN = repCEN.ReadOID(id);
            if (repEN == null)
            {
                SessionClose();
                return NotFound();
            }
            ReporteViewModel repView = new ReporteAssembler().ConvertirENToViewModel(repEN);
            SessionClose();
            return View(repView);
        }

        // POST: ReporteController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ReporteViewModel rep)
        {
            SessionInitialize();
            try
            {
                ReporteRepository repRepository = new ReporteRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                ReporteCEN repCEN = new ReporteCEN(repRepository, uow);
                
                repCEN.Modify(id, rep.UsuarioReportado, rep.Motivo, rep.Fecha, rep.Estado);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(rep);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar reporte", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: ReporteController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();

            try
            {
                ReporteRepository repRepository = new ReporteRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                ReporteCEN repCEN = new ReporteCEN(repRepository, uow);

                repCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: ReporteController/Delete/5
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

        // POST: ReporteController/CambiarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult CambiarEstado(int id, string nuevoEstado, string returnUrl)
        {
            SessionInitialize();

            try
            {
                ReporteRepository repRepository = new ReporteRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                ReporteCEN repCEN = new ReporteCEN(repRepository, uow);

                // Obtener el reporte actual
                Reporte? reporte = repCEN.ReadOID(id);
                if (reporte == null)
                {
                    SessionClose();
                    return NotFound();
                }

                // Convertir el string a EstadoReporte
                EstadoReporte estadoReporte;
                if (!Enum.TryParse(nuevoEstado, out estadoReporte))
                {
                    ModelState.AddModelError(string.Empty, "Estado no válido");
                    SessionClose();
                    return RedirectToAction(nameof(Index));
                }

                // Modificar el reporte con el nuevo estado
                repCEN.Modify(
                    id,
                    reporte.UsuarioReportado,
                    reporte.Motivo,
                    reporte.Fecha,
                    estadoReporte
                );

                SessionClose();

                // Redirigir según el returnUrl
                if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Contains("Details"))
                {
                    return RedirectToAction(nameof(Details), new { id });
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al cambiar el estado: " + ex.Message);
                SessionClose();
                return RedirectToAction(nameof(Index));
            }
        }

        // Métodos para obtener el usuario actual desde los claims
        private long GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && long.TryParse(userIdClaim, out long userId))
            {
                return userId;
            }
            return 0; // 0 indica que no hay usuario autenticado
        }

        private string GetCurrentUserName()
        {
            return User.Identity?.Name ?? string.Empty;
        }

        private bool IsUserAuthenticated()
        {
            return User.Identity?.IsAuthenticated == true;
        }
    }
}