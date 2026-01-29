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
    public class PedidoController : BasicController
    {
        // GET: PedidoController
        public ActionResult Index()
        {
            SessionInitialize();
            PedidoRepository pedRepository = new PedidoRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            PedidoCEN pedCEN = new PedidoCEN(pedRepository, uow);

            // ReadAll devuelve IEnumerable -> convertimos a IList
            IList<Pedido> listEN = pedCEN.ReadAll().ToList(); // requiere using System.Linq;

            IEnumerable<PedidoViewModel> listPedido = new PedidoAssembler().ConvertirListENToViewModel(listEN).ToList();
            SessionClose();
            return View(listPedido);
        }

        // GET: PedidoController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            PedidoRepository pedRepository = new PedidoRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            PedidoCEN pedCEN = new PedidoCEN(pedRepository, uow);

            Pedido? pedEN = pedCEN.ReadOID(id);
            if (pedEN == null)
            {
                SessionClose();
                return NotFound();
            }
            PedidoViewModel pedView = new PedidoAssembler().ConvertirENToViewModel(pedEN);
            SessionClose();
            return View(pedView);
        }

        // GET: PedidoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PedidoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PedidoViewModel ped)
        {
            SessionInitialize();
            if (session == null)
                throw new Exception("Session es null después de SessionInitialize");
            else if (!session.IsOpen)
                throw new Exception("Session está cerrada después de SessionInitialize");

            try
            {
                // Crear repositorio y unit of work con la sesión válida
                PedidoRepository pedRepo = new PedidoRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                if (uow == null)
                    throw new Exception("NHUnitOfWork es null");

                // Pasar la instancia de uow, nunca null
                PedidoCEN pedidoCEN = new PedidoCEN(pedRepo, uow);

                // Obtener el usuario si se proporciona un ID
                Usuario? usuario = null;
                if (ped.UsuarioId.HasValue)
                {
                    UsuarioRepository usuarioRepo = new UsuarioRepository(session);
                    UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepo, uow);
                    usuario = usuarioCEN.ReadOID(ped.UsuarioId.Value);
                }

                if (usuario == null)
                    throw new ArgumentException("Debe seleccionar un usuario válido");

                // Crear pedido
                pedidoCEN.New(
                    ped.Total,
                    usuario
                );

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(ped);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creando nuevo pedido", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: PedidoController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            PedidoRepository pedRepository = new PedidoRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            PedidoCEN pedCEN = new PedidoCEN(pedRepository, uow);

            Pedido? pedEN = pedCEN.ReadOID(id);
            if (pedEN == null)
            {
                SessionClose();
                return NotFound();
            }
            PedidoViewModel pedView = new PedidoAssembler().ConvertirENToViewModel(pedEN);
            SessionClose();
            return View(pedView);
        }

        // POST: PedidoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PedidoViewModel ped)
        {
            SessionInitialize();
            try
            {
                PedidoRepository pedRepository = new PedidoRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                PedidoCEN pedCEN = new PedidoCEN(pedRepository, uow);
                pedCEN.Modify(id, ped.Total);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(ped);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar pedido", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: PedidoController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();

            try
            {
                PedidoRepository pedRepository = new PedidoRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                PedidoCEN pedCEN = new PedidoCEN(pedRepository, uow);

                pedCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: PedidoController/Delete/5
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