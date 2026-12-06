using System.Globalization;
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
            Categorias = await _catalogo.CategoriasAsync(ct)
        };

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
            model.Recomendaciones = await _catalogo.BuscarAsync(
                model.CategoriaId, model.Interes, model.Tipo, limitePresupuesto, true, 5, ct,
                excluirLibroId: model.LibroReferenciaId);

        return View(model);
    }
}
