using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;

namespace ProyectoLibreria.Services;

public sealed class CuestionarioAsistenteRequest
{
    public string? EstadoAnimo { get; set; }
    public string? Ritmo { get; set; }
    public string? Extension { get; set; }
    public string? Modalidad { get; set; } = "alquiler";
    public decimal? Presupuesto { get; set; }
    public int? CategoriaId { get; set; }
}

public sealed record RecomendacionGuiadaDto(
    int Id,
    string Titulo,
    string Autor,
    string Categoria,
    string ImagenUrl,
    decimal PrecioCompra,
    decimal PrecioAlquiler,
    decimal AhorroAlquiler,
    int Stock,
    int AfinidadPorcentaje,
    string Motivo,
    string EstadoAnimoEtiqueta,
    string RitmoEtiqueta,
    string ExtensionEtiqueta,
    int HorasLectura,
    double? PromedioEstrellas,
    int TotalResenas,
    string UrlDetalles);

public sealed record RespuestaCuestionarioDto(
    string ResumenBusqueda,
    bool UsoAlternativa,
    List<RecomendacionGuiadaDto> Recomendaciones);

public sealed record CitaACiegasDto(
    int LibroId,
    string Categoria,
    string EstadoAnimoEtiqueta,
    string RitmoEtiqueta,
    string ExtensionEtiqueta,
    int HorasLectura,
    double? PromedioEstrellas,
    int TotalResenas,
    string[] Pistas,
    decimal PrecioCompra,
    decimal PrecioAlquiler,
    decimal AhorroAlquiler,
    string Titulo,
    string Autor,
    string ImagenUrl,
    string SinopsisCorta,
    int Stock,
    string UrlDetalles);

public sealed record ResumenAsistenteUsuarioDto(
    bool Autenticado,
    string? Nombre,
    int AlquileresPendientes,
    int AvisosSinLeer,
    bool TienePreferencias);

public sealed class AsistenteGuiadoService(AplicationDbContext db, AvisosService avisos)
{
    public async Task<ResumenAsistenteUsuarioDto> ObtenerResumenUsuarioAsync(int? usuarioId, CancellationToken ct = default)
    {
        if (usuarioId is null)
            return new ResumenAsistenteUsuarioDto(false, null, 0, 0, false);

        var nombre = await db.Usuarios.AsNoTracking()
            .Where(u => u.Id == usuarioId.Value)
            .Select(u => u.Nombre)
            .SingleOrDefaultAsync(ct);

        var alquileresPendientes = await db.Transacciones.AsNoTracking()
            .CountAsync(t => t.UsuarioId == usuarioId.Value && t.TipoOperacion == "Renta" && t.EstadoDevolucion == "Pendiente", ct);

        var avisosSinLeer = await avisos.ContarSinLeerAsync(usuarioId.Value, ct);
        var tienePrefs = await db.PreferenciasLectura.AsNoTracking().AnyAsync(p => p.UsuarioId == usuarioId.Value, ct);

        return new ResumenAsistenteUsuarioDto(true, nombre, alquileresPendientes, avisosSinLeer, tienePrefs);
    }

    public async Task<RespuestaCuestionarioDto> RecomendarPorCuestionarioAsync(
        CuestionarioAsistenteRequest req, int? usuarioId, CancellationToken ct = default)
    {
        var animo = NormalizarValor(req.EstadoAnimo, ["aventura", "suspenso", "reflexion", "emocional", "aprender"]);
        var ritmo = NormalizarValor(req.Ritmo, ["agil", "equilibrado", "inmersivo"]);
        var extension = NormalizarValor(req.Extension, ["corta", "media", "larga"]);
        var esAlquiler = !string.Equals(req.Modalidad, "compra", StringComparison.OrdinalIgnoreCase);
        var presupuesto = req.Presupuesto is > 0 ? req.Presupuesto : null;

        var libros = await db.Libros.AsNoTracking()
            .Include(l => l.Categoria)
            .Where(l => l.Stock > 0)
            .OrderBy(l => l.Id)
            .ToListAsync(ct);

        var perfiles = await db.PerfilLecturaLibros.AsNoTracking().ToDictionaryAsync(p => p.LibroId, ct);
        var resenasMap = await db.Resenas.AsNoTracking()
            .GroupBy(r => r.LibroId)
            .Select(g => new { LibroId = g.Key, Promedio = g.Average(x => x.Calificacion), Total = g.Count() })
            .ToDictionaryAsync(x => x.LibroId, ct);

        HashSet<int> yaAdquiridos = [];
        HashSet<int> categoriasPreferidas = [];
        if (usuarioId.HasValue)
        {
            var prefs = await db.PreferenciasLectura.AsNoTracking()
                .SingleOrDefaultAsync(p => p.UsuarioId == usuarioId.Value, ct);
            if (prefs is not null)
                categoriasPreferidas = RecomendacionesLectorService.ParseIds(prefs.CategoriaIds).ToHashSet();

            var hist = await db.Transacciones.AsNoTracking()
                .Where(t => t.UsuarioId == usuarioId.Value)
                .Select(t => t.LibroId)
                .ToListAsync(ct);
            yaAdquiridos = hist.ToHashSet();
        }

        List<(Libro Libro, PerfilLecturaLibro Perfil, int Score, int MaxScore, List<string> Motivos)> Evaluar(bool aplicarPresupuestoEstricto)
        {
            var lista = new List<(Libro, PerfilLecturaLibro, int, int, List<string>)>();
            foreach (var libro in libros)
            {
                if (req.CategoriaId is > 0 && libro.CategoriaId != req.CategoriaId.Value) continue;
                var precio = esAlquiler ? libro.PrecioRenta : libro.PrecioCompra;
                if (aplicarPresupuestoEstricto && presupuesto.HasValue && precio > presupuesto.Value) continue;

                var perfil = perfiles.TryGetValue(libro.Id, out var p) ? p : InferirPerfilPorDefecto(libro);
                var score = 15; // base de disponibilidad real
                var maxScore = 15;
                var motivos = new List<string>();

                if (animo is not null)
                {
                    maxScore += 40;
                    if (string.Equals(perfil.EstadoAnimo, animo, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 40;
                        motivos.Add($"encaja con tu ánimo de {EtiquetaAnimo(animo).ToLowerInvariant()}");
                    }
                }
                if (ritmo is not null)
                {
                    maxScore += 20;
                    if (string.Equals(perfil.Ritmo, ritmo, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 20;
                        motivos.Add($"tiene ritmo {EtiquetaRitmo(ritmo).ToLowerInvariant()}");
                    }
                }
                if (extension is not null)
                {
                    maxScore += 15;
                    if (string.Equals(perfil.Extension, extension, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 15;
                        motivos.Add($"su extensión es {EtiquetaExtension(extension).ToLowerInvariant()}");
                    }
                }
                if (presupuesto.HasValue && precio <= presupuesto.Value)
                {
                    score += 10;
                    maxScore += 10;
                    motivos.Add($"entra en tu presupuesto de S/ {presupuesto.Value:F2}");
                }
                else if (presupuesto.HasValue)
                {
                    maxScore += 10;
                }

                if (libro.CategoriaId.HasValue && categoriasPreferidas.Contains(libro.CategoriaId.Value))
                {
                    score += 10;
                    motivos.Add($"coincide con tu gusto por {libro.Categoria?.Nombre}");
                }
                if (resenasMap.TryGetValue(libro.Id, out var rInfo) && rInfo.Promedio >= 4.0)
                {
                    score += 6;
                    motivos.Add($"tiene {rInfo.Promedio:F1}★ en reseñas");
                }
                if (yaAdquiridos.Contains(libro.Id))
                {
                    score -= 25; // prioriza descubrir libros nuevos
                }

                lista.Add((libro, perfil, Math.Max(5, score), maxScore, motivos));
            }
            return lista;
        }

        var evaluados = Evaluar(aplicarPresupuestoEstricto: true);
        var usoAlternativa = false;
        if (evaluados.Count == 0 && presupuesto.HasValue)
        {
            evaluados = Evaluar(aplicarPresupuestoEstricto: false);
            usoAlternativa = true;
        }

        var top = evaluados
            .OrderByDescending(x => x.Score)
            .ThenBy(x => esAlquiler ? x.Libro.PrecioRenta : x.Libro.PrecioCompra)
            .ThenBy(x => x.Libro.Titulo)
            .Take(3)
            .Select(x =>
            {
                var pct = (int)Math.Clamp(Math.Round((x.Score * 100.0) / Math.Max(1, x.MaxScore)), 62, 99);
                resenasMap.TryGetValue(x.Libro.Id, out var rInfo);
                var motivo = x.Motivos.Count > 0
                    ? "Recomendado porque " + string.Join(", ", x.Motivos.Distinct().Take(2)) + "."
                    : $"Disponible ahora en {x.Libro.Categoria?.Nombre ?? "el catálogo"} con stock inmediato.";
                var ahorro = Math.Max(0, x.Libro.PrecioCompra - x.Libro.PrecioRenta);
                return new RecomendacionGuiadaDto(
                    x.Libro.Id,
                    x.Libro.Titulo,
                    x.Libro.Autor,
                    x.Libro.Categoria?.Nombre ?? "General",
                    string.IsNullOrWhiteSpace(x.Libro.ImagenUrl) ? "/image/1984.jpg" : x.Libro.ImagenUrl,
                    x.Libro.PrecioCompra,
                    x.Libro.PrecioRenta,
                    ahorro,
                    x.Libro.Stock,
                    pct,
                    motivo,
                    EtiquetaAnimo(x.Perfil.EstadoAnimo),
                    EtiquetaRitmo(x.Perfil.Ritmo),
                    EtiquetaExtension(x.Perfil.Extension),
                    Math.Max(1, (int)Math.Round(x.Perfil.PaginasAprox / 55.0)),
                    rInfo is not null ? Math.Round(rInfo.Promedio, 1) : null,
                    rInfo?.Total ?? 0,
                    $"/Libros/Detalles/{x.Libro.Id}");
            })
            .ToList();

        var partesResumen = new List<string> { esAlquiler ? "Alquiler (30 días)" : "Compra" };
        if (animo is not null) partesResumen.Add(EtiquetaAnimo(animo));
        if (ritmo is not null) partesResumen.Add("Ritmo " + EtiquetaRitmo(ritmo).ToLowerInvariant());
        if (extension is not null) partesResumen.Add("Extensión " + EtiquetaExtension(extension).ToLowerInvariant());
        if (presupuesto.HasValue) partesResumen.Add($"Hasta S/ {presupuesto.Value:F2}");

        var resumen = usoAlternativa
            ? $"No hubo coincidencias exactas dentro de S/ {presupuesto:F2}, pero aquí tienes las mejores alternativas cercanas ({string.Join(" · ", partesResumen)})."
            : $"Encontré {top.Count} libro(s) ideales para ti ({string.Join(" · ", partesResumen)}).";

        return new RespuestaCuestionarioDto(resumen, usoAlternativa, top);
    }

    public async Task<CitaACiegasDto?> GenerarCitaACiegasAsync(
        string? estadoAnimo, int? excluirLibroId, int? usuarioId, CancellationToken ct = default)
    {
        var animo = NormalizarValor(estadoAnimo, ["aventura", "suspenso", "reflexion", "emocional", "aprender"]);
        var libros = await db.Libros.AsNoTracking()
            .Include(l => l.Categoria)
            .Where(l => l.Stock > 0)
            .ToListAsync(ct);

        if (libros.Count == 0) return null;

        var perfiles = await db.PerfilLecturaLibros.AsNoTracking().ToDictionaryAsync(p => p.LibroId, ct);
        HashSet<int> yaAdquiridos = [];
        if (usuarioId.HasValue)
        {
            var hist = await db.Transacciones.AsNoTracking()
                .Where(t => t.UsuarioId == usuarioId.Value)
                .Select(t => t.LibroId)
                .ToListAsync(ct);
            yaAdquiridos = hist.ToHashSet();
        }

        var candidatos = libros.Where(l => l.Id != excluirLibroId).ToList();
        if (candidatos.Count == 0) candidatos = libros;

        if (animo is not null)
        {
            var porAnimo = candidatos.Where(l =>
            {
                var p = perfiles.TryGetValue(l.Id, out var found) ? found : InferirPerfilPorDefecto(l);
                return string.Equals(p.EstadoAnimo, animo, StringComparison.OrdinalIgnoreCase);
            }).ToList();
            if (porAnimo.Count > 0) candidatos = porAnimo;
        }

        var nuevos = candidatos.Where(l => !yaAdquiridos.Contains(l.Id)).ToList();
        if (nuevos.Count > 0) candidatos = nuevos;

        var elegido = candidatos[Random.Shared.Next(candidatos.Count)];
        var perfil = perfiles.TryGetValue(elegido.Id, out var pf) ? pf : InferirPerfilPorDefecto(elegido);

        var resenas = await db.Resenas.AsNoTracking()
            .Where(r => r.LibroId == elegido.Id)
            .Select(r => r.Calificacion)
            .ToListAsync(ct);

        double? promedio = resenas.Count > 0 ? Math.Round(resenas.Average(), 1) : null;
        var sinopsis = string.IsNullOrWhiteSpace(elegido.Descripcion)
            ? "Descubre su sinopsis completa en la ficha del libro."
            : elegido.Descripcion.Length > 210 ? elegido.Descripcion[..210].TrimEnd() + "…" : elegido.Descripcion;

        return new CitaACiegasDto(
            elegido.Id,
            elegido.Categoria?.Nombre ?? "Lectura",
            EtiquetaAnimo(perfil.EstadoAnimo),
            EtiquetaRitmo(perfil.Ritmo),
            EtiquetaExtension(perfil.Extension),
            Math.Max(1, (int)Math.Round(perfil.PaginasAprox / 55.0)),
            promedio,
            resenas.Count,
            [perfil.Pista1, perfil.Pista2, perfil.Pista3],
            elegido.PrecioCompra,
            elegido.PrecioRenta,
            Math.Max(0, elegido.PrecioCompra - elegido.PrecioRenta),
            elegido.Titulo,
            elegido.Autor,
            string.IsNullOrWhiteSpace(elegido.ImagenUrl) ? "/image/1984.jpg" : elegido.ImagenUrl,
            sinopsis,
            elegido.Stock,
            $"/Libros/Detalles/{elegido.Id}");
    }

    private static string? NormalizarValor(string? valor, string[] permitidos)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        var limpio = valor.Trim().ToLowerInvariant();
        return permitidos.Contains(limpio) ? limpio : null;
    }

    private static PerfilLecturaLibro InferirPerfilPorDefecto(Libro libro)
    {
        var cat = libro.Categoria?.Nombre?.ToLowerInvariant() ?? "";
        var animo = cat switch
        {
            var c when c.Contains("terror") || c.Contains("misterio") || c.Contains("distop") => "suspenso",
            var c when c.Contains("romance") => "emocional",
            var c when c.Contains("comput") || c.Contains("econom") || c.Contains("medicina") || c.Contains("arte") => "aprender",
            var c when c.Contains("classic") || c.Contains("lenguaje") => "reflexion",
            _ => "aventura"
        };
        return new PerfilLecturaLibro
        {
            LibroId = libro.Id,
            EstadoAnimo = animo,
            Ritmo = "equilibrado",
            Extension = "media",
            PaginasAprox = 260,
            Pista1 = $"Obra destacada dentro del género {libro.Categoria?.Nombre ?? "literario"}.",
            Pista2 = "Disponible ahora mismo para compra o alquiler por 30 días.",
            Pista3 = "Ideal si quieres descubrir una nueva lectura del catálogo actual."
        };
    }

    public static string EtiquetaAnimo(string codigo) => codigo.ToLowerInvariant() switch
    {
        "aventura" => "Aventura y fantasía",
        "suspenso" => "Suspenso y terror",
        "reflexion" => "Reflexión y clásicos",
        "emocional" => "Emoción y romance",
        "aprender" => "Aprender y crecer",
        _ => "Lectura variada"
    };

    public static string EtiquetaRitmo(string codigo) => codigo.ToLowerInvariant() switch
    {
        "agil" => "Ágil",
        "inmersivo" => "Inmersivo",
        _ => "Equilibrado"
    };

    public static string EtiquetaExtension(string codigo) => codigo.ToLowerInvariant() switch
    {
        "corta" => "Corta",
        "larga" => "Larga",
        _ => "Media"
    };
}
