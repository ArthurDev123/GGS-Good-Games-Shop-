using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
using GGS.Assemblers;
using GGS.Models;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GGS.Controllers
{
    public class VendedorController : BasicController
    {
        // GET: VendedorController
        public ActionResult Index()
        {
            SessionInitialize();
            VendedorRepository vendedorRepository = new VendedorRepository(session);
            NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
            VendedorCEN vendedorCEN = new VendedorCEN(vendedorRepository, unitOfWork);

            IList<Vendedor> vendedores = vendedorCEN.ReadAll().ToList();
            IEnumerable<VendedorViewModel> listVendedores = new VendedorAssembler().ConvertirListENToViewModel(vendedores).ToList();
            SessionClose();

            return View(listVendedores);
        }

        // GET: VendedorController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            VendedorRepository vendedorRepository = new VendedorRepository(session);
            NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
            VendedorCEN vendedorCEN = new VendedorCEN(vendedorRepository, unitOfWork);
            Vendedor? vendedor = vendedorCEN.ReadOID(id);
            VendedorViewModel vendedorViewModel = new VendedorAssembler().ConvertirENToViewModel(vendedor!);
            SessionClose();
            return View(vendedorViewModel);
        }

        // GET: VendedorController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: VendedorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VendedorViewModel model)
        {
            SessionInitialize();
            try
            {
                if (!ModelState.IsValid)
                {
                    SessionClose();
                    return View(model);
                }

                VendedorRepository vendedorRepository = new VendedorRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                VendedorCEN vendedorCEN = new VendedorCEN(vendedorRepository, unitOfWork);
                
                vendedorCEN.New(
                    model.NombreUsuario,
                    model.Correo,
                    model.Telefono,
                    model.Apodo,
                    model.Contraseña
                );
                
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al crear vendedor: " + ex.Message);
                return View(model);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: VendedorController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            VendedorRepository vendedorRepository = new VendedorRepository(session);
            NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
            VendedorCEN vendedorCEN = new VendedorCEN(vendedorRepository, unitOfWork);
            Vendedor? vendedor = vendedorCEN.ReadOID(id);
            VendedorViewModel vendedorViewModel = new VendedorAssembler().ConvertirENToViewModel(vendedor!);
            SessionClose();
            return View(vendedorViewModel);
        }

        // POST: VendedorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, VendedorViewModel model)
        {
            SessionInitialize();
            try
            {
                if (!ModelState.IsValid)
                {
                    SessionClose();
                    return View(model);
                }

                VendedorRepository vendedorRepository = new VendedorRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                VendedorCEN vendedorCEN = new VendedorCEN(vendedorRepository, unitOfWork);
                
                vendedorCEN.Modify(
                    id,
                    model.NombreUsuario,
                    model.Correo,
                    model.Telefono,
                    model.Apodo,
                    model.Contraseña
                );
                
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al editar vendedor: " + ex.Message);
                return View(model);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: VendedorController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();
            try
            {
                VendedorRepository vendedorRepository = new VendedorRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                VendedorCEN vendedorCEN = new VendedorCEN(vendedorRepository, unitOfWork);
                
                Vendedor? vendedor = vendedorCEN.ReadOID(id);
                if (vendedor == null)
                {
                    return NotFound();
                }
                
                VendedorViewModel vendedorViewModel = new VendedorAssembler().ConvertirENToViewModel(vendedor);
                return View(vendedorViewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al obtener vendedor: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: VendedorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SessionInitialize();
            try
            {
                VendedorRepository vendedorRepository = new VendedorRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                VendedorCEN vendedorCEN = new VendedorCEN(vendedorRepository, unitOfWork);
                
                vendedorCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al eliminar vendedor: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }
    }
}
