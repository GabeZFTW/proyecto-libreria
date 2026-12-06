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
}
