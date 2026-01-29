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
    public class InsigniaController : BasicController
    {
        // GET: InsigniaController
        public ActionResult Index()
        {
            SessionInitialize();
            InsigniaRepository insRepository = new InsigniaRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            InsigniaCEN insCEN = new InsigniaCEN(insRepository, uow);

            // ReadAll devuelve IEnumerable -> convertimos a IList
            IList<Insignia> listEN = insCEN.ReadAll().ToList();

            IEnumerable<InsigniaViewModel> listInsignia =
                new InsigniaAssembler().ConvertirListENToViewModel(listEN).ToList();

            SessionClose();
            return View(listInsignia);
        }

        // GET: InsigniaController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            InsigniaRepository insRepository = new InsigniaRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            InsigniaCEN insCEN = new InsigniaCEN(insRepository, uow);

            Insignia insEN = insCEN.ReadOID(id);
            InsigniaViewModel insView =
                new InsigniaAssembler().ConvertirENToViewModel(insEN);

            SessionClose();
            return View(insView);
        }

        // GET: InsigniaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: InsigniaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InsigniaViewModel ins)
        {
            SessionInitialize();

            if (session == null)
                throw new Exception("Session es null después de SessionInitialize");
            else if (!session.IsOpen)
                throw new Exception("Session está cerrada después de SessionInitialize");

            try
            {
                // Crear repositorio y unit of work con la sesión válida
                InsigniaRepository insRepo = new InsigniaRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);

                if (uow == null)
                    throw new Exception("NHUnitOfWork es null");

                // Pasar la instancia de uow, nunca null
                InsigniaCEN insigniaCEN = new InsigniaCEN(insRepo, uow);

                // Crear insignia
                insigniaCEN.New(
                    ins.Perfil,
                    ins.RutaDelImg
                );

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(ins);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creando nueva insignia", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: InsigniaController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            InsigniaRepository insRepository = new InsigniaRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            InsigniaCEN insCEN = new InsigniaCEN(insRepository, uow);

            Insignia insEN = insCEN.ReadOID(id);
            InsigniaViewModel insView =
                new InsigniaAssembler().ConvertirENToViewModel(insEN);

            SessionClose();
            return View(insView);
        }

        // POST: InsigniaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, InsigniaViewModel ins)
        {
            SessionInitialize();
            try
            {
                InsigniaRepository insRepository = new InsigniaRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                InsigniaCEN insCEN = new InsigniaCEN(insRepository, uow);

                insCEN.Modify(id, ins.Perfil, ins.RutaDelImg);

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(ins);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar insignia", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: InsigniaController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();

            try
            {
                InsigniaRepository insRepository = new InsigniaRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                InsigniaCEN insCEN = new InsigniaCEN(insRepository, uow);

                insCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: InsigniaController/Delete/5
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
