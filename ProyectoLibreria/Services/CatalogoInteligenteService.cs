using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Data;
using ProyectoLibreria.Models;

namespace ProyectoLibreria.Services;

// Únicamente consulta información pública. No accede a usuarios, ventas ni recibos.
public sealed class CatalogoInteligenteService
{
    private readonly AplicationDbContext _db;
    private readonly IConfiguration _config;

    public CatalogoInteligenteService(AplicationDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<List<CategoriaPublicaDto>> CategoriasAsync(CancellationToken ct = default) =>
        await _db.Categorias.AsNoTracking().OrderBy(c => c.Nombre)
            .Select(c => new CategoriaPublicaDto(c.Id, c.Nombre)).ToListAsync(ct);

    public async Task<List<LibroPublicoDto>> BuscarAsync(
        int? categoriaId, string? texto, string? tipo, decimal? presupuesto,
        bool disponibles, int limite, CancellationToken ct = default, string? categoriaNombre = null,
        bool soloTitulo = false, int? excluirLibroId = null)
    {
        // Los límites evitan consultas excesivas enviadas desde el chatbot.
        limite = Math.Clamp(limite, 1, 10);
        tipo = NormalizarTipo(tipo);
        var consulta = _db.Libros.AsNoTracking().AsQueryable();
        if (excluirLibroId.HasValue) consulta = consulta.Where(l => l.Id != excluirLibroId.Value);
        if (disponibles) consulta = consulta.Where(l => l.Stock > 0);
        if (categoriaId.HasValue && categoriaId.Value > 0)
            consulta = consulta.Where(l => l.CategoriaId == categoriaId.Value);
        else if (!string.IsNullOrWhiteSpace(categoriaNombre))
        {
            // Permite a Watson trabajar con «Terror», «Fantasía», etc. sin conocer IDs.
            var nombre = categoriaNombre.Trim();
            if (nombre.Length > 60) nombre = nombre[..60];
            consulta = consulta.Where(l => l.Categoria != null && l.Categoria.Nombre.Contains(nombre));
        }

        texto = texto?.Trim();
        if (!string.IsNullOrEmpty(texto))
        {
            var maximo = soloTitulo ? 150 : 100;
            texto = texto.Length > maximo ? texto[..maximo] : texto;
            var termino = texto;
            consulta = soloTitulo
                ? consulta.Where(l => l.Titulo.Contains(termino))
                : consulta.Where(l => l.Titulo.Contains(termino) || l.Autor.Contains(termino) ||
                    (l.Descripcion != null && l.Descripcion.Contains(termino)));
        }

        if (presupuesto.HasValue)
        {
            // Un presupuesto negativo no debe producir resultados engañosos.
            if (presupuesto.Value < 0) return new List<LibroPublicoDto>();
            consulta = tipo == "alquiler"
                ? consulta.Where(l => l.PrecioRenta <= presupuesto.Value)
                : consulta.Where(l => l.PrecioCompra <= presupuesto.Value);
        }

        consulta = soloTitulo
            ? consulta.OrderByDescending(l => l.Titulo == texto).ThenBy(l => l.Titulo).ThenBy(l => l.Id)
            : tipo == "alquiler"
            ? consulta.OrderBy(l => l.PrecioRenta).ThenBy(l => l.Titulo).ThenBy(l => l.Id)
            : consulta.OrderBy(l => l.PrecioCompra).ThenBy(l => l.Titulo).ThenBy(l => l.Id);

        var resultado = await consulta
            .Select(l => new
            {
                l.Id, l.Titulo, l.Autor, l.Descripcion, l.PrecioCompra,
                l.PrecioRenta, l.Stock, Categoria = l.Categoria != null ? l.Categoria.Nombre : null
            })
            .Take(limite).ToListAsync(ct);

        var baseUrl = _config["WatsonAssistant:PublicBaseUrl"]?.TrimEnd('/');
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var url) || url.Scheme != Uri.UriSchemeHttps)
            baseUrl = null;

        return resultado.Select(l => new LibroPublicoDto(
            l.Id, l.Titulo, l.Autor, l.Categoria ?? "Sin categoría",
            l.PrecioCompra, l.PrecioRenta, l.Stock,
            l.Stock > 0,
            string.IsNullOrWhiteSpace(l.Descripcion) ? "" :
                l.Descripcion.Length > 280 ? l.Descripcion[..280] + "…" : l.Descripcion,
            $"{baseUrl}/Libros/Detalles/{l.Id}"
        )).ToList();
    }

    public static string NormalizarTipo(string? tipo) =>
        string.Equals(tipo, "compra", StringComparison.OrdinalIgnoreCase) ? "compra" : "alquiler";

    public static string CrearResumen(IEnumerable<LibroPublicoDto> libros, string tipo)
    {
        var seleccion = libros.ToList();
        if (seleccion.Count == 0)
            return "No encontré libros que cumplan esos filtros en el catálogo actual. " +
                   "Prueba otra categoría, aumenta tu presupuesto o cambia entre compra y alquiler.";

        var alquiler = NormalizarTipo(tipo) == "alquiler";
        var lineas = seleccion.Select(l =>
            $"• {l.Titulo} — {l.Autor} ({l.Categoria}). " +
            $"{(alquiler ? "Alquiler" : "Compra")}: S/ {(alquiler ? l.PrecioAlquiler : l.PrecioCompra):0.00}. " +
            $"Disponibles: {l.Stock}. Ver: {l.Enlace}");
        return $"Encontré {seleccion.Count} opción(es) del catálogo actual:\n" + string.Join("\n", lineas);
    }
}

public sealed record CategoriaPublicaDto(int Id, string Nombre);

public sealed record LibroPublicoDto(
    int Id, string Titulo, string Autor, string Categoria,
    decimal PrecioCompra, decimal PrecioAlquiler, int Stock, bool Disponible,
    string Descripcion, string Enlace);
