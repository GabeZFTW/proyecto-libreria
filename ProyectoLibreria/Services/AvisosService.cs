using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;

namespace ProyectoLibreria.Services;

public sealed class AvisosService(AplicationDbContext context)
{
    // Compartir el bloqueo entre altas, reposiciones y devoluciones evita perder
    // avisos si una suscripción y el cambio de disponibilidad llegan juntos.
    public async Task<Libro?> BloquearLibroAsync(int libroId, CancellationToken ct = default)
    {
        var libros = await context.Libros
            .FromSqlInterpolated($"SELECT * FROM Libros WHERE Id = {libroId} FOR UPDATE")
            .ToListAsync(ct);
        return libros.SingleOrDefault();
    }

    // Se ejecuta en la misma transacción que repone el libro. El aviso recibido
    // vive en la propia fila de la suscripción y se entrega una sola vez.
    public Task NotificarAsync(int libroId, CancellationToken ct = default)
    {
        var ahora = DateTime.UtcNow;
        return context.AvisosDisponibilidad
            .Where(a => a.LibroId == libroId && a.NotificadoUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.NotificadoUtc, ahora), ct);
    }

    public Task<int> ContarSinLeerAsync(int usuarioId, CancellationToken ct) =>
        context.AvisosDisponibilidad.CountAsync(
            a => a.UsuarioId == usuarioId && a.NotificadoUtc != null && a.LeidoUtc == null, ct);
}
