using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;
using ProyectoLibreria.Services;
using System.Diagnostics;

namespace ProyectoLibreria.Controllers
{
    public class HomeController : Controller
    {
        private readonly AplicationDbContext _context;

        public HomeController(AplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var libros = await _context.Libros.AsNoTracking()
                .Include(l => l.Categoria)
                .OrderBy(l => l.Titulo)
                .ToListAsync();
            if (User.UsuarioActual(out var usuarioId))
                ViewBag.LibrosGuardados = await _context.Deseos.Where(d => d.UsuarioId == usuarioId)
                    .Select(d => d.LibroId).ToHashSetAsync();
            return View(libros);
        }

        [HttpGet]
        public IActionResult Privacy() => View();

        // La configuración de producción UseExceptionHandler("/Home/Error") requiere esta acción.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [HttpGet]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
