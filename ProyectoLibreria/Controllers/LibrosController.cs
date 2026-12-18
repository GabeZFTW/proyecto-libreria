using Microsoft.AspNetCore.Authorization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;
using ProyectoLibreria.Models.ViewModels;
using ProyectoLibreria.Services;

namespace ProyectoLibreria.Controllers
{
    public class LibrosController : Controller
    {
        private readonly AplicationDbContext _context;

        public LibrosController(AplicationDbContext context)
        {
            _context = context;
        }

        // Catálogo público con filtro opcional de categoría y búsqueda.
        [HttpGet]
        public async Task<IActionResult> Index(int? categoriaId, string? buscar)
        {
            var consulta = _context.Libros.AsNoTracking().Include(l => l.Categoria).AsQueryable();
            if (categoriaId is > 0)
                consulta = consulta.Where(l => l.CategoriaId == categoriaId.Value);
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim();
                consulta = consulta.Where(l => l.Titulo.Contains(termino) || l.Autor.Contains(termino));
            }

            ViewBag.Categorias = await _context.Categorias.AsNoTracking()
                .OrderBy(c => c.Nombre).ToListAsync();
            ViewBag.CategoriaSeleccionada = categoriaId;
            ViewBag.Busqueda = buscar?.Trim();
            if (User.UsuarioActual(out var usuarioId))
                ViewBag.LibrosGuardados = await _context.Deseos.Where(d => d.UsuarioId == usuarioId)
                    .Select(d => d.LibroId).ToHashSetAsync();
            return View("Catalogo", await consulta.OrderBy(l => l.Titulo).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id, CancellationToken ct)
        {
            var libro = await _context.Libros.AsNoTracking().Include(l => l.Categoria)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (libro is null) return NotFound();
            var resenas = await _context.Resenas.AsNoTracking().Where(r => r.LibroId == id)
                .OrderByDescending(r => r.ActualizadaUtc)
                .Select(r => new ResenaPublica(r.UsuarioId, r.Usuario.Nombre, r.Calificacion, r.Comentario, r.ActualizadaUtc))
                .ToListAsync();
            var guardado = false;
            IReadOnlyList<string> avisosActivos = [];
            ResenaPublica? miResena = null;
            if (User.UsuarioActual(out var usuarioId))
            {
                guardado = await _context.Deseos.AnyAsync(d => d.UsuarioId == usuarioId && d.LibroId == id);
                miResena = resenas.SingleOrDefault(r => r.UsuarioId == usuarioId);
                if (libro.Stock <= 0)
                    avisosActivos = await _context.AvisosDisponibilidad
                        .Where(a => a.UsuarioId == usuarioId && a.LibroId == id && a.NotificadoUtc == null)
                        .Select(a => a.Modalidad).ToListAsync();
            }
            if (!User.IsInRole("Admin"))
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO VistasLibros (LibroId, Total)
                    SELECT Id, 1 FROM Libros WHERE Id = {id}
                    ON DUPLICATE KEY UPDATE Total = VistasLibros.Total + 1
                    """, ct);
            }
            return View(new LibroDetalleViewModel(libro, guardado, resenas, miResena, avisosActivos));
        }

        [HttpGet]
        public IActionResult Detalle(int id) => RedirectToAction(nameof(Detalles), new { id });

        // Una compra o renta descuenta solo una unidad, incluso ante peticiones simultáneas.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcesarOperacion(int libroId, string tipoOperacion)
        {
            if (tipoOperacion != "Compra" && tipoOperacion != "Renta")
                return BadRequest("Tipo de operación no válido.");

            if (!User.UsuarioActual(out int usuarioId))
                return Challenge();

            var libro = await _context.Libros.AsNoTracking().Where(l => l.Id == libroId)
                .Select(l => new { l.Id, l.PrecioCompra, l.PrecioRenta })
                .FirstOrDefaultAsync();
            if (libro == null) return NotFound();

            await using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // La condición Stock > 0 y la resta se ejecutan en UNA sentencia SQL.
                int afectados = await _context.Libros
                    .Where(l => l.Id == libroId && l.Stock > 0)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.Stock, l => l.Stock - 1));

                if (afectados != 1)
                {
                    await dbTransaction.RollbackAsync();
                    TempData["Error"] = "El libro se encuentra agotado.";
                    return RedirectToAction(nameof(Detalles), new { id = libroId });
                }

                DateTime ahora = DateTime.Now;
                var transaccion = new Transaccion
                {
                    // 20 caracteres, compatible con NumeroRecibo VARCHAR(20) UNIQUE.
                    NumeroRecibo = "REC-" + Guid.NewGuid().ToString("N")[..16].ToUpperInvariant(),
                    LibroId = libroId,
                    UsuarioId = usuarioId,
                    TipoOperacion = tipoOperacion,
                    MontoTotal = tipoOperacion == "Compra" ? libro.PrecioCompra : libro.PrecioRenta,
                    FechaTransaccion = ahora,
                    EstadoDevolucion = tipoOperacion == "Renta" ? "Pendiente" : "N/A",
                    FechaDevolucionEsperada = tipoOperacion == "Renta" ? ahora.AddDays(30) : null
                };

                _context.Transacciones.Add(transaccion);
                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();
                return RedirectToAction(nameof(Recibo), new { id = transaccion.Id });
            }
            catch (DbUpdateException)
            {
                await dbTransaction.RollbackAsync();
                TempData["Error"] = "No se pudo registrar la operación. Inténtalo nuevamente.";
                return RedirectToAction(nameof(Detalles), new { id = libroId });
            }
        }

        // Innovación: "Pruébalo alquilado, quédatelo con descuento" (convierte un alquiler pendiente en compra descontando lo ya pagado).
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConvertirRentaACompra(int transaccionId)
        {
            if (!User.UsuarioActual(out int usuarioId))
                return Challenge();

            await using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var renta = await _context.Transacciones
                    .Include(t => t.Libro)
                    .FirstOrDefaultAsync(t =>
                        t.Id == transaccionId &&
                        t.UsuarioId == usuarioId &&
                        t.TipoOperacion == "Renta" &&
                        t.EstadoDevolucion == "Pendiente");

                if (renta == null || renta.Libro == null)
                {
                    await dbTransaction.RollbackAsync();
                    TempData["LectorMensaje"] = "El alquiler ya no está pendiente o no se puede convertir.";
                    return RedirectToAction("Index", "Perfil");
                }

                // Actualización atómica para evitar doble conversión simultánea.
                int actualizados = await _context.Transacciones
                    .Where(t => t.Id == transaccionId && t.UsuarioId == usuarioId && t.TipoOperacion == "Renta" && t.EstadoDevolucion == "Pendiente")
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.EstadoDevolucion, "Comprado"));

                if (actualizados != 1)
                {
                    await dbTransaction.RollbackAsync();
                    TempData["LectorMensaje"] = "Este alquiler ya fue convertido anteriormente.";
                    return RedirectToAction("Index", "Perfil");
                }

                // El cliente ya posee el ejemplar físico, por lo que no se vuelve a descontar stock.
                decimal pagadoAlquiler = renta.MontoTotal;
                decimal diferencia = Math.Max(0.01m, renta.Libro.PrecioCompra - pagadoAlquiler);

                var compra = new Transaccion
                {
                    NumeroRecibo = "REC-" + Guid.NewGuid().ToString("N")[..16].ToUpperInvariant(),
                    LibroId = renta.LibroId,
                    UsuarioId = usuarioId,
                    TipoOperacion = "Compra",
                    MontoTotal = diferencia,
                    FechaTransaccion = DateTime.Now,
                    EstadoDevolucion = "N/A",
                    FechaDevolucionEsperada = null
                };

                _context.Transacciones.Add(compra);
                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                TempData["Exito"] = $"¡Alquiler convertido en compra! Descontamos S/ {pagadoAlquiler:F2} de tu alquiler previo (precio regular S/ {renta.Libro.PrecioCompra:F2}); solo pagaste la diferencia de S/ {diferencia:F2}.";
                return RedirectToAction(nameof(Recibo), new { id = compra.Id });
            }
            catch (DbUpdateException)
            {
                await dbTransaction.RollbackAsync();
                TempData["LectorMensaje"] = "No se pudo completar la conversión. Inténtalo nuevamente.";
                return RedirectToAction("Index", "Perfil");
            }
        }

        [Authorize]
        [HttpGet]
        public IActionResult Historial() => RedirectToAction("Index", "Perfil");

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Recibo(int id)
        {
            var transaccion = await _context.Transacciones.AsNoTracking()
                .Include(t => t.Libro).FirstOrDefaultAsync(t => t.Id == id);
            if (transaccion == null) return NotFound();
            if (!PuedeConsultarRecibo(transaccion)) return Forbid();
            return View(transaccion);
        }

        private bool PuedeConsultarRecibo(Transaccion transaccion)
        {
            // Los recibos antiguos con UsuarioId NULL quedan disponibles solo para administradores.
            return User.IsInRole("Admin") ||
                (User.UsuarioActual(out int usuarioId) && transaccion.UsuarioId == usuarioId);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> DescargarReciboPdf(int id)
        {
            var transaccion = await _context.Transacciones.AsNoTracking()
                .Include(t => t.Libro).FirstOrDefaultAsync(t => t.Id == id);
            if (transaccion == null) return NotFound();
            if (!PuedeConsultarRecibo(transaccion)) return Forbid();

            using (MemoryStream ms = new MemoryStream())
            {
                Document document = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter writer = PdfWriter.GetInstance(document, ms);
                document.Open();

                // Estilos de Fuente
                Font tituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.Black);
                Font subTituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.Gray);
                Font textoFont = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.Black);
                Font destacadoFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.DarkGray);

                // Encabezado
                document.Add(new Paragraph("PROYECTO LIBRERÍA", tituloFont));
                document.Add(new Paragraph($"Comprobante de Operación - {transaccion.NumeroRecibo}", subTituloFont));
                document.Add(new Paragraph("------------------------------------------------------------------------------------------------", subTituloFont));
                document.Add(new Paragraph(" "));

                // Contenido en Tabla
                PdfPTable table = new PdfPTable(2);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 40f, 60f });

                table.AddCell(new PdfPCell(new Phrase("Fecha de Operación:", destacadoFont)) { Border = 0 });
                table.AddCell(new PdfPCell(new Phrase(transaccion.FechaTransaccion.ToString("dd/MM/yyyy HH:mm"), textoFont)) { Border = 0 });

                table.AddCell(new PdfPCell(new Phrase("Libro:", destacadoFont)) { Border = 0 });
                table.AddCell(new PdfPCell(new Phrase(transaccion.Libro?.Titulo ?? "N/A", textoFont)) { Border = 0 });

                table.AddCell(new PdfPCell(new Phrase("Tipo de Operación:", destacadoFont)) { Border = 0 });
                table.AddCell(new PdfPCell(new Phrase(transaccion.TipoOperacion, textoFont)) { Border = 0 });

                table.AddCell(new PdfPCell(new Phrase("Monto Total:", destacadoFont)) { Border = 0 });
                table.AddCell(new PdfPCell(new Phrase($"S/ {transaccion.MontoTotal:F2}", textoFont)) { Border = 0 });

                if (transaccion.TipoOperacion == "Renta")
                {
                    table.AddCell(new PdfPCell(new Phrase("Devolución Máxima:", destacadoFont)) { Border = 0 });
                    table.AddCell(new PdfPCell(new Phrase(transaccion.FechaDevolucionEsperada?.ToString("dd/MM/yyyy") ?? "N/A", textoFont)) { Border = 0 });

                    table.AddCell(new PdfPCell(new Phrase("Estado Devolución:", destacadoFont)) { Border = 0 });
                    table.AddCell(new PdfPCell(new Phrase(transaccion.EstadoDevolucion, textoFont)) { Border = 0 });
                }

                document.Add(table);
                document.Add(new Paragraph(" "));
                document.Add(new Paragraph("¡Gracias por su preferencia!", subTituloFont));

                document.Close();
                byte[] bytes = ms.ToArray();
                return File(bytes, "application/pdf", $"Recibo_{transaccion.NumeroRecibo}.pdf");
            }
        }
    }
}
