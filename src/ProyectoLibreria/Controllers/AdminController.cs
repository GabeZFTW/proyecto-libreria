using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;

namespace ProyectoLibreria.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminController(AplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // 1. Listado de Libros
        public async Task<IActionResult> Index()
        {
            var libros = await _context.Libros.Include(l => l.Categoria).ToListAsync();
            return View(libros);
        }

        // 2. Formulario Crear (GET)
        public async Task<IActionResult> Crear()
        {
            ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "Id", "Nombre");
            return View();
        }

        // 3. Crear Libro con subida de imagen local o URL (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Libro libro, IFormFile? imagenFile)
        {
            if (ModelState.IsValid)
            {
                // Prioridad: Si subió un archivo local desde su computadora
                if (imagenFile != null && imagenFile.Length > 0)
                {
                    string folder = Path.Combine(_environment.WebRootPath, "image");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imagenFile.FileName);
                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imagenFile.CopyToAsync(stream);
                    }

                    libro.ImagenUrl = "/image/" + fileName;
                }

                _context.Add(libro);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Libro guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "Id", "Nombre", libro.CategoriaId);
            return View(libro);
        }

        // 4. Formulario Editar (GET)
        public async Task<IActionResult> Editar(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound();

            ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "Id", "Nombre", libro.CategoriaId);
            return View(libro);
        }

        // 5. Guardar Edición sin perder la imagen previa (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Libro libro, IFormFile? imagenFile)
        {
            if (id != libro.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Si se subió un nuevo archivo local, reemplazamos la ruta
                if (imagenFile != null && imagenFile.Length > 0)
                {
                    string folder = Path.Combine(_environment.WebRootPath, "image");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imagenFile.FileName);
                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imagenFile.CopyToAsync(stream);
                    }

                    libro.ImagenUrl = "/image/" + fileName;
                }
                else
                {
                    // Si NO subió un archivo nuevo ni escribió una nueva URL, recuperamos la ImagenUrl original de la BD
                    var imagenOriginal = await _context.Libros
                        .AsNoTracking()
                        .Where(l => l.Id == id)
                        .Select(l => l.ImagenUrl)
                        .FirstOrDefaultAsync();

                    if (string.IsNullOrWhiteSpace(libro.ImagenUrl))
                    {
                        libro.ImagenUrl = imagenOriginal ?? string.Empty;
                    }
                }

                _context.Update(libro);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Libro actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "Id", "Nombre", libro.CategoriaId);
            return View(libro);
        }

        // 6. Eliminar Libro (POST)
        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Libro eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }

        // 7. Listado de Rentas y Estado de Devolución (GET)
        public async Task<IActionResult> Devoluciones()
        {
            var rentas = await _context.Transacciones
                .Include(t => t.Libro)
                .Where(t => t.TipoOperacion == "Renta")
                .OrderByDescending(t => t.FechaTransaccion)
                .ToListAsync();

            return View(rentas);
        }

        // 8. Marcar como Devuelto y sumar +1 al Stock (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarDevuelto(int id)
        {
            var transaccion = await _context.Transacciones
                .Include(t => t.Libro)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaccion != null && transaccion.EstadoDevolucion == "Pendiente")
            {
                transaccion.EstadoDevolucion = "Devuelto";

                if (transaccion.Libro != null)
                {
                    transaccion.Libro.Stock += 1;
                }

                await _context.SaveChangesAsync();
                TempData["Exito"] = "El libro ha sido devuelto correctamente. Stock actualizado (+1).";
            }

            return RedirectToAction(nameof(Devoluciones));
        }
    }
}