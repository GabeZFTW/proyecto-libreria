using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;
using ProyectoLibreria.Models.ViewModels;
using ProyectoLibreria.Services;

namespace ProyectoLibreria.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private const long MaxImagenBytes = 5 * 1024 * 1024; // 5 MB
        private readonly AplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly AvisosService _avisos;

        public AdminController(AplicationDbContext context, IWebHostEnvironment environment, AvisosService avisos)
        {
            _context = context;
            _environment = environment;
            _avisos = avisos;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var libros = await _context.Libros.AsNoTracking().Include(l => l.Categoria)
                .OrderBy(l => l.Titulo).ToListAsync();
            return View(libros);
        }

        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Estadisticas(CancellationToken ct)
        {
            var compras = _context.Transacciones.AsNoTracking().Where(t => t.TipoOperacion == "Compra");
            var librosComprados = await (
                from compra in compras
                join libro in _context.Libros on compra.LibroId equals libro.Id
                group libro by new { libro.Id, libro.Titulo, libro.Autor } into grupo
                orderby grupo.LongCount() descending, grupo.Key.Titulo, grupo.Key.Id
                select new EstadisticaLibro(grupo.Key.Id, grupo.Key.Titulo, grupo.Key.Autor, grupo.LongCount())
            ).ToListAsync(ct);

            var generosComprados = await (
                from compra in compras
                join libro in _context.Libros on compra.LibroId equals libro.Id
                group libro by new
                {
                    libro.CategoriaId,
                    Nombre = libro.Categoria == null ? "Sin género" : libro.Categoria.Nombre
                } into grupo
                orderby grupo.LongCount() descending, grupo.Key.Nombre
                select new EstadisticaGenero(grupo.Key.Nombre, grupo.LongCount())
            ).ToListAsync(ct);

            var librosDeseados = await _context.Deseos.AsNoTracking()
                .GroupBy(d => new { d.LibroId, d.Libro.Titulo, d.Libro.Autor })
                .OrderByDescending(grupo => grupo.LongCount()).ThenBy(grupo => grupo.Key.Titulo).ThenBy(grupo => grupo.Key.LibroId)
                .Select(grupo => new EstadisticaLibro(grupo.Key.LibroId, grupo.Key.Titulo, grupo.Key.Autor, grupo.LongCount()))
                .ToListAsync(ct);

            var vistosSinCompras = await _context.VistasLibros.AsNoTracking()
                .Where(v => v.Total > 0 && !compras.Any(c => c.LibroId == v.LibroId))
                .OrderByDescending(v => v.Total).ThenBy(v => v.Libro.Titulo).ThenBy(v => v.LibroId)
                .Select(v => new EstadisticaLibro(v.LibroId, v.Libro.Titulo, v.Libro.Autor, v.Total))
                .ToListAsync(ct);

            return View(new EstadisticasViewModel(librosComprados, generosComprados, librosDeseados, vistosSinCompras));
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCategorias();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            [Bind("Titulo,Autor,PrecioCompra,PrecioRenta,Stock,CategoriaId,Descripcion,ImagenUrl")] Libro libro,
            IFormFile? imagenFile)
        {
            ValidarImagen(imagenFile);
            if (imagenFile is not { Length: > 0 } && !UrlImagenValida(libro.ImagenUrl))
                ModelState.AddModelError(nameof(Libro.ImagenUrl), "La URL debe utilizar HTTPS o comenzar por /image/.");
            if (libro.CategoriaId.HasValue &&
                !await _context.Categorias.AnyAsync(c => c.Id == libro.CategoriaId.Value))
                ModelState.AddModelError(nameof(Libro.CategoriaId), "Selecciona una categoría existente.");

            if (!ModelState.IsValid)
            {
                await CargarCategorias(libro.CategoriaId);
                return View(libro);
            }

            if (imagenFile is { Length: > 0 })
                libro.ImagenUrl = await GuardarPortada(imagenFile);

            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
            TempData["Exito"] = "Libro guardado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound();
            await CargarCategorias(libro.CategoriaId);
            return View(libro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id,
            [Bind("Id,Titulo,Autor,PrecioCompra,PrecioRenta,Stock,CategoriaId,Descripcion")] Libro cambios,
            IFormFile? imagenFile, string? nuevaUrl)
        {
            if (id != cambios.Id) return NotFound();
            await using var tx = await _context.Database.BeginTransactionAsync();
            var existente = await _avisos.BloquearLibroAsync(id);
            if (existente == null) return NotFound();

            ValidarImagen(imagenFile);
            if (imagenFile is not { Length: > 0 } && !UrlImagenValida(nuevaUrl))
                ModelState.AddModelError("nuevaUrl", "La URL debe utilizar HTTPS o comenzar por /image/.");
            if (cambios.CategoriaId.HasValue &&
                !await _context.Categorias.AnyAsync(c => c.Id == cambios.CategoriaId.Value))
                ModelState.AddModelError(nameof(Libro.CategoriaId), "Selecciona una categoría existente.");

            if (!ModelState.IsValid)
            {
                cambios.ImagenUrl = existente.ImagenUrl;
                await CargarCategorias(cambios.CategoriaId);
                return View(cambios);
            }

            // Solo los campos permitidos se copian al objeto rastreado por EF.
            var repuesto = existente.Stock == 0 && cambios.Stock > 0;
            existente.Titulo = cambios.Titulo;
            existente.Autor = cambios.Autor;
            existente.PrecioCompra = cambios.PrecioCompra;
            existente.PrecioRenta = cambios.PrecioRenta;
            existente.Stock = cambios.Stock;
            existente.CategoriaId = cambios.CategoriaId;
            existente.Descripcion = cambios.Descripcion;

            // Prioridad: archivo subido > URL nueva > portada que ya tenía el libro.
            if (imagenFile is { Length: > 0 })
                existente.ImagenUrl = await GuardarPortada(imagenFile);
            else if (!string.IsNullOrWhiteSpace(nuevaUrl))
                existente.ImagenUrl = nuevaUrl.Trim();

            await _context.SaveChangesAsync();
            if (repuesto) await _avisos.NotificarAsync(id);
            await tx.CommitAsync();
            TempData["Exito"] = "Libro actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound();

            // Conservar libros históricos permite abrir recibos y devoluciones antiguas.
            if (await _context.Transacciones.AnyAsync(t => t.LibroId == id))
            {
                TempData["Error"] = "No puedes eliminar un libro con ventas o alquileres registrados.";
                return RedirectToAction(nameof(Index));
            }

            _context.Libros.Remove(libro);
            try
            {
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Libro eliminado.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se pudo eliminar el libro porque tiene información relacionada.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Devoluciones()
        {
            var rentas = await _context.Transacciones.AsNoTracking().Include(t => t.Libro)
                .Where(t => t.TipoOperacion == "Renta")
                .OrderByDescending(t => t.FechaTransaccion).ToListAsync();
            return View(rentas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarDevuelto(int id)
        {
            var renta = await _context.Transacciones.AsNoTracking()
                .Where(t => t.Id == id && t.TipoOperacion == "Renta")
                .Select(t => new { t.Id, t.LibroId }).FirstOrDefaultAsync();
            if (renta == null) return NotFound();

            await using var tx = await _context.Database.BeginTransactionAsync();
            var libro = await _avisos.BloquearLibroAsync(renta.LibroId);
            if (libro is null) return NotFound();
            // Evita doble devolución (incluso ante dos clics o peticiones simultáneas).
            int actualizadas = await _context.Transacciones
                .Where(t => t.Id == id && t.TipoOperacion == "Renta" && t.EstadoDevolucion == "Pendiente")
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.EstadoDevolucion, "Devuelto"));

            if (actualizadas == 1)
            {
                int librosActualizados = await _context.Libros.Where(l => l.Id == renta.LibroId)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.Stock, l => l.Stock + 1));
                if (librosActualizados != 1)
                {
                    await tx.RollbackAsync();
                    TempData["Error"] = "No se pudo restaurar el stock. La devolución no se guardó.";
                    return RedirectToAction(nameof(Devoluciones));
                }
                if (libro.Stock == 0) await _avisos.NotificarAsync(renta.LibroId);
                await tx.CommitAsync();
                TempData["Exito"] = "Devolución confirmada. Stock actualizado (+1).";
            }
            else
            {
                await tx.RollbackAsync();
                TempData["Error"] = "Esta renta ya fue devuelta o cambió de estado.";
            }
            return RedirectToAction(nameof(Devoluciones));
        }

        private async Task CargarCategorias(int? seleccion = null)
        {
            ViewBag.Categorias = new SelectList(
                await _context.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(),
                "Id", "Nombre", seleccion);
        }

        private void ValidarImagen(IFormFile? archivo)
        {
            if (archivo == null || archivo.Length == 0) return;
            if (archivo.Length > MaxImagenBytes)
            {
                ModelState.AddModelError("imagenFile", "La portada no puede superar 5 MB.");
                return;
            }

            // No confiar en ContentType: inspeccionar los bytes reales del archivo.
            byte[] cabecera = new byte[12];
            using var stream = archivo.OpenReadStream();
            int leidos = stream.Read(cabecera, 0, cabecera.Length);
            string extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            bool jpeg = (extension is ".jpg" or ".jpeg") && leidos >= 3 &&
                cabecera[0] == 0xFF && cabecera[1] == 0xD8 && cabecera[2] == 0xFF;
            bool png = extension == ".png" && leidos >= 8 &&
                cabecera.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
            bool webp = extension == ".webp" && leidos >= 12 &&
                System.Text.Encoding.ASCII.GetString(cabecera, 0, 4) == "RIFF" &&
                System.Text.Encoding.ASCII.GetString(cabecera, 8, 4) == "WEBP";
            if (!jpeg && !png && !webp)
                ModelState.AddModelError("imagenFile", "Solo se admiten imágenes JPG, PNG o WebP válidas.");
        }

        private async Task<string> GuardarPortada(IFormFile archivo)
        {
            string carpeta = Path.Combine(_environment.WebRootPath, "image");
            Directory.CreateDirectory(carpeta);
            // Nombre aleatorio: no se conserva el nombre enviado por el navegador.
            string nombre = Guid.NewGuid().ToString("N") + Path.GetExtension(archivo.FileName).ToLowerInvariant();
            await using var stream = new FileStream(Path.Combine(carpeta, nombre), FileMode.CreateNew);
            await archivo.CopyToAsync(stream);
            return "/image/" + nombre;
        }

        private static bool UrlImagenValida(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return true;
            if (url.StartsWith("/image/", StringComparison.OrdinalIgnoreCase) &&
                !url.Contains("..", StringComparison.Ordinal) &&
                !url.Contains('\\')) return true;
            return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                uri.Scheme == Uri.UriSchemeHttps;
        }
    }
}
