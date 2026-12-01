using Microsoft.AspNetCore.Mvc;
using ProyectoLibreria.Models.ViewModels;
using ProyectoLibreria.Services;

namespace ProyectoLibreria.Controllers;

// Recomendaciones guiadas disponibles incluso antes de activar IBM Watson.
public sealed class AsistenteController : Controller
{
    private readonly CatalogoInteligenteService _catalogo;
    public AsistenteController(CatalogoInteligenteService catalogo) => _catalogo = catalogo;

    [HttpGet]
    public IActionResult Ayuda() => View();

    [HttpGet]
    public async Task<IActionResult> Index(
        int? categoriaId, string? tipo = "alquiler", decimal? presupuesto = null,
        string? interes = null, bool buscar = false, CancellationToken ct = default)
    {
        var model = new AsistenteViewModel
        {
            CategoriaId = categoriaId,
            Tipo = CatalogoInteligenteService.NormalizarTipo(tipo),
            Presupuesto = presupuesto,
            Interes = interes?.Trim(),
            ResultadosSolicitados = buscar,
            Categorias = await _catalogo.CategoriasAsync(ct)
        };

        if (presupuesto.HasValue && presupuesto.Value < 0)
            ModelState.AddModelError(nameof(presupuesto), "El presupuesto debe ser cero o mayor.");
        if (!string.IsNullOrEmpty(interes) && interes.Length > 100)
            ModelState.AddModelError(nameof(interes), "El texto debe tener máximo 100 caracteres.");
        if (buscar && ModelState.IsValid)
            model.Recomendaciones = await _catalogo.BuscarAsync(
                model.CategoriaId, model.Interes, model.Tipo, model.Presupuesto, true, 5, ct);

        return View(model);
    }
}
