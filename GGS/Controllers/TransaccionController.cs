using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Enums;
using GGS.Assemblers;
using GGS.Models;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace GGS.Controllers
{
    public class TransaccionController : BasicController
    {
        // GET: TransaccionController
        public ActionResult Index()
        {
            SessionInitialize();
            TransaccionRepository transaccionRepository = new TransaccionRepository(session);
            NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
            TransaccionCEN transaccionCEN = new TransaccionCEN(transaccionRepository, nHUnitOfWork);

            IList<Transaccion> transacciones = transaccionCEN.ReadAll().ToList();
            IEnumerable<TransaccionViewModel> list = new TransaccionAssembler().ConvertirListENToViewModel(transacciones).ToList();
            SessionClose();

            return View(list);
        }

        // GET: TransaccionController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            TransaccionRepository transaccionRepository = new TransaccionRepository(session);
            NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
            TransaccionCEN transaccionCEN = new TransaccionCEN(transaccionRepository, nHUnitOfWork);

            Transaccion transaccion = transaccionCEN.ReadOID(id);
            TransaccionViewModel transaccionVM = new TransaccionAssembler().ConvertirENToViewModel(transaccion);
            SessionClose();
            return View(transaccionVM);
        }

        // GET: TransaccionController/Create
        // GET: TransaccionController/Create
        public ActionResult Create()
        {
            // Puedes cargar datos necesarios para dropdowns aquí si es necesario
            return View();
        }

        // POST: TransaccionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TransaccionViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                SessionInitialize();

                TransaccionRepository transaccionRepository = new TransaccionRepository(session);
                NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
                TransaccionCEN transaccionCEN = new TransaccionCEN(transaccionRepository, nHUnitOfWork);

                // Obtener el usuario existente
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                NHUnitOfWork usuarioUnitOfWork = new NHUnitOfWork(session);
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, usuarioUnitOfWork);

                // Usar el Usuario del modelo
                Usuario usuario = usuarioCEN.ReadOID(model.Usuario);

                if (usuario == null)
                {
                    ModelState.AddModelError("Usuario", "El usuario especificado no existe.");
                    SessionClose();
                    return View(model);
                }

                // Crear la transacción
                transaccionCEN.New(
                    model.Fecha,
                    (decimal)model.Total,
                    model.MetodoPago,
                    (TipoOperacion)Enum.Parse(typeof(TipoOperacion), model.TipoOperacion),
                    usuario
                );

                SessionClose();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the exception
                ModelState.AddModelError("", "Ocurrió un error al crear la transacción: " + ex.Message);
                return View(model);
            }
        }

        // GET: TransaccionController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            TransaccionRepository transRepository = new TransaccionRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            TransaccionCEN transCEN = new TransaccionCEN(transRepository, uow);

            Transaccion transEN = transCEN.ReadOID(id);
            TransaccionViewModel transView = new TransaccionAssembler().ConvertirENToViewModel(transEN);
            SessionClose();
            return View(transView);
        }

        // POST: TransaccionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, TransaccionViewModel trans)
        {
            SessionInitialize();
            try
            {
                if (!ModelState.IsValid)
                {
                    SessionClose();
                    return View(trans);
                }

                TransaccionRepository transRepository = new TransaccionRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                TransaccionCEN transCEN = new TransaccionCEN(transRepository, uow);
                
                // Convert TipoOperacion string to enum
                TipoOperacion tipoOp = (TipoOperacion)Enum.Parse(typeof(TipoOperacion), trans.TipoOperacion);
                
                transCEN.Modify(id, trans.Fecha, (decimal)trans.Total, trans.MetodoPago, tipoOp);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(trans);
            }
            catch (Exception ex)
            {
                // Registrar/loguear ex y mostrar error apropiado
                ModelState.AddModelError(string.Empty, "Error al editar transacción: " + ex.Message);
                return View(trans);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: TransaccionController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();
            try
            {
                TransaccionRepository transaccionRepository = new TransaccionRepository(session);
                NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
                TransaccionCEN transaccionCEN = new TransaccionCEN(transaccionRepository, nHUnitOfWork);
                
                // Get the transaction to show confirmation view
                Transaccion transaccion = transaccionCEN.ReadOID(id);
                if (transaccion == null)
                {
                    return NotFound();
                }
                
                TransaccionViewModel transaccionVM = new TransaccionAssembler().ConvertirENToViewModel(transaccion);
                return View(transaccionVM);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al obtener la transacción: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: TransaccionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SessionInitialize();
            try
            {
                TransaccionRepository transaccionRepository = new TransaccionRepository(session);
                NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
                TransaccionCEN transaccionCEN = new TransaccionCEN(transaccionRepository, nHUnitOfWork);
                
                transaccionCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al eliminar la transacción: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }
    }
}
