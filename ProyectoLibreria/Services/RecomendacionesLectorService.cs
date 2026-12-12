using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;

namespace ProyectoLibreria.Services;

public sealed record RecomendacionLector(Libro Libro, string Motivo, int Afinidad);

// Recomendador de contenido basado en señales del catálogo, no un modelo generativo.
// No comparte con IBM ni otros servicios externos las compras o preferencias del usuario.
public sealed class RecomendacionesLectorService(AplicationDbContext db)
{
    public static int[] ParseIds(string? texto) =>
        (texto ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => int.TryParse(x, out var id) ? id : 0)
            .Where(id => id > 0).Distinct().Take(30).ToArray();

    public async Task<PreferenciaLectura?> ObtenerAsync(int usuarioId, CancellationToken ct = default) =>
        await db.PreferenciasLectura.AsNoTracking().SingleOrDefaultAsync(x => x.UsuarioId == usuarioId, ct);

    public async Task<List<RecomendacionLector>> RecomendarAsync(int usuarioId, int maximo = 6, CancellationToken ct = default)
    {
        maximo = Math.Clamp(maximo, 1, 12);
        var prefs = await ObtenerAsync(usuarioId, ct);
        if (prefs is null) return [];

        var categoriasElegidas = ParseIds(prefs.CategoriaIds).ToHashSet();
        var librosElegidos = ParseIds(prefs.LibroIds).ToHashSet();
        var catalogo = await db.Libros.AsNoTracking().Include(x => x.Categoria)
            .Where(x => x.Stock > 0).OrderBy(x => x.Id).Take(1500).ToListAsync(ct);
        var seleccion = catalogo.Where(l => librosElegidos.Contains(l.Id)).ToList();
        // Las obras seleccionadas pueden estar agotadas. Consultamos sus datos solo para conocer gustos.
        if (seleccion.Count != librosElegidos.Count)
        {
            var faltantes = librosElegidos.Except(seleccion.Select(x => x.Id)).ToArray();
            seleccion.AddRange(await db.Libros.AsNoTracking().Where(l => Enumerable.Contains(faltantes, l.Id)).ToListAsync(ct));
        }
        var autoresFavoritos = seleccion.Select(x => x.Autor).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var categoriasObras = seleccion.Where(x => x.CategoriaId.HasValue)
            .Select(x => x.CategoriaId!.Value).ToHashSet();

        var deseados = await db.Deseos.AsNoTracking()
            .Where(d => d.UsuarioId == usuarioId).Select(d => d.LibroId).ToListAsync(ct);
        var categoriasDeseadas = catalogo.Where(l => deseados.Contains(l.Id) && l.CategoriaId.HasValue)
            .Select(l => l.CategoriaId!.Value).ToHashSet();

        var historial = prefs.AnalizarHistorial
            ? await db.Transacciones.AsNoTracking().Where(t => t.UsuarioId == usuarioId)
                .Select(t => new { t.LibroId, t.TipoOperacion }).ToListAsync(ct)
            : null;
        var yaLeidos = historial?.Select(t => t.LibroId).ToHashSet() ?? [];
        var frecuenciaCategorias = new Dictionary<int, int>();
        var autoresHistoricos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (historial is not null && historial.Count > 0)
        {
            var ids = historial.Select(t => t.LibroId).Distinct().ToArray();
            var anteriores = await db.Libros.AsNoTracking().Where(l => Enumerable.Contains(ids, l.Id))
                .Select(l => new { l.Id, l.Autor, l.CategoriaId }).ToListAsync(ct);
            var mapa = anteriores.ToDictionary(x => x.Id);
            foreach (var compra in historial)
            {
                if (!mapa.TryGetValue(compra.LibroId, out var libro)) continue;
                autoresHistoricos.Add(libro.Autor);
                if (!libro.CategoriaId.HasValue) continue;
                var valor = compra.TipoOperacion == "Compra" ? 4 : 2;
                frecuenciaCategorias[libro.CategoriaId.Value] =
                    Math.Min(30, frecuenciaCategorias.GetValueOrDefault(libro.CategoriaId.Value) + valor);
            }
        }

        var tieneSenales = categoriasElegidas.Count > 0 || librosElegidos.Count > 0 ||
                           deseados.Count > 0 || historial is { Count: > 0 };
        if (!tieneSenales) return [];

        var recomendaciones = new List<RecomendacionLector>();
        foreach (var libro in catalogo)
        {
            // Descubrir nuevos libros: no repetir los títulos ya escogidos, comprados o guardados.
            if (librosElegidos.Contains(libro.Id) || yaLeidos.Contains(libro.Id) || deseados.Contains(libro.Id)) continue;
            var puntos = 0;
            var motivos = new List<string>();
            if (libro.CategoriaId is int categoria)
            {
                if (categoriasElegidas.Contains(categoria))
                {
                    puntos += 20;
                    motivos.Add($"elegiste {libro.Categoria?.Nombre ?? "este género"}");
                }
                if (categoriasObras.Contains(categoria))
                {
                    puntos += 12;
                    motivos.Add("se relaciona con tus obras favoritas");
                }
                if (categoriasDeseadas.Contains(categoria))
                {
                    puntos += 6;
                    motivos.Add("se parece a libros de tu lista de deseos");
                }
                var interesCompras = frecuenciaCategorias.GetValueOrDefault(categoria);
                if (interesCompras > 0)
                {
                    puntos += interesCompras;
                    motivos.Add("has elegido este género anteriormente");
                }
            }
            if (autoresFavoritos.Contains(libro.Autor))
            {
                puntos += 15;
                motivos.Add("te gusta este autor");
            }
            else if (autoresHistoricos.Contains(libro.Autor))
            {
                puntos += 8;
                motivos.Add("has leído obras de este autor");
            }
            if (puntos <= 0) continue;
            var razon = "Te lo sugerimos porque " + string.Join(" y ", motivos.Distinct().Take(2)) + ".";
            recomendaciones.Add(new RecomendacionLector(libro, razon, puntos));
        }
        return recomendaciones.OrderByDescending(r => r.Afinidad)
            .ThenBy(r => r.Libro.Titulo).Take(maximo).ToList();
    }

    public async Task GuardarAsync(int usuarioId, IEnumerable<int> categorias, IEnumerable<int> libros,
        bool analizarHistorial, CancellationToken ct = default)
    {
        var categoriaIds = categorias.Where(i => i > 0).Distinct().Take(10).ToArray();
        var libroIds = libros.Where(i => i > 0).Distinct().Take(15).ToArray();
        var validas = await db.Categorias.AsNoTracking().Where(c => Enumerable.Contains(categoriaIds, c.Id))
            .Select(c => c.Id).ToListAsync(ct);
        var existentes = await db.Libros.AsNoTracking().Where(l => Enumerable.Contains(libroIds, l.Id))
            .Select(l => l.Id).ToListAsync(ct);
        var prefs = await db.PreferenciasLectura.SingleOrDefaultAsync(p => p.UsuarioId == usuarioId, ct);
        if (prefs is null)
        {
            prefs = new PreferenciaLectura { UsuarioId = usuarioId };
            db.PreferenciasLectura.Add(prefs);
        }
        prefs.CategoriaIds = string.Join(',', validas.Order());
        prefs.LibroIds = string.Join(',', existentes.Order());
        prefs.AnalizarHistorial = analizarHistorial;
        prefs.ActualizadaUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }
}
