using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Repositories;
using GGS.Assemblers;
using GGS.Models;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GGS.Controllers
{
    public class CategoriaController : BasicController
    {
        // GET: CategoriaController
        public ActionResult Index()
        {
            SessionInitialize();
            CategoriaRepository categoriaRepository = new CategoriaRepository(session);
            VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session); // Añadido
            NHUnitOfWork uow = new NHUnitOfWork(session);
            CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepository, videojuegoRepository, uow); // Corregido

            IList<Categoria> listEN = categoriaCEN.ReadAll().ToList();
            IEnumerable<CategoriaViewModel> listCategorias = new CategoriaAssembler().ConvertirListENToViewModel(listEN).ToList();
            SessionClose();
            return View(listCategorias);
        }

        // GET: CategoriaController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            try
            {
                CategoriaRepository categoriaRepository = new CategoriaRepository(session);
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session); // Añadido
                NHUnitOfWork uow = new NHUnitOfWork(session);
                CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepository, videojuegoRepository, uow); // Corregido

                Categoria categoriaEN = categoriaCEN.ReadOID(id);

                if (categoriaEN == null)
                {
                    SessionClose();
                    return NotFound();
                }

                // FORZAR LA CARGA DE LOS VIDEOJUEGOS RELACIONADOS
                NHibernateUtil.Initialize(categoriaEN.Videojuegos);

                CategoriaViewModel categoriaView = new CategoriaAssembler().ConvertirENToViewModel(categoriaEN);
                SessionClose();
                return View(categoriaView);
            }
            catch (Exception ex)
            {
                SessionClose();
                throw new Exception("Error cargando detalles de categoría", ex);
            }
        }

        // GET: CategoriaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoriaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoriaViewModel categoria)
        {
            if (!ModelState.IsValid)
            {
                return View(categoria);
            }

            SessionInitialize();
            try
            {
                CategoriaRepository categoriaRepo = new CategoriaRepository(session);
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session); // Añadido
                NHUnitOfWork uow = new NHUnitOfWork(session);
                CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepo, videojuegoRepository, uow); // Corregido

                // Crear categoría
                categoriaCEN.New(categoria.Nombre, categoria.Descripcion);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error creando categoría: {ex.Message}");
                return View(categoria);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: CategoriaController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            try
            {
                CategoriaRepository categoriaRepository = new CategoriaRepository(session);
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session); // Añadido
                NHUnitOfWork uow = new NHUnitOfWork(session);
                CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepository, videojuegoRepository, uow); // Corregido

                Categoria categoriaEN = categoriaCEN.ReadOID(id);

                if (categoriaEN == null)
                {
                    SessionClose();
                    return NotFound();
                }

                CategoriaViewModel categoriaView = new CategoriaAssembler().ConvertirENToViewModel(categoriaEN);
                SessionClose();
                return View(categoriaView);
            }
            catch (Exception ex)
            {
                SessionClose();
                throw new Exception("Error cargando categoría para editar", ex);
            }
        }

        // POST: CategoriaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CategoriaViewModel categoria)
        {
            if (!ModelState.IsValid)
            {
                return View(categoria);
            }

            SessionInitialize();
            try
            {
                CategoriaRepository categoriaRepository = new CategoriaRepository(session);
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session); // Añadido
                NHUnitOfWork uow = new NHUnitOfWork(session);
                CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepository, videojuegoRepository, uow); // Corregido

                // Modificar categoría
                categoriaCEN.Modify(id, categoria.Nombre, categoria.Descripcion);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error editando categoría: {ex.Message}");
                return View(categoria);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: CategoriaController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();
            try
            {
                CategoriaRepository categoriaRepository = new CategoriaRepository(session);
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session); // Añadido
                NHUnitOfWork uow = new NHUnitOfWork(session);
                CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepository, videojuegoRepository, uow); // Corregido

                Categoria categoriaEN = categoriaCEN.ReadOID(id);

                if (categoriaEN == null)
                {
                    SessionClose();
                    return NotFound();
                }

                // FORZAR LA CARGA DE LOS VIDEOJUEGOS RELACIONADOS PARA LA VISTA DELETE
                NHibernateUtil.Initialize(categoriaEN.Videojuegos);

                CategoriaViewModel categoriaView = new CategoriaAssembler().ConvertirENToViewModel(categoriaEN);
                SessionClose();
                return View(categoriaView);
            }
            catch (Exception ex)
            {
                SessionClose();
                throw new Exception("Error cargando categoría para eliminar", ex);
            }
        }

        // POST: CategoriaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Microsoft.AspNetCore.Http.IFormCollection collection)
        {
            SessionInitialize();
            try
            {
                CategoriaRepository categoriaRepository = new CategoriaRepository(session);
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session); // Añadido
                NHUnitOfWork uow = new NHUnitOfWork(session);
                CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepository, videojuegoRepository, uow); // Corregido

                categoriaCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error al eliminar categoría: {ex.Message}");

                // Recargar la vista de confirmación con error
                CategoriaRepository categoriaRepository = new CategoriaRepository(session);
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session); // Añadido
                NHUnitOfWork uow = new NHUnitOfWork(session);
                CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepository, videojuegoRepository, uow); // Corregido

                Categoria categoriaEN = categoriaCEN.ReadOID(id);

                if (categoriaEN != null)
                {
                    // FORZAR LA CARGA DE LOS VIDEOJUEGOS RELACIONADOS
                    NHibernateUtil.Initialize(categoriaEN.Videojuegos);
                }

                CategoriaViewModel categoriaView = new CategoriaAssembler().ConvertirENToViewModel(categoriaEN);

                SessionClose();
                return View(categoriaView);
            }
            finally
            {
                SessionClose();
            }
        }
    }
}