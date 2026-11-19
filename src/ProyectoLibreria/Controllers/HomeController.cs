using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;

namespace ProyectoLibreria.Controllers
{
    public class HomeController : Controller
    {
        private readonly AplicationDbContext _context;

        public HomeController(AplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Consultar la lista de libros desde MySQL
            var libros = await _context.Libros.Include(l => l.Categoria).ToListAsync();

            // Pasar la lista a la vista
            return View(libros);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
