using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Repositories;
using GGS.Assemblers;
using GGS.Models;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GGS.Controllers
{
    public class ModeradorController : BasicController
    {
        // GET: ModeradorController
        public ActionResult Index()
        {
            SessionInitialize();
            ModeradorRepository modRepository = new ModeradorRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            ModeradorCEN modCEN = new ModeradorCEN(modRepository, uow);

            // ReadAll devuelve IEnumerable -> convertimos a IList
            IList<Moderador> listEN = modCEN.ReadAll().ToList(); // requiere using System.Linq;

            IEnumerable<ModeradorViewModel> listModerador = new ModeradorAssembler().ConvertirListENToViewModel(listEN).ToList();
            SessionClose();
            return View(listModerador);
        }

        // GET: ModeradorController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            ModeradorRepository modRepository = new ModeradorRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            ModeradorCEN modCEN = new ModeradorCEN(modRepository, uow);

            Moderador? modEN = modCEN.ReadOID(id);
            if (modEN == null)
            {
                SessionClose();
                return NotFound();
            }
            ModeradorViewModel modView = new ModeradorAssembler().ConvertirENToViewModel(modEN);
            SessionClose();
            return View(modView);
        }

        // GET: ModeradorController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ModeradorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ModeradorViewModel mod)
        {
            SessionInitialize();
            if (session == null)
                throw new Exception("Session es null después de SessionInitialize");
            else if (!session.IsOpen)
                throw new Exception("Session está cerrada después de SessionInitialize");

            try
            {
                // Validar que las contraseñas coincidan
                if (mod.Contraseña != mod.ConfirmarContraseña)
                {
                    ModelState.AddModelError("ConfirmarContraseña", "Las contraseñas no coinciden.");
                    return View(mod);
                }

                // Crear repositorio y unit of work con la sesión válida
                ModeradorRepository modRepo = new ModeradorRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                if (uow == null)
                    throw new Exception("NHUnitOfWork es null");

                // Pasar la instancia de uow, nunca null
                ModeradorCEN moderadorCEN = new ModeradorCEN(modRepo, uow);

                // Crear moderador
                moderadorCEN.New(
                    mod.Correo,
                    mod.Contraseña
                );

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(mod);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creando nuevo moderador", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: ModeradorController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            ModeradorRepository modRepository = new ModeradorRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            ModeradorCEN modCEN = new ModeradorCEN(modRepository, uow);

            Moderador? modEN = modCEN.ReadOID(id);
            if (modEN == null)
            {
                SessionClose();
                return NotFound();
            }
            ModeradorViewModel modView = new ModeradorAssembler().ConvertirENToViewModel(modEN);
            SessionClose();
            return View(modView);
        }

        // POST: ModeradorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ModeradorViewModel mod)
        {
            SessionInitialize();
            try
            {
                // Validar que las contraseñas coincidan
                if (mod.Contraseña != mod.ConfirmarContraseña)
                {
                    ModelState.AddModelError("ConfirmarContraseña", "Las contraseñas no coinciden.");
                    return View(mod);
                }

                ModeradorRepository modRepository = new ModeradorRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                ModeradorCEN modCEN = new ModeradorCEN(modRepository, uow);
                
                modCEN.Modify(id, mod.Correo, mod.Contraseña);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(mod);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar moderador", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: ModeradorController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();

            try
            {
                ModeradorRepository modRepository = new ModeradorRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                ModeradorCEN modCEN = new ModeradorCEN(modRepository, uow);

                modCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: ModeradorController/Delete/5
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