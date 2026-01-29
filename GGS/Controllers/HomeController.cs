using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Repositories;
using GGS.Models;
using Infrastructure.Repositories;
using Infrastructure.Utils;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GGS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Ahora aceptamos minPrice y maxPrice como float? para que coincidan con Videojuego.Precio (float)
        public IActionResult Index(int pageRecientes = 1, float? minPrice = null, float? maxPrice = null)
        {
            var session = NHibernateHelper.OpenSession();
            int itemsPorPagina = 4;

            // Obtener videojuegos (aplicar filtro de precio en el servidor)
            VideojuegoRepository videojuegoRepo = new VideojuegoRepository(session);
            NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
            VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepo, unitOfWork);
            var todosVideojuegos = videojuegoCEN.ReadAll().ToList();

            // Aplicar filtro global de precio a TODOS los videojuegos (recientes y por categoría)
            var filteredVideojuegos = todosVideojuegos.AsQueryable();
            if (minPrice.HasValue)
            {
                filteredVideojuegos = filteredVideojuegos.Where(v => v.Precio >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                filteredVideojuegos = filteredVideojuegos.Where(v => v.Precio <= maxPrice.Value);
            }

            // Ordenar por Id descendente y tomar los "recientes" desde la lista filtrada
            var recientesQuery = filteredVideojuegos.OrderByDescending(v => v.Id).AsQueryable();
            var recientes = recientesQuery.Take(20).ToList();
            var recientesPaginados = recientes.Skip((pageRecientes - 1) * itemsPorPagina).Take(itemsPorPagina).ToList();

            // Obtener categorías
            CategoriaRepository categoriaRepo = new CategoriaRepository(session);
            CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepo, videojuegoRepo, unitOfWork);
            var categorias = categoriaCEN.ReadAll().ToList();

            // Preparar datos de videojuegos por categoría (ahora usando la lista filtrada)
            var videojuegosPorCategoria = new Dictionary<long, List<Videojuego>>();
            var totalVideojuegosPorCategoria = new Dictionary<long, int>();
            var totalPaginasPorCategoria = new Dictionary<long, int>();
            var paginaActualPorCategoria = new Dictionary<long, int>();

            foreach (var categoria in categorias)
            {
                var videojuegosCategoria = filteredVideojuegos.Where(v => v.Categoria != null && v.Categoria.Id == categoria.Id).ToList();
                totalVideojuegosPorCategoria[categoria.Id] = videojuegosCategoria.Count;

                int paginaActual = 1;
                paginaActualPorCategoria[categoria.Id] = paginaActual;

                int totalPaginas = (int)Math.Ceiling(videojuegosCategoria.Count / (double)itemsPorPagina);
                totalPaginasPorCategoria[categoria.Id] = totalPaginas;

                var videojuegosPaginados = videojuegosCategoria
                    .Take(itemsPorPagina)
                    .ToList();

                videojuegosPorCategoria[categoria.Id] = videojuegosPaginados;
            }

            // Calcular total de páginas para recientes usando la lista filtrada
            int totalPaginasRecientes = (int)Math.Ceiling(recientes.Count / (double)itemsPorPagina);

            // Pasar datos a la vista, incluyendo los valores del filtro para persistencia
            ViewBag.VideojuegosRecientes = recientesPaginados;
            ViewBag.PageRecientes = pageRecientes;
            ViewBag.TotalPaginasRecientes = totalPaginasRecientes;

            ViewBag.Categorias = categorias;
            ViewBag.VideojuegosPorCategoria = videojuegosPorCategoria;
            ViewBag.TotalVideojuegosPorCategoria = totalVideojuegosPorCategoria;
            ViewBag.TotalPaginasPorCategoria = totalPaginasPorCategoria;
            ViewBag.PaginaActualPorCategoria = paginaActualPorCategoria;

            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            session.Close();
            return View();
        }

        // Soporte para carga ajax/paginación de "Recientes" con filtro
        public IActionResult CargarRecientes(int page = 1, float? minPrice = null, float? maxPrice = null)
        {
            var session = NHibernateHelper.OpenSession();
            int itemsPorPagina = 4;

            VideojuegoRepository videojuegoRepo = new VideojuegoRepository(session);
            NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
            VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepo, unitOfWork);

            var todosVideojuegos = videojuegoCEN.ReadAll().ToList();

            var recientesQuery = todosVideojuegos.OrderByDescending(v => v.Id).AsQueryable();
            if (minPrice.HasValue)
            {
                recientesQuery = recientesQuery.Where(v => v.Precio >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                recientesQuery = recientesQuery.Where(v => v.Precio <= maxPrice.Value);
            }

            var recientes = recientesQuery.Take(20).ToList();

            var recientesPaginados = recientes
                .Skip((page - 1) * itemsPorPagina)
                .Take(itemsPorPagina)
                .ToList();

            int totalPaginas = (int)Math.Ceiling(recientes.Count / (double)itemsPorPagina);

            ViewBag.Videojuegos = recientesPaginados;
            ViewBag.PageActual = page;
            ViewBag.TotalPaginas = totalPaginas;

            session.Close();
            return PartialView("_VideojuegosRecientes");
        }

        // Cargar una página de una categoría: ahora acepta filtros de precio
        public IActionResult CargarCategoria(long categoriaId, int page = 1, float? minPrice = null, float? maxPrice = null)
        {
            var session = NHibernateHelper.OpenSession();
            int itemsPorPagina = 4;

            VideojuegoRepository videojuegoRepo = new VideojuegoRepository(session);
            NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
            VideojuegoCEN videojuegoCEN = new VideojuegoCEN(videojuegoRepo, unitOfWork);

            CategoriaRepository categoriaRepo = new CategoriaRepository(session);
            CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepo, videojuegoRepo, unitOfWork);

            var todosVideojuegos = videojuegoCEN.ReadAll().ToList();

            // Aplicar filtro global de precio antes de seleccionar la categoría
            var filtered = todosVideojuegos.AsQueryable();
            if (minPrice.HasValue)
            {
                filtered = filtered.Where(v => v.Precio >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                filtered = filtered.Where(v => v.Precio <= maxPrice.Value);
            }

            var videojuegosCategoria = filtered.Where(v => v.Categoria != null && v.Categoria.Id == categoriaId).ToList();

            var videojuegosPaginados = videojuegosCategoria
                .Skip((page - 1) * itemsPorPagina)
                .Take(itemsPorPagina)
                .ToList();

            int totalPaginas = (int)Math.Ceiling(videojuegosCategoria.Count / (double)itemsPorPagina);

            ViewBag.Videojuegos = videojuegosPaginados;
            ViewBag.CategoriaId = categoriaId;
            ViewBag.PageActual = page;
            ViewBag.TotalPaginas = totalPaginas;

            session.Close();
            return PartialView("_VideojuegosCategoria");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
