using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;
using System.Security.Claims;

namespace ProyectoLibreria.Controllers
{
    public class CuentaController : Controller
    {
        private readonly AplicationDbContext _context;

        public CuentaController(AplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Registro() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(
            [Bind("Nombre,Email,Password")] Usuario usuario, string confirmarPassword)
        {
            usuario.Nombre = (usuario.Nombre ?? string.Empty).Trim();
            usuario.Email = (usuario.Email ?? string.Empty).Trim().ToLowerInvariant();

            if (usuario.Email.Any(char.IsWhiteSpace))
                ModelState.AddModelError(nameof(Usuario.Email), "Ingresa un correo sin espacios.");

            if (usuario.Password != confirmarPassword)
                ModelState.AddModelError("", "Las contraseñas no coinciden.");

            if (ModelState.IsValid && await _context.Usuarios.AnyAsync(u => u.Email == usuario.Email))
                ModelState.AddModelError("", "Ya existe una cuenta registrada con ese correo.");

            if (!ModelState.IsValid)
                return View(usuario);

            usuario.Rol = "Cliente"; // Nunca aceptar el rol suministrado por el navegador.
            usuario.Password = BCrypt.Net.BCrypt.HashPassword(usuario.Password);

            _context.Usuarios.Add(usuario);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Incluye la carrera entre dos intentos de registro del mismo correo (índice UNIQUE).
                usuario.Password = string.Empty;
                ModelState.Remove(nameof(Usuario.Password));
                ModelState.AddModelError("", "No se pudo registrar la cuenta. Verifica el correo e inténtalo nuevamente.");
                return View(usuario);
            }

            TempData["Exito"] = "Cuenta creada correctamente. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            email = (email ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Ingresa tu correo y contraseña.");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(password, usuario.Password))
            {
                ModelState.AddModelError("", "Correo o contraseña incorrectos.");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol),
                // Compatibilidad con cookies de versiones anteriores.
                new Claim("UsuarioId", usuario.Id.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            if (usuario.Rol == "Admin")
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccesoDenegado() => View();
    }
}
