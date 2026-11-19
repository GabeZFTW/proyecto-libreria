using Microsoft.AspNetCore.Authorization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;

namespace ProyectoLibreria.Controllers
{
    public class LibrosController : Controller
    {
        private readonly AplicationDbContext _context;

        public LibrosController(AplicationDbContext context)
        {
            _context = context;
        }

        // 1. Mostrar Catálogo Principal
        public async Task<IActionResult> Index(int? categoriaId)
        {
            // Obtener todos los libros incluyendo su categoría
            var consulta = _context.Libros
                .Include(l => l.Categoria)
                .AsQueryable();

            // Si se seleccionó una categoría, filtrar los libros
            if (categoriaId.HasValue && categoriaId.Value > 0)
            {
                consulta = consulta.Where(l => l.CategoriaId == categoriaId.Value);
            }

            var libros = await consulta.ToListAsync();

            // Obtener las categorías para el filtro
            ViewBag.Categorias = await _context.Categorias
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            // Mantener seleccionada la categoría
            ViewBag.CategoriaSeleccionada = categoriaId;

            return View("Catalogo", libros);
        }


        // 2. Ver Detalles del Libro (Soporta llamadas a /Libros/Detalle/1 y /Libros/Detalles/1)
        // GET: Libros/Detalles/1
        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var libro = await _context.Libros
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (libro == null) return NotFound();

            return View(libro);
        }

        // Redirección si se llama en singular
        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            return RedirectToAction(nameof(Detalles), new { id });
        }

        // 3. Procesar Transacción (Compra o Renta)
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ProcesarOperacion(int libroId, string tipoOperacion)
        {
            var libro = await _context.Libros.FindAsync(libroId);

            if (libro == null) return NotFound();

            // Validar stock disponible
            if (libro.Stock <= 0)
            {
                TempData["Error"] = "El libro se encuentra agotado.";
                return RedirectToAction(nameof(Detalle), new { id = libroId });
            }

            // Descontar Stock
            libro.Stock -= 1;

            // Calcular monto según tipo de operación
            decimal monto = (tipoOperacion == "Compra") ? libro.PrecioCompra : libro.PrecioRenta;

            // Generar número de recibo único (ejemplo: REC-20260806-1234)
            string numeroRecibo = "REC-" + DateTime.Now.ToString("yyyyMMddHHmmss");

            var transaccion = new Transaccion
            {
                NumeroRecibo = numeroRecibo,
                LibroId = libroId,
                TipoOperacion = tipoOperacion,
                MontoTotal = monto,
                FechaTransaccion = DateTime.Now,
                EstadoDevolucion = (tipoOperacion == "Renta") ? "Pendiente" : "N/A",
                FechaDevolucionEsperada = (tipoOperacion == "Renta") ? DateTime.Now.AddDays(30) : null
            };

            _context.Transacciones.Add(transaccion);
            await _context.SaveChangesAsync();

            // Redirigir al recibo
            return RedirectToAction("Recibo", new { id = transaccion.Id });
        }

        // 4. Mostrar Recibo de Confirmación
        public async Task<IActionResult> Recibo(int id)
        {
            var transaccion = await _context.Transacciones
                .Include(t => t.Libro)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaccion == null) return NotFound();

            return View(transaccion);
        }



        // 5. Descargar Recibo en PDF
        [HttpGet]
        public async Task<IActionResult> DescargarReciboPdf(int id)
        {
            var transaccion = await _context.Transacciones
                .Include(t => t.Libro)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaccion == null) return NotFound();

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