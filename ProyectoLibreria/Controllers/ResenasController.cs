using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;
using ProyectoLibreria.Services;

namespace ProyectoLibreria.Controllers;

[Authorize]
public sealed class ResenasController(AplicationDbContext context) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Guardar(int libroId, int calificacion, string? comentario, bool editar,
        CancellationToken ct)
    {
        if (!User.UsuarioActual(out var usuarioId)) return Challenge();
        comentario = comentario?.Trim();
        if (!ModelState.IsValid || calificacion is < 1 or > 5 || string.IsNullOrEmpty(comentario) || comentario.Length > 1000)
        {
            TempData["ResenaError"] = "Selecciona de 1 a 5 estrellas y escribe un comentario de hasta 1000 caracteres.";
            return VolverALibro(libroId);
        }

        var ahora = DateTime.UtcNow;
        if (editar)
        {
            var actualizadas = await context.Resenas.Where(r => r.LibroId == libroId && r.UsuarioId == usuarioId)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.Calificacion, calificacion)
                    .SetProperty(r => r.Comentario, comentario).SetProperty(r => r.ActualizadaUtc, ahora), ct);
            if (actualizadas == 0) return NotFound();
        }
        else
        {
            if (!await context.Libros.AnyAsync(l => l.Id == libroId, ct)) return NotFound();
            context.Resenas.Add(new Resena
            {
                UsuarioId = usuarioId, LibroId = libroId, Calificacion = calificacion,
                Comentario = comentario, ActualizadaUtc = ahora
            });
            try { await context.SaveChangesAsync(ct); }
            catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 })
            {
                TempData["ResenaError"] = "Ya publicaste una reseña de este libro. Puedes editarla.";
            }
        }
        return VolverALibro(libroId);
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int libroId, CancellationToken ct)
    {
        if (!User.UsuarioActual(out var usuarioId)) return Challenge();
        await context.Resenas.Where(r => r.LibroId == libroId && r.UsuarioId == usuarioId)
            .ExecuteDeleteAsync(ct);
        return VolverALibro(libroId);
    }

    private IActionResult VolverALibro(int libroId) =>
        RedirectToAction("Detalles", "Libros", new { id = libroId }, "resenas");
}
