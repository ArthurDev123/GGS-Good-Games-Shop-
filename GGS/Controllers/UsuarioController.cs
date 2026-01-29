using Microsoft.AspNetCore.Mvc;
using ApplicationCore.Domain.CEN;
using ApplicationCore.Domain.Repositories;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using GGS.Models;
using GGS.Assemblers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using ApplicationCore.Domain.EN;
using System.ComponentModel.DataAnnotations;
using NHibernate;

namespace GGS.Controllers
{
    public class UsuarioController : BasicController
    {
        // GET: /Usuario/Login
        public IActionResult Login(string? returnUrl = null)
        {
            // Si ya está autenticado, redirigir al inicio
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Usuario/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginUsuarioViewModel model, string? returnUrl = null, bool remember_me = false)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            SessionInitialize();

            try
            {
                // Verificar si es Admin especial
                if (model.NombreUsuario.Equals("Admin", StringComparison.OrdinalIgnoreCase) && model.Contraseña == "admin")
                {
                    // Login de administrador especial
                    var adminClaims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, "999999"),
                        new Claim(ClaimTypes.Name, "Admin"),
                        new Claim(ClaimTypes.Email, "admin@ggsystem.com"),
                        new Claim("Apodo", "Administrator"),
                        new Claim("FullName", "Administrador del Sistema"),
                        new Claim("UserId", "999999"),
                        new Claim(ClaimTypes.Role, "Admin")
                    };

                    var adminIdentity = new ClaimsIdentity(adminClaims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var adminAuthProperties = new AuthenticationProperties
                    {
                        IsPersistent = remember_me,
                        ExpiresUtc = remember_me ? DateTimeOffset.UtcNow.AddDays(90) : DateTimeOffset.UtcNow.AddMinutes(30),
                        AllowRefresh = true
                    };

                    HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(adminIdentity),
                        adminAuthProperties).Wait();

                    return RedirectToAction("Index", "Home");
                }

                // Login normal de usuarios
                var usuarioRepository = new UsuarioRepository(session);
                var moderadorRepository = new ModeradorRepository(session);
                var unitOfWork = new NHUnitOfWork(session);
                var usuarioCEN = new UsuarioCEN(usuarioRepository, unitOfWork);

                // Validar credenciales de usuario - permitir login con NombreUsuario, Apodo o Correo
                Usuario usuario = null;
                
                // Obtener todos los usuarios para buscar por NombreUsuario, Apodo o Correo
                var todosLosUsuarios = usuarioRepository.GetAll();
                
                // Buscar usuario por NombreUsuario, Apodo o Correo
                usuario = todosLosUsuarios.FirstOrDefault(u => 
                    (u.NombreUsuario.Equals(model.NombreUsuario, StringComparison.OrdinalIgnoreCase) && u.Contraseña == model.Contraseña) ||
                    (u.Apodo != null && u.Apodo.Equals(model.NombreUsuario, StringComparison.OrdinalIgnoreCase) && u.Contraseña == model.Contraseña) ||
                    (u.Correo.Equals(model.NombreUsuario, StringComparison.OrdinalIgnoreCase) && u.Contraseña == model.Contraseña));

                if (usuario == null)
                {
                    // Intentar login como moderador
                    var moderadorCEN = new ModeradorCEN(moderadorRepository, unitOfWork);
                    var moderadores = moderadorRepository.GetAll();
                    var moderador = moderadores.FirstOrDefault(m => 
                        m.Correo.Equals(model.NombreUsuario, StringComparison.OrdinalIgnoreCase) && 
                        m.Contraseña == model.Contraseña);

                    if (moderador != null)
                    {
                        SessionClose();

                        // Claims para moderador (con rol Admin)
                        var modClaims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, moderador.Id.ToString()),
                            new Claim(ClaimTypes.Name, moderador.Correo),
                            new Claim(ClaimTypes.Email, moderador.Correo),
                            new Claim("Apodo", "Moderador"),
                            new Claim("FullName", "Moderador"),
                            new Claim("UserId", moderador.Id.ToString()),
                            new Claim(ClaimTypes.Role, "Admin")
                        };

                        var modIdentity = new ClaimsIdentity(modClaims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var modAuthProperties = new AuthenticationProperties
                        {
                            IsPersistent = remember_me,
                            ExpiresUtc = remember_me ? DateTimeOffset.UtcNow.AddDays(90) : DateTimeOffset.UtcNow.AddMinutes(30),
                            AllowRefresh = true
                        };

                        HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(modIdentity),
                            modAuthProperties).Wait();

                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        {
                            return Redirect(returnUrl);
                        }

                        return RedirectToAction("Index", "Home");
                    }

                    ModelState.AddModelError("", "Nombre de usuario o contraseña incorrectos.");
                    SessionClose();
                    return View(model);
                }

                SessionClose();

                // Crear claims para la identidad del usuario normal
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                    new Claim(ClaimTypes.Email, usuario.Correo),
                    new Claim("Apodo", usuario.Apodo ?? ""),
                    new Claim("FullName", $"{usuario.NombreUsuario}"),
                    new Claim("UserId", usuario.Id.ToString()),
                    new Claim(ClaimTypes.Role, "Usuario")
                };

                var claimsIdentity = new ClaimsIdentity(
                    claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // Configurar tiempo de expiración basado en remember_me
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = remember_me,
                    ExpiresUtc = remember_me 
                        ? DateTimeOffset.UtcNow.AddDays(90) 
                        : DateTimeOffset.UtcNow.AddMinutes(30),
                    AllowRefresh = true
                };

                // Iniciar sesión
                HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties).Wait();

                // Redirigir al URL de retorno o al home
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                SessionClose();
                ModelState.AddModelError("", $"Error al iniciar sesión: {ex.Message}");
                return View(model);
            }
        }

        // GET: /Usuario/Logout
        public async Task<IActionResult> Logout()
        {
            // Cerrar sesión
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Limpiar sesión
            HttpContext.Session.Clear();

            // Redirigir a home
            return RedirectToAction("Index", "Home");
        }

        // GET: /Usuario/Register
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View("Create");
        }

        // POST: /Usuario/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(UsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", model);
            }

            SessionInitialize();
            
            ITransaction? transaction = null;

            try
            {
                // Crear CEN para registrar usuario
                var usuarioRepository = new UsuarioRepository(session);
                var unitOfWork = new NHUnitOfWork(session);
                var usuarioCEN = new UsuarioCEN(usuarioRepository, unitOfWork);

                // Iniciar transacción manualmente
                transaction = session.BeginTransaction();

                // Verificar si el usuario ya existe
                var usuarios = usuarioRepository.GetAll();
                if (usuarios.Any(u => u.NombreUsuario.ToLower() == model.NombreUsuario.ToLower()))
                {
                    ModelState.AddModelError("NombreUsuario", "El nombre de usuario ya está en uso.");
                    transaction.Rollback();
                    SessionClose();
                    return View("Create", model);
                }

                if (usuarios.Any(u => u.Correo.ToLower() == model.Correo.ToLower()))
                {
                    ModelState.AddModelError("Correo", "El correo electrónico ya está registrado.");
                    transaction.Rollback();
                    SessionClose();
                    return View("Create", model);
                }

                if (!string.IsNullOrWhiteSpace(model.Apodo) && usuarios.Any(u => u.Apodo != null && u.Apodo.ToLower() == model.Apodo.ToLower()))
                {
                    ModelState.AddModelError("Apodo", "El apodo ya está en uso.");
                    transaction.Rollback();
                    SessionClose();
                    return View("Create", model);
                }

                // Crear usuario directamente sin usar el método New() del CEN
                var nuevoUsuario = new Usuario
                {
                    NombreUsuario = model.NombreUsuario.Trim(),
                    Correo = model.Correo.Trim(),
                    Telefono = model.Telefono ?? "",
                    Apodo = model.Apodo?.Trim() ?? "",
                    Contraseña = model.Contraseña.Trim()
                };

                usuarioRepository.Add(nuevoUsuario);
                
                // Hacer flush para generar el ID
                session.Flush();

                // Confirmar transacción para persistir en BD
                transaction.Commit();
                
                // Limpiar caché
                session.Clear();
                
                SessionClose();

                // Preparar datos para el popup
                ViewBag.RegistroExitoso = true;
                ViewBag.UsuarioNombre = nuevoUsuario.NombreUsuario;
                ViewBag.UsuarioApodo = nuevoUsuario.Apodo;
                ViewBag.UsuarioEmail = nuevoUsuario.Correo;
                
                // Retornar la vista Create con el popup
                return View("Create", new UsuarioViewModel());
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                SessionClose();
                ModelState.AddModelError("", $"Error al registrar usuario: {ex.Message}");
                return View("Create", model);
            }
        }

        // GET: UsuarioController (Lista de usuarios - solo admin)
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            SessionInitialize();
            UsuarioRepository usuarioRepository = new UsuarioRepository(session);
            NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, nHUnitOfWork);

            IList<Usuario> usuarios = usuarioCEN.ReadAll().ToList();
            IEnumerable<UsuarioViewModel> list = new UsuarioAssembler().ConvertirListENToViewModel(usuarios).ToList();
            SessionClose();

            return View(list);
        }

        // GET: UsuarioController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            UsuarioRepository usuarioRepository = new UsuarioRepository(session);
            NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, nHUnitOfWork);

            Usuario usuario = usuarioCEN.ReadOID(id);
            if (usuario == null)
            {
                SessionClose();
                return NotFound();
            }

            // Forzar inicialización de colecciones lazy antes de cerrar la sesión
            NHibernate.NHibernateUtil.Initialize(usuario.Videojuegos);
            NHibernate.NHibernateUtil.Initialize(usuario.Insignias);

            // Cargar videojuegos e insignias del usuario
            var videojuegos = usuario.Videojuegos?.ToList() ?? new List<Videojuego>();
            var insignias = usuario.Insignias?.ToList() ?? new List<Insignia>();

            // DEBUG: Logging temporal
            Console.WriteLine($"[DEBUG] Usuario ID: {usuario.Id}");
            Console.WriteLine($"[DEBUG] Videojuegos count: {videojuegos.Count}");
            Console.WriteLine($"[DEBUG] Insignias count: {insignias.Count}");
            foreach (var ins in insignias)
            {
                Console.WriteLine($"[DEBUG] Insignia: ID={ins.Id}, Ruta={ins.RutaDelImg}, Perfil={ins.Perfil}");
            }

            ViewData["VideojuegosUsuario"] = videojuegos;
            ViewData["InsigniasUsuario"] = insignias;

            UsuarioViewModel usuarioVM = new UsuarioAssembler().ConvertirENToViewModel(usuario);
            SessionClose();
            return View(usuarioVM);
        }

        // POST: UsuarioController/CambiarFoto
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<ActionResult> CambiarFoto(IFormFile foto)
        {
            // Obtener el usuario actual
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out long usuarioId))
            {
                return Json(new { success = false, message = "Usuario no autenticado" });
            }

            if (foto == null || foto.Length == 0)
            {
                return Json(new { success = false, message = "No se ha seleccionado ninguna imagen" });
            }

            // Validar que sea una imagen
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(foto.FileName).ToLowerInvariant();
            if (!extensionesPermitidas.Contains(extension))
            {
                return Json(new { success = false, message = "Solo se permiten archivos de imagen (jpg, jpeg, png, gif)" });
            }

            // Validar tamaño (máximo 50MB)
            if (foto.Length > 50 * 1024 * 1024)
            {
                return Json(new { success = false, message = "La imagen no puede superar los 50MB" });
            }

            SessionInitialize();
            try
            {
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, unitOfWork);

                Usuario usuario = usuarioCEN.ReadOID((int)usuarioId);
                if (usuario == null)
                {
                    SessionClose();
                    return Json(new { success = false, message = "Usuario no encontrado" });
                }

                // Convertir la imagen a byte array
                using (var memoryStream = new MemoryStream())
                {
                    await foto.CopyToAsync(memoryStream);
                    usuario.Foto = memoryStream.ToArray();
                }

                usuarioRepository.Update(usuario);
                unitOfWork.SaveChanges();

                // Convertir la foto a base64 para devolverla
                var fotoBase64 = Convert.ToBase64String(usuario.Foto);

                SessionClose();
                return Json(new { success = true, message = "Foto actualizada correctamente", foto = $"data:image/{extension.TrimStart('.')};base64,{fotoBase64}" });
            }
            catch (Exception ex)
            {
                SessionClose();
                return Json(new { success = false, message = $"Error al actualizar la foto: {ex.Message}" });
            }
        }

        // GET: UsuarioController/Create (solo admin)
        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Create(UsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            SessionInitialize();
            try
            {
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                NHUnitOfWork unitOfWork = new NHUnitOfWork(session);
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, unitOfWork);

                // Verificar si el usuario ya existe
                var usuarios = usuarioRepository.GetAll();
                if (usuarios.Any(u => u.NombreUsuario.ToLower() == model.NombreUsuario.ToLower()))
                {
                    ModelState.AddModelError("NombreUsuario", "El nombre de usuario ya está en uso.");
                    SessionClose();
                    return View(model);
                }

                // Crear el usuario
                usuarioCEN.New(
                    model.NombreUsuario,
                    model.Correo,
                    model.Telefono ?? "",
                    model.Apodo ?? "",
                    model.Contraseña ?? "password123" // Contraseña por defecto
                );

                SessionClose();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                SessionClose();
                ModelState.AddModelError("", "Ocurrió un error al crear el usuario: " + ex.Message);
                return View(model);
            }
        }

        // GET: UsuarioController/Edit/5
        [Authorize]
        public ActionResult Edit(int id)
        {
            // Solo permitir editar su propio perfil o admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && (currentUserId != id.ToString()))
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            SessionInitialize();
            UsuarioRepository usuarioRepository = new UsuarioRepository(session);
            NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, nHUnitOfWork);

            Usuario usuario = usuarioCEN.ReadOID(id);
            if (usuario == null)
            {
                SessionClose();
                return NotFound();
            }

            UsuarioViewModel usuarioVM = new UsuarioAssembler().ConvertirENToViewModel(usuario);
            SessionClose();
            return View("Edit",usuarioVM);
        }

        // POST: UsuarioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Edit(int id, UsuarioViewModel usuario)
        {
            // Solo permitir editar su propio perfil o admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && (currentUserId != id.ToString()))
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            SessionInitialize();
            try
            {
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                NHUnitOfWork uow = new NHUnitOfWork(session);
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, uow);

                // Verificar que el usuario existe
                var usuarioExistente = usuarioCEN.ReadOID(id);
                if (usuarioExistente == null)
                {
                    SessionClose();
                    return NotFound();
                }

                // Actualizar usuario
                usuarioCEN.Modify(
                    id,
                    usuario.NombreUsuario,
                    usuario.Correo,
                    usuario.Telefono ?? "",
                    usuario.Apodo ?? "",
                    usuario.Contraseña ?? usuarioExistente.Contraseña
                );

                SessionClose();
                return RedirectToAction(nameof(Details), new { id = id });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                SessionClose();
                return View(usuario);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al editar usuario: " + ex.Message);
                SessionClose();
                return View(usuario);
            }
        }

        // GET: UsuarioController/Delete/5
        [Authorize(Roles = "Admin")]
        public ActionResult Delete(int id)
        {
            SessionInitialize();
            try
            {
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, nHUnitOfWork);

                // Get the usuario to show confirmation view
                Usuario usuario = usuarioCEN.ReadOID(id);
                if (usuario == null)
                {
                    SessionClose();
                    return NotFound();
                }

                UsuarioViewModel usuarioVM = new UsuarioAssembler().ConvertirENToViewModel(usuario);
                SessionClose();
                return View(usuarioVM);
            }
            catch (Exception ex)
            {
                SessionClose();
                ModelState.AddModelError(string.Empty, "Error al obtener el usuario: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: UsuarioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult DeleteConfirmed(int id)
        {
            SessionInitialize();
            try
            {
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, nHUnitOfWork);

                usuarioCEN.Destroy(id);
                SessionClose();
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                SessionClose();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al eliminar el usuario: " + ex.Message);
                SessionClose();
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Usuario/MisVideojuegos
        [Authorize]
        public IActionResult MisVideojuegos()
        {
            SessionInitialize();

            try
            {
                // Obtener ID del usuario actual desde claims
                var usuarioIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(usuarioIdStr) || !long.TryParse(usuarioIdStr, out long usuarioId))
                {
                    SessionClose();
                    return RedirectToAction("Login");
                }

                // Obtener usuario con sus videojuegos
                var usuarioRepository = new UsuarioRepository(session);
                var usuario = usuarioRepository.GetById(usuarioId);

                if (usuario == null)
                {
                    SessionClose();
                    return NotFound();
                }

                // Convertir videojuegos a ViewModel
                var videojuegos = usuario.Videojuegos.ToList();
                var videojuegoAssembler = new VideojuegoAssembler();
                var videojuegosVM = videojuegoAssembler.ConvertirListENToViewModel(videojuegos);

                SessionClose();

                ViewBag.UsuarioNombre = usuario.NombreUsuario;
                ViewBag.UsuarioId = usuario.Id;
                return View(videojuegosVM);
            }
            catch (Exception ex)
            {
                SessionClose();
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: /Usuario/Perfil
        // Dentro del método Perfil() en UsuarioController.cs
        [Authorize]
        public IActionResult Perfil()
        {
            try
            {
                // Verificar si es el admin especial (ID 999999)
                var usuarioIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (usuarioIdStr == "999999")
                {
                    // Crear ViewModel para admin especial
                    var adminVM = new UsuarioViewModel
                    {
                        Id = 999999,
                        NombreUsuario = User.FindFirst(ClaimTypes.Name)?.Value ?? "Admin",
                        Correo = User.FindFirst(ClaimTypes.Email)?.Value ?? "admin@ggsystem.com",
                        Apodo = User.FindFirst("Apodo")?.Value ?? "Administrator",
                        Telefono = "N/A"
                    };

                    // Para admin especial, lista vacía de videojuegos e insignias
                    ViewData["VideojuegosUsuario"] = new List<Videojuego>();
                    ViewData["InsigniasUsuario"] = new List<Insignia>();
                    return View("Details", adminVM);
                }

                // Login normal de usuarios
                SessionInitialize();

                // Obtener ID del usuario actual
                if (string.IsNullOrEmpty(usuarioIdStr) || !long.TryParse(usuarioIdStr, out long usuarioId))
                {
                    SessionClose();
                    return RedirectToAction("Login");
                }

                // Obtener usuario CON SUS VIDEOJUEGOS (carga eager)
                var usuarioRepository = new UsuarioRepository(session);
                var usuario = usuarioRepository.GetById(usuarioId);

                if (usuario == null)
                {
                    SessionClose();
                    return NotFound();
                }

                // Forzar inicialización de colecciones lazy antes de cerrar la sesión
                NHibernate.NHibernateUtil.Initialize(usuario.Videojuegos);
                NHibernate.NHibernateUtil.Initialize(usuario.Insignias);

                // Cargar videojuegos del usuario
                var videojuegos = usuario.Videojuegos?.ToList() ?? new List<Videojuego>();

                // Cargar insignias del usuario
                var insignias = usuario.Insignias?.ToList() ?? new List<Insignia>();

                // Pasar los videojuegos e insignias a la vista
                ViewData["VideojuegosUsuario"] = videojuegos;
                ViewData["InsigniasUsuario"] = insignias;

                // Convertir a ViewModel
                var usuarioVM = new UsuarioAssembler().ConvertirENToViewModel(usuario);
                SessionClose();

                return View("Details", usuarioVM);
            }
            catch (Exception ex)
            {
                if (session != null && session.IsOpen)
                    SessionClose();
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: /Usuario/CambiarContraseña
        [Authorize]
        public IActionResult CambiarContraseña()
        {
            return View();
        }

        // POST: /Usuario/CambiarContraseña
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult CambiarContraseña(CambiarContraseñaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            SessionInitialize();

            try
            {
                // Obtener ID del usuario actual
                var usuarioIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(usuarioIdStr) || !long.TryParse(usuarioIdStr, out long usuarioId))
                {
                    SessionClose();
                    return RedirectToAction("Login");
                }

                // Crear CEN para cambiar contraseña
                var usuarioRepository = new UsuarioRepository(session);
                var unitOfWork = new NHUnitOfWork(session);
                var usuarioCEN = new UsuarioCEN(usuarioRepository, unitOfWork);

                // Cambiar contraseña
                usuarioCEN.CambiarContraseña(usuarioId, model.ContraseñaActual, model.ContraseñaNueva);

                SessionClose();

                TempData["Success"] = "Contraseña cambiada correctamente.";
                return RedirectToAction("Perfil");
            }
            catch (UnauthorizedAccessException ex)
            {
                ModelState.AddModelError("ContraseñaActual", ex.Message);
                SessionClose();
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cambiar la contraseña: {ex.Message}");
                SessionClose();
                return View(model);
            }
        }

        // GET: /Usuario/Buscar?nombre=...
        public ActionResult Buscar(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return RedirectToAction("Index");
            }

            SessionInitialize();

            try
            {
                UsuarioRepository usuarioRepository = new UsuarioRepository(session);
                NHUnitOfWork nHUnitOfWork = new NHUnitOfWork(session);
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository, nHUnitOfWork);

                IList<Usuario> usuarios = usuarioCEN.ReadFilterByNombre(nombre).ToList();
                IEnumerable<UsuarioViewModel> list = new UsuarioAssembler().ConvertirListENToViewModel(usuarios).ToList();

                SessionClose();

                ViewBag.Busqueda = nombre;
                return View("Index", list);
            }
            catch (Exception ex)
            {
                SessionClose();
                TempData["Error"] = $"Error en la búsqueda: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }

    // ViewModels adicionales
    public class CambiarContraseñaViewModel
    {
        [Display(Name = "Contraseña Actual")]
        [Required(ErrorMessage = "La contraseña actual es obligatoria")]
        [DataType(DataType.Password)]
        public string ContraseñaActual { get; set; } = string.Empty;

        [Display(Name = "Nueva Contraseña")]
        [Required(ErrorMessage = "La nueva contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string ContraseñaNueva { get; set; } = string.Empty;

        [Display(Name = "Confirmar Nueva Contraseña")]
        [Required(ErrorMessage = "Debe confirmar la nueva contraseña")]
        [DataType(DataType.Password)]
        [Compare("ContraseñaNueva", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmarContraseñaNueva { get; set; } = string.Empty;
    }
}