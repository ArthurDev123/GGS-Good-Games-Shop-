using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Enums;
using ApplicationCore.Domain.Repositories;
using GGS.Assemblers;
using GGS.Models;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims; 

namespace GGS.Controllers
{
   

    public class SoporteController : BasicController
    {
        // GET: SoporteController (Index - Lista de solicitudes)
        public ActionResult Index()
        {
            if (!IsUserAuthenticated())
            {
                return RedirectToAction("Login", "Usuario", new { returnUrl = Url.Action("Index", "Soporte") });
            }
            
            // Verificar que el usuario sea Admin
            if (!User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Home");
            }

            SessionInitialize();

            try
            {
                var isAdmin = User.IsInRole("Admin");
                var currentUserId = GetCurrentUserId();

                SoporteRepository soporteRepository = new SoporteRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                SoporteCEN soporteCEN = new SoporteCEN(soporteRepository, uow);

                // Obtener todos los soportes
                var todosSoportes = soporteCEN.ReadAll().ToList();

                IList<Soporte> soportesFiltrados;

                if (isAdmin)
                {
                    // Admin ve todas las solicitudes
                    soportesFiltrados = todosSoportes;
                    ViewBag.IsAdmin = true;
                    ViewBag.PageTitle = "Solicitudes Recibidas";
                }
                else
                {
                    // Usuario normal solo ve sus propias solicitudes
                    soportesFiltrados = todosSoportes
                        .Where(s => s.Usuario != null && s.Usuario.Id == currentUserId)
                        .ToList();
                    ViewBag.IsAdmin = false;
                    ViewBag.PageTitle = "Mis Solicitudes";
                }

                // Convertir a ViewModel
                var soportesVM = new SoporteAssembler().ConvertirListENToViewModel(soportesFiltrados);

                SessionClose();
                return View(soportesVM);
            }
            catch (Exception ex)
            {
                SessionClose();
                TempData["ErrorMessage"] = $"Error al cargar las solicitudes: {ex.Message}";
                return RedirectToAction("Index", "Home");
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

        // POST: SoporteController/CambiarEstado (Admin cambia estado de solicitud)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarEstado(int id, string nuevoEstado, string returnUrl)
        {
            if (!User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "No tiene permisos para realizar esta acción.";
                return RedirectToAction(nameof(Index));
            }

            SessionInitialize();

            try
            {
                SoporteRepository soporteRepository = new SoporteRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);

                // Obtener el soporte
                var soporte = soporteRepository.GetById(id);
                if (soporte == null)
                {
                    TempData["ErrorMessage"] = "Solicitud no encontrada.";
                    SessionClose();
                    return RedirectToAction(nameof(Index));
                }

                // Convertir string a enum
                if (Enum.TryParse<EstadoSoporte>(nuevoEstado, out var estadoEnum))
                {
                    soporte.Estado = estadoEnum;
                    soporteRepository.Update(soporte);
                    unitOfWork.SaveChanges();

                    TempData["SuccessMessage"] = $"Estado actualizado a '{nuevoEstado}' correctamente.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Estado no válido.";
                }

                SessionClose();
                
                // Redirigir a Details si viene de ahí, o a Index por defecto
                if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Contains("Details"))
                {
                    return RedirectToAction(nameof(Details), new { id = id });
                }
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                SessionClose();
                TempData["ErrorMessage"] = $"Error al cambiar estado: {ex.Message}";
                
                // Redirigir a Details si viene de ahí, o a Index por defecto
                if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Contains("Details"))
                {
                    return RedirectToAction(nameof(Details), new { id = id });
                }
                
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: SoporteController/Create
        public ActionResult Create()
        {
            if (!IsUserAuthenticated())
            {
                // Redirigir al login si no está autenticado
                return RedirectToAction("Login", "Usuario", new { returnUrl = Url.Action("Create", "Soporte") });
            }

            SessionInitialize();

            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();

                IList<SoporteViewModel> soportesUsuario = new List<SoporteViewModel>();

                if (currentUserId > 0)
                {
                    SoporteRepository soporteRepository = new SoporteRepository(session);
                    NHUnitOfWork uow = new NHUnitOfWork(session);
                    SoporteCEN soporteCEN = new SoporteCEN(soporteRepository, uow);

                    // Obtener todos los soportes
                    var todosSoportes = soporteCEN.ReadAll().ToList();

                    // Filtrar por el usuario actual
                    var soportesFiltrados = todosSoportes
                        .Where(s => s.Usuario != null && s.Usuario.Id == currentUserId)
                        .ToList();

                    // Convertir a ViewModel
                    soportesUsuario = new SoporteAssembler().ConvertirListENToViewModel(soportesFiltrados);

                    // Pasar datos a la vista
                    ViewBag.CurrentUserId = currentUserId;
                    ViewBag.CurrentUserName = currentUserName;
                }
                else
                {
                    ViewBag.CurrentUserId = 0;
                    ViewBag.CurrentUserName = "";
                }

                ViewBag.SoportesUsuario = soportesUsuario;
                return View();
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: SoporteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SoporteViewModel soporte)
        {
            if (!IsUserAuthenticated())
            {
                return RedirectToAction("Login", "Usuario");
            }

            SessionInitialize();
            try
            {
                if (!ModelState.IsValid)
                {
                    SessionClose();
                    return View(soporte);
                }

                var currentUserId = GetCurrentUserId();

                if (currentUserId == 0)
                {
                    ModelState.AddModelError("", "Debe iniciar sesión para crear una solicitud de soporte.");
                    SessionClose();
                    return View(soporte);
                }

                // Obtener el usuario desde la base de datos para asignarlo al soporte
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                var usuario = usuarioRepository.GetById(currentUserId);

                if (usuario == null)
                {
                    ModelState.AddModelError("", "Usuario no encontrado.");
                    SessionClose();
                    return View(soporte);
                }

                SoporteRepository soporteRepository = new SoporteRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);

                // Convertir el estado del string al enum
                EstadoSoporte estado;
                if (!Enum.TryParse(soporte.Estado, out estado))
                {
                    estado = EstadoSoporte.SinSolucionar; // Estado por defecto
                }

                // Crear el soporte EN para asignar el usuario
                var soporteEN = new Soporte
                {
                    Nombre = soporte.Nombre,
                    Descripcion = soporte.Descripcion,
                    Estado = estado,
                    Usuario = usuario // Asignar el usuario que crea el soporte
                };

                // Guardar el soporte
                soporteRepository.Add(soporteEN);
                unitOfWork.SaveChanges();

                return RedirectToAction(nameof(Create));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(soporte);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al crear soporte: " + ex.Message);
                return View(soporte);
            }
            finally
            {
                SessionClose();
            }
        }
        // GET: SoporteController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            SoporteRepository soporteRepository = new SoporteRepository(session);
            NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
            SoporteCEN soporteCEN = new SoporteCEN(soporteRepository, unitOfWork);

            Soporte soporteEN = soporteCEN.ReadOID(id);
            SoporteViewModel soporteVM = new SoporteAssembler().ConvertirENToViewModel(soporteEN);
            
            // Verificar si el usuario es administrador
            bool isAdmin = User.IsInRole("Admin");
            ViewBag.IsAdmin = isAdmin;
            
            SessionClose();
            return View(soporteVM);
        }

 

        // GET: SoporteController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            SoporteRepository soporteRepository = new SoporteRepository(session);
            NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
            SoporteCEN soporteCEN = new SoporteCEN(soporteRepository, unitOfWork);

            Soporte soporteEN = soporteCEN.ReadOID((long)id);
            SoporteViewModel soporteVM = new SoporteAssembler().ConvertirENToViewModel(soporteEN);
            SessionClose();

            return View(soporteVM);
        }

        // POST: SoporteController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, SoporteViewModel soporte)
        {
            SessionInitialize();
            try
            {
                if (!ModelState.IsValid)
                {
                    SessionClose();
                    return View(soporte);
                }

                SoporteRepository soporteRepository = new SoporteRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                SoporteCEN soporteCEN = new SoporteCEN(soporteRepository, unitOfWork);
                
                EstadoSoporte estado = (EstadoSoporte)Enum.Parse(typeof(EstadoSoporte), soporte.Estado);
                soporteCEN.Modify((long)id, soporte.Nombre, soporte.Descripcion, estado);
                
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(soporte);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(soporte);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al editar soporte: " + ex.Message);
                return View(soporte);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: SoporteController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();
            try
            {
                SoporteRepository soporteRepository = new SoporteRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                SoporteCEN soporteCEN = new SoporteCEN(soporteRepository, unitOfWork);
                
                // Convert int to long for CEN method
                Soporte soporteEN = soporteCEN.ReadOID((long)id);
                if (soporteEN == null)
                {
                    TempData["ErrorMessage"] = "Soporte no encontrado.";
                    return RedirectToAction(nameof(Index));
                }
                
                SoporteViewModel soporteVM = new SoporteAssembler().ConvertirENToViewModel(soporteEN);
                
                // Check if the support can be deleted (business rule validation)
                if (soporteEN.Estado != EstadoSoporte.Resuelto && soporteEN.Estado != EstadoSoporte.Cerrado)
                {
                    TempData["ErrorMessage"] = $"Solo se pueden eliminar soportes resueltos o cerrados. Estado actual: {soporteEN.Estado}";
                    return RedirectToAction(nameof(Index));
                }
                
                return View(soporteVM);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al obtener soporte: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: SoporteController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SessionInitialize();
            try
            {
                SoporteRepository soporteRepository = new SoporteRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                SoporteCEN soporteCEN = new SoporteCEN(soporteRepository, unitOfWork);
                
                // Convert int to long for CEN method
                soporteCEN.Destroy((long)id);
                TempData["SuccessMessage"] = "Soporte eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al eliminar soporte: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }
    }
}
