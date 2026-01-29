using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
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
using System.Threading.Tasks;

namespace GGS.Controllers
{
    public class VideojuegoController : BasicController
    {
        // GET: VideojuegoController
        // Ahora acepta busqueda, minPrice y maxPrice para preservar/aplicar el filtro
        public ActionResult Index(string busqueda = null, float? minPrice = null, float? maxPrice = null)
        {
            SessionInitialize();
            VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepository, uow);

            IList<Videojuego> listEN = videojuegoCEN.ReadAll().ToList();

            // Aplicar filtro de precio si se recibió en la query string
            if (minPrice.HasValue)
            {
                listEN = listEN.Where(v => v.Precio >= minPrice.Value).ToList();
            }
            if (maxPrice.HasValue)
            {
                listEN = listEN.Where(v => v.Precio <= maxPrice.Value).ToList();
            }

            // Aplicar búsqueda por nombre (insensible a mayúsculas/minúsculas)
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var matches = listEN
                    .Where(v => !string.IsNullOrEmpty(v.Name) && v.Name.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                // Si hay exactamente una coincidencia, redirigir a su página de detalles
                if (matches.Count == 1)
                {
                    var matched = matches[0];
                    SessionClose();
                    return RedirectToAction(nameof(Details), new { id = matched.Id });
                }

                // Si hay varias coincidencias, mostrar la lista filtrada
                listEN = matches;
            }

            IEnumerable<VideojuegoViewModel> listVideojuegos = new VideojuegoAssembler().ConvertirListENToViewModel(listEN).ToList();

            // Pasar valores a la vista para persistencia en enlaces/inputs
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Busqueda = busqueda;

            SessionClose();
            return View(listVideojuegos);
        }

        // GET: VideojuegoController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepository, uow);

            Videojuego videojuegoEN = videojuegoCEN.ReadOID(id);
            VideojuegoViewModel videojuegoView = new VideojuegoAssembler().ConvertirENToViewModel(videojuegoEN);
            
            // Obtener el email del usuario autenticado para el formulario de compra
            // Y verificar si el usuario ya tiene el juego en su biblioteca
            if (User.Identity?.IsAuthenticated == true)
            {
                var usuarioIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(usuarioIdStr) && long.TryParse(usuarioIdStr, out long usuarioId))
                {
                    var usuarioRepository = new Infrastructure.Repositories.UsuarioRepository(session);
                    var usuario = usuarioRepository.GetById(usuarioId);
                    if (usuario != null)
                    {
                        ViewData["UserEmail"] = usuario.Correo;
                        
                        // Verificar si el usuario ya tiene este videojuego en su biblioteca
                        bool usuarioTieneJuego = usuario.Videojuegos != null && 
                                                 usuario.Videojuegos.Any(v => v.Id == id);
                        ViewData["UsuarioTieneJuego"] = usuarioTieneJuego;
                    }
                }
            }
            
            SessionClose();
            return View(videojuegoView);
        }

        // GET: VideojuegoController/Create
        public ActionResult Create()
        {
            var viewModel = new VideojuegoViewModel();
            viewModel.CategoriasDisponibles = ObtenerCategoriasSelectList();
            return View(viewModel);
        }

        // POST: VideojuegoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(VideojuegoViewModel videojuego)
        {
            if (!ModelState.IsValid)
            {
                videojuego.CategoriasDisponibles = ObtenerCategoriasSelectList();
                return View(videojuego);
            }

            SessionInitialize();
            try
            {
                VideojuegoRepository videojuegoRepo = new VideojuegoRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                if (uow == null)
                    throw new Exception("NHUnitOfWork es null");

                VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepo, uow);

                // Obtener la categoría seleccionada
                CategoriaRepository categoriaRepo = new CategoriaRepository(session);
                Categoria categoria = categoriaRepo.GetById(videojuego.CategoriaId);

                if (categoria == null)
                {
                    ModelState.AddModelError("CategoriaId", "La categoría seleccionada no existe");
                    videojuego.CategoriasDisponibles = ObtenerCategoriasSelectList();
                    return View(videojuego);
                }

                // Crear el videojuego
                long videojuegoId = videojuegoCEN.New(videojuego.Name, videojuego.Precio);

                // Asignar la categoría y la imagen al videojuego creado
                var videojuegoCreado = videojuegoRepo.GetById(videojuegoId);
                if (videojuegoCreado != null)
                {
                    videojuegoCreado.Categoria = categoria;
                    
                    // Procesar la imagen si se cargó
                    if (videojuego.ImagenArchivo != null && videojuego.ImagenArchivo.Length > 0)
                    {
                        using (var memoryStream = new System.IO.MemoryStream())
                        {
                            await videojuego.ImagenArchivo.CopyToAsync(memoryStream);
                            videojuegoCreado.Imagen = memoryStream.ToArray();
                        }
                    }
                    
                    videojuegoRepo.Update(videojuegoCreado);
                    uow.SaveChanges();
                }

                return RedirectToAction(nameof(Create));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                videojuego.CategoriasDisponibles = ObtenerCategoriasSelectList();
                return View(videojuego);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error creando videojuego: {ex.Message}");
                videojuego.CategoriasDisponibles = ObtenerCategoriasSelectList();
                return View(videojuego);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: VideojuegoController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepository, uow);

            Videojuego videojuegoEN = videojuegoCEN.ReadOID(id);

            if (videojuegoEN == null)
            {
                SessionClose();
                return NotFound();
            }

            VideojuegoViewModel videojuegoView = new VideojuegoAssembler().ConvertirENToViewModel(videojuegoEN);
            videojuegoView.CategoriasDisponibles = ObtenerCategoriasSelectList();
            SessionClose();
            return View(videojuegoView);
        }

        // POST: VideojuegoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, VideojuegoViewModel videojuego)
        {
            if (!ModelState.IsValid)
            {
                videojuego.CategoriasDisponibles = ObtenerCategoriasSelectList();
                return View(videojuego);
            }

            SessionInitialize();
            try
            {
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session);
                CategoriaRepository categoriaRepo = new CategoriaRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepository, uow);

                // Obtener la categoría seleccionada
                Categoria categoria = categoriaRepo.GetById(videojuego.CategoriaId);

                if (categoria == null)
                {
                    ModelState.AddModelError("CategoriaId", "La categoría seleccionada no existe");
                    videojuego.CategoriasDisponibles = ObtenerCategoriasSelectList();
                    return View(videojuego);
                }

                // Obtener el videojuego existente y actualizar la categoría e imagen
                var videojuegoExistente = videojuegoRepository.GetById(id);
                if (videojuegoExistente != null)
                {
                    videojuegoExistente.Categoria = categoria;
                    
                    // Procesar la nueva imagen si se cargó
                    if (videojuego.ImagenArchivo != null && videojuego.ImagenArchivo.Length > 0)
                    {
                        using (var memoryStream = new System.IO.MemoryStream())
                        {
                            await videojuego.ImagenArchivo.CopyToAsync(memoryStream);
                            videojuegoExistente.Imagen = memoryStream.ToArray();
                        }
                    }
                    
                    videojuegoRepository.Update(videojuegoExistente);
                }

                // Actualizar nombre y precio
                videojuegoCEN.Modify(id, videojuego.Name, videojuego.Precio);

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                videojuego.CategoriasDisponibles = ObtenerCategoriasSelectList();
                return View(videojuego);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error al editar videojuego: {ex.Message}");
                videojuego.CategoriasDisponibles = ObtenerCategoriasSelectList();
                return View(videojuego);
            }
            finally
            {
                SessionClose();
            }
        }

        // GET: VideojuegoController/Delete/5
        public ActionResult Delete(int id)
        {
            SessionInitialize();
            try
            {
                VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepository, uow);

                videojuegoCEN.Destroy(id);
                return RedirectToAction(nameof(Index));
            }
            finally
            {
                SessionClose();
            }
        }

        // POST: VideojuegoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Microsoft.AspNetCore.Http.IFormCollection collection)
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

        private IList<SelectListItem> ObtenerCategoriasSelectList()
        {
            SessionInitialize();
            try
            {
                CategoriaRepository categoriaRepo = new CategoriaRepository(session);
                var categorias = categoriaRepo.GetAll().ToList();

                var selectList = new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "Selecciona una categoría", Selected = true }
                };

                foreach (var categoria in categorias)
                {
                    selectList.Add(new SelectListItem
                    {
                        Value = categoria.Id.ToString(),
                        Text = categoria.Nombre
                    });
                }

                return selectList;
            }
            finally
            {
                SessionClose();
            }
        }

        // Nueva acción para búsqueda específica (ajustada según sugerencia)
        public ActionResult Busqueda(string busqueda = null, long? categoriaId = null, float? minPrice = null, float? maxPrice = null, string ordenar = null)
        {
            SessionInitialize();
            VideojuegoRepository videojuegoRepository = new VideojuegoRepository(session);
            NHUnitOfWork uow = new NHUnitOfWork(session);
            VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepository, uow);

            // Obtener todos los videojuegos
            IList<Videojuego> listEN = videojuegoCEN.ReadAll().ToList();

            // Aplicar filtros de precio
            if (minPrice.HasValue)
            {
                listEN = listEN.Where(v => v.Precio >= minPrice.Value).ToList();
            }
            if (maxPrice.HasValue)
            {
                listEN = listEN.Where(v => v.Precio <= maxPrice.Value).ToList();
            }

            // Aplicar filtro de categoría si se seleccionó (categoriaId > 0)
            if (categoriaId.HasValue && categoriaId.Value > 0)
            {
                listEN = listEN.Where(v => v.Categoria != null && v.Categoria.Id == categoriaId.Value).ToList();
            }

            // Aplicar búsqueda por nombre (empieza por, insensible a mayúsculas/minúsculas)
            IList<Videojuego> resultados = listEN;
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                resultados = listEN
                    .Where(v => !string.IsNullOrEmpty(v.Name) && v.Name.StartsWith(busqueda, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Aplicar ordenamiento
            if (!string.IsNullOrWhiteSpace(ordenar))
            {
                resultados = ordenar.ToLower() switch
                {
                    "mas-caro" => resultados.OrderByDescending(v => v.Precio).ToList(),
                    "mas-barato" => resultados.OrderBy(v => v.Precio).ToList(),
                    "reciente" => resultados.OrderByDescending(v => v.Id).ToList(),
                    _ => resultados
                };
            }

            // Convertir a ViewModel
            IEnumerable<VideojuegoViewModel> listVideojuegos = new VideojuegoAssembler().ConvertirListENToViewModel(resultados).ToList();

            // Obtener categorías para el select (incluye todas)
            CategoriaRepository categoriaRepo = new CategoriaRepository(session);
            var categorias = categoriaRepo.GetAll().ToList();

            // Pasar datos a la vista
            ViewBag.Categorias = categorias;
            ViewBag.SelectedCategoriaId = categoriaId ?? 0L;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Busqueda = busqueda ?? string.Empty;
            ViewBag.Ordenar = ordenar ?? "";

            SessionClose();
            return View(listVideojuegos);
        }
    }
}