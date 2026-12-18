using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;
using ProyectoLibreria.Models.ViewModels;
using ProyectoLibreria.Services;

namespace ProyectoLibreria.Controllers;

[Authorize]
public sealed class PerfilController(
    AplicationDbContext context,
    AvisosService avisos,
    RecomendacionesLectorService lector) : Controller
{
    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Index(CancellationToken ct, [FromQuery] PerfilSeccion seccion = PerfilSeccion.Historial)
    {
        if (!User.UsuarioActual(out var usuarioId)) return Challenge();
        var cuenta = await context.Usuarios.AsNoTracking().Where(u => u.Id == usuarioId)
            .Select(u => new { u.Nombre, u.Email, u.Rol }).SingleOrDefaultAsync(ct);
        if (cuenta is null) return Forbid();

        ViewData["AvisosNuevos"] = await avisos.ContarSinLeerAsync(usuarioId, ct);
        if (!Enum.IsDefined(seccion)) seccion = PerfilSeccion.Historial;

        IReadOnlyList<Transaccion> historial = seccion == PerfilSeccion.Historial
            ? await context.Transacciones.AsNoTracking().Include(t => t.Libro)
                .Where(t => t.UsuarioId == usuarioId)
                .OrderByDescending(t => t.FechaTransaccion).ThenByDescending(t => t.Id).ToListAsync(ct)
            : [];
        IReadOnlyList<Libro> deseos = seccion == PerfilSeccion.Deseos
            ? await context.Deseos.AsNoTracking().Where(d => d.UsuarioId == usuarioId)
                .Select(d => d.Libro).OrderBy(l => l.Titulo).ToListAsync(ct)
            : [];
        IReadOnlyList<AvisoDisponibilidad> avisosDelLector = seccion == PerfilSeccion.Avisos
            ? await context.AvisosDisponibilidad.AsNoTracking().Include(a => a.Libro)
                .Where(a => a.UsuarioId == usuarioId).OrderByDescending(a => a.SolicitadoUtc).ToListAsync(ct)
            : [];

        PerfilGustosViewModel? gustos = null;
        if (seccion == PerfilSeccion.Gustos)
        {
            var categorias = await context.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(ct);
            var librosParaElegir = await context.Libros.AsNoTracking().OrderBy(l => l.Titulo).Take(500).ToListAsync(ct);
            var preferencias = await lector.ObtenerAsync(usuarioId, ct);
            var catsPref = preferencias is not null
                ? RecomendacionesLectorService.ParseIds(preferencias.CategoriaIds)
                : [];
            var obrasPref = preferencias is not null
                ? RecomendacionesLectorService.ParseIds(preferencias.LibroIds)
                : [];
            var recs = preferencias is not null
                ? await lector.RecomendarAsync(usuarioId, 6, ct)
                : [];
            gustos = new PerfilGustosViewModel(
                categorias,
                librosParaElegir,
                catsPref,
                obrasPref,
                preferencias?.AnalizarHistorial ?? false,
                recs);
        }

        return View(new PerfilViewModel(cuenta.Nombre, cuenta.Email, cuenta.Rol, seccion, historial, deseos, avisosDelLector, gustos));
    }

    [HttpPost]
    public async Task<IActionResult> CambiarDeseo(int libroId, bool guardar, string? retorno, CancellationToken ct)
    {
        if (!User.UsuarioActual(out var usuarioId)) return Challenge();
        if (!ModelState.IsValid) return BadRequest();
        var deseos = context.Deseos.Where(d => d.UsuarioId == usuarioId && d.LibroId == libroId);

        if (!guardar)
        {
            await deseos.ExecuteDeleteAsync(ct);
        }
        else if (!await deseos.AnyAsync(ct))
        {
            if (!await context.Libros.AnyAsync(l => l.Id == libroId, ct)) return NotFound();
            context.Deseos.Add(new Deseo { UsuarioId = usuarioId, LibroId = libroId });
            try { await context.SaveChangesAsync(ct); }
            catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 })
            {
                // Otra solicitud ya guardó el mismo libro.
            }
        }
        return Url.IsLocalUrl(retorno) ? LocalRedirect(retorno!) : RedirectToAction(nameof(Index), new { seccion = PerfilSeccion.Deseos });
    }

    [HttpPost]
    public async Task<IActionResult> SolicitarAviso(int libroId, string modalidad, CancellationToken ct)
    {
        if (!User.UsuarioActual(out var usuarioId)) return Challenge();
        if (!ModelState.IsValid || !AvisoDisponibilidad.ModalidadValida(modalidad)) return BadRequest();

        await using var tx = await context.Database.BeginTransactionAsync(ct);
        var libro = await avisos.BloquearLibroAsync(libroId, ct);
        if (libro is null) return NotFound();
        if (libro.Stock > 0)
        {
            TempData["LectorMensaje"] = "El libro ya está disponible. Puedes continuar desde su ficha.";
            return RedirectToAction("Detalles", "Libros", new { id = libroId });
        }

        var aviso = await context.AvisosDisponibilidad.FindAsync([usuarioId, libroId, modalidad], ct);
        if (aviso is null)
        {
            context.AvisosDisponibilidad.Add(new AvisoDisponibilidad
            {
                UsuarioId = usuarioId,
                LibroId = libroId,
                Modalidad = modalidad,
                SolicitadoUtc = DateTime.UtcNow
            });
        }
        else if (aviso.NotificadoUtc != null)
        {
            aviso.SolicitadoUtc = DateTime.UtcNow;
            aviso.NotificadoUtc = null;
            aviso.LeidoUtc = null;
        }
        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        TempData["LectorMensaje"] = $"Recibirás un aviso en tu perfil cuando el libro esté disponible para {modalidad.ToLowerInvariant()}.";
        return RedirectToAction("Detalles", "Libros", new { id = libroId });
    }

    [HttpPost]
    public async Task<IActionResult> CancelarAviso(int libroId, string modalidad, CancellationToken ct)
    {
        if (!User.UsuarioActual(out var usuarioId)) return Challenge();
        if (!ModelState.IsValid || !AvisoDisponibilidad.ModalidadValida(modalidad)) return BadRequest();
        await context.AvisosDisponibilidad
            .Where(a => a.UsuarioId == usuarioId && a.LibroId == libroId && a.Modalidad == modalidad
                && a.NotificadoUtc == null)
            .ExecuteDeleteAsync(ct);
        return RedirectToAction(nameof(Index), new { seccion = PerfilSeccion.Avisos });
    }

    [HttpPost]
    public async Task<IActionResult> LeerAviso(int libroId, string modalidad, CancellationToken ct)
    {
        if (!User.UsuarioActual(out var usuarioId)) return Challenge();
        if (!ModelState.IsValid || !AvisoDisponibilidad.ModalidadValida(modalidad)) return BadRequest();
        var ahora = DateTime.UtcNow;
        await context.AvisosDisponibilidad
            .Where(a => a.UsuarioId == usuarioId && a.LibroId == libroId && a.Modalidad == modalidad
                && a.NotificadoUtc != null && a.LeidoUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.LeidoUtc, ahora), ct);
        return RedirectToAction(nameof(Index), new { seccion = PerfilSeccion.Avisos });
    }
}
