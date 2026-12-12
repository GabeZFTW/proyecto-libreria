using ProyectoLibreria.Services;

namespace ProyectoLibreria.Models.ViewModels;

public sealed class AsistenteViewModel
{
    public int? CategoriaId { get; set; }
    public string Tipo { get; set; } = "alquiler";
    public string? Presupuesto { get; set; }
    public int? LibroReferenciaId { get; set; }
    public string? Interes { get; set; }
    public bool ResultadosSolicitados { get; set; }
    public List<CategoriaPublicaDto> Categorias { get; set; } = new();
    public List<LibroPublicoDto> Recomendaciones { get; set; } = new();
    public List<ProyectoLibreria.Models.Libro> LibrosParaElegir { get; set; } = new();
    public int[] CategoriasPreferidas { get; set; } = [];
    public int[] ObrasFavoritas { get; set; } = [];
    public bool AnalizarHistorial { get; set; }
    public bool SesionIniciada { get; set; }
    public List<RecomendacionLector> RecomendacionesPersonales { get; set; } = new();
}
