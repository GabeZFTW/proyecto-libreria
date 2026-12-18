using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models.ViewModels;
using ProyectoLibreria.Services;

namespace ProyectoLibreria.Controllers;

// Recomendaciones guiadas, chat IA (Gemini) y preferencias personalizadas del lector.
public sealed class AsistenteController(
    CatalogoInteligenteService catalogo,
    RecomendacionesLectorService lector,
    AsistenteGuiadoService guiado,
    GeminiAsistenteService gemini,
    AplicationDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Ayuda() => View();

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Index(
        int? categoriaId, string? tipo = "alquiler", string? presupuesto = null,
        string? interes = null, bool buscar = false, int? libroReferenciaId = null,
        CancellationToken ct = default)
    {
        var model = new AsistenteViewModel
        {
            CategoriaId = categoriaId,
            Tipo = CatalogoInteligenteService.NormalizarTipo(tipo),
            Presupuesto = presupuesto?.Trim(),
            LibroReferenciaId = libroReferenciaId is > 0 ? libroReferenciaId : null,
            Interes = interes?.Trim(),
            ResultadosSolicitados = buscar,
            Categorias = await catalogo.CategoriasAsync(ct),
            LibrosParaElegir = await db.Libros.AsNoTracking().OrderBy(l => l.Titulo).Take(500).ToListAsync(ct)
        };

        if (User.UsuarioActual(out var usuarioId))
        {
            model.SesionIniciada = true;
            var preferencias = await lector.ObtenerAsync(usuarioId, ct);
            if (preferencias is not null)
            {
                model.CategoriasPreferidas = RecomendacionesLectorService.ParseIds(preferencias.CategoriaIds);
                model.ObrasFavoritas = RecomendacionesLectorService.ParseIds(preferencias.LibroIds);
                model.AnalizarHistorial = preferencias.AnalizarHistorial;
                model.RecomendacionesPersonales = await lector.RecomendarAsync(usuarioId, 6, ct);
            }
        }

        decimal? limitePresupuesto = null;
        if (!string.IsNullOrEmpty(model.Presupuesto))
        {
            var valor = model.Presupuesto.Replace(',', '.');
            var separador = valor.IndexOf('.');
            if ((separador < 0 || valor.Length - separador is 2 or 3) &&
                decimal.TryParse(valor, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var importe) &&
                importe <= 999999)
            {
                limitePresupuesto = importe;
            }
            else
            {
                ModelState.AddModelError(nameof(presupuesto),
                    "Ingresa un presupuesto entre 0 y 999999 soles, con hasta dos decimales.");
            }
        }

        if (categoriaId is > 0 && !model.Categorias.Any(categoria => categoria.Id == categoriaId))
            ModelState.AddModelError(nameof(categoriaId), "Elige un género del catálogo.");
        if (model.Interes?.Length > 100)
            ModelState.AddModelError(nameof(interes), "El texto debe tener máximo 100 caracteres.");

        if (buscar && ModelState.IsValid)
            model.Recomendaciones = await catalogo.BuscarAsync(
                model.CategoriaId, model.Interes, model.Tipo, limitePresupuesto, true, 5, ct,
                excluirLibroId: model.LibroReferenciaId);

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarPreferencias(
        [FromForm] int[] categoriasPreferidas, [FromForm] int[] obrasFavoritas,
        [FromForm] bool analizarHistorial, [FromForm] string? retorno, CancellationToken ct)
    {
        if (!User.UsuarioActual(out var usuarioId)) return Challenge();
        if (categoriasPreferidas.Length > 10 || obrasFavoritas.Length > 15)
        {
            TempData["PreferenciasError"] = "Selecciona hasta 10 géneros y 15 obras.";
            return Url.IsLocalUrl(retorno) ? LocalRedirect(retorno!) : RedirectToAction(nameof(Index));
        }
        await lector.GuardarAsync(usuarioId, categoriasPreferidas, obrasFavoritas, analizarHistorial, ct);
        TempData["PreferenciasOk"] = "¡Tus gustos se han guardado! Descubre tus nuevas recomendaciones.";
        return Url.IsLocalUrl(retorno) ? LocalRedirect(retorno!) : RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> ResumenUsuario(CancellationToken ct)
    {
        int? usuarioId = User.UsuarioActual(out var id) ? id : null;
        var resumen = await guiado.ObtenerResumenUsuarioAsync(usuarioId, ct);
        return Ok(resumen);
    }

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> RecomendarGuiado(
        [FromQuery] CuestionarioAsistenteRequest req, CancellationToken ct)
    {
        int? usuarioId = User.UsuarioActual(out var id) ? id : null;
        var resultado = await guiado.RecomendarPorCuestionarioAsync(req, usuarioId, ct);
        return Ok(resultado);
    }

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> CitaACiegas(
        string? estadoAnimo = null, int? excluirLibroId = null, CancellationToken ct = default)
    {
        int? usuarioId = User.UsuarioActual(out var id) ? id : null;
        var cita = await guiado.GenerarCitaACiegasAsync(estadoAnimo, excluirLibroId, usuarioId, ct);
        if (cita is null) return NotFound(new { mensaje = "No hay libros disponibles en este momento." });
        return Ok(cita);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("gemini-chat")]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> PreguntarIA([FromBody] PreguntaIaRequest req, CancellationToken ct = default)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Pregunta))
            return BadRequest(new { mensaje = "Escribe una pregunta para el librero." });

        int? usuarioId = User.UsuarioActual(out var id) ? id : null;
        var resultado = await gemini.ResponderAsync(req.Pregunta, req.Historial, usuarioId, ct);
        return Ok(resultado);
    }
}
