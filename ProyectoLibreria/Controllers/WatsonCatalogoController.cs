using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ProyectoLibreria.Services;

namespace ProyectoLibreria.Controllers;

// API de solo lectura para las acciones de IBM watsonx Assistant.
// Su token es un secreto del SERVIDOR, nunca se envía al navegador.
[ApiController]
[Route("api/watson/catalogo")]
[EnableRateLimiting("watson-catalogo")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class WatsonCatalogoController : ControllerBase
{
    private readonly CatalogoInteligenteService _catalogo;
    private readonly IConfiguration _config;

    public WatsonCatalogoController(CatalogoInteligenteService catalogo, IConfiguration config)
    {
        _catalogo = catalogo;
        _config = config;
    }

    private bool TokenValido()
    {
        string? esperado = _config["WatsonAssistant:CatalogApiToken"];
        if (string.IsNullOrWhiteSpace(esperado) || esperado.Length < 32 ||
            !Request.Headers.TryGetValue("X-Libreria-Token", out var recibido))
            return false;

        var esperadoBytes = Encoding.UTF8.GetBytes(esperado);
        var recibidoBytes = Encoding.UTF8.GetBytes(recibido.ToString());
        return esperadoBytes.Length == recibidoBytes.Length &&
            CryptographicOperations.FixedTimeEquals(esperadoBytes, recibidoBytes);
    }

    [HttpGet("categorias")]
    public async Task<IActionResult> Categorias(CancellationToken ct)
    {
        if (!TokenValido()) return Unauthorized(new { mensaje = "Token de extensión inválido." });
        var datos = await _catalogo.CategoriasAsync(ct);
        return Ok(new { cantidad = datos.Count, categorias = datos,
            mensaje = "Categorías disponibles: " + string.Join(", ", datos.Select(c => $"{c.Nombre} (ID {c.Id})")) });
    }

    [HttpGet("libros")]
    public async Task<IActionResult> Libros(
        [FromQuery] int? categoriaId, [FromQuery] string? categoria, [FromQuery] string? texto,
        [FromQuery] string? tipo = "compra", [FromQuery] decimal? presupuesto = null,
        [FromQuery] bool disponibles = false, [FromQuery] int limite = 5,
        CancellationToken ct = default)
    {
        if (!TokenValido()) return Unauthorized(new { mensaje = "Token de extensión inválido." });
        var datos = await _catalogo.BuscarAsync(categoriaId, texto, tipo, presupuesto, disponibles, limite, ct, categoria);
        return Ok(new { cantidad = datos.Count, libros = datos,
            mensaje = CatalogoInteligenteService.CrearResumen(datos, tipo ?? "compra") });
    }

    [HttpGet("recomendar")]
    public async Task<IActionResult> Recomendar(
        [FromQuery] int? categoriaId, [FromQuery] string? categoria, [FromQuery] string? interes,
        [FromQuery] string? tipo = "alquiler", [FromQuery] decimal? presupuesto = null,
        [FromQuery] int limite = 3, CancellationToken ct = default)
    {
        if (!TokenValido()) return Unauthorized(new { mensaje = "Token de extensión inválido." });
        var datos = await _catalogo.BuscarAsync(categoriaId, interes, tipo, presupuesto, true, limite, ct, categoria);
        return Ok(new { cantidad = datos.Count, recomendaciones = datos,
            mensaje = CatalogoInteligenteService.CrearResumen(datos, tipo ?? "alquiler") });
    }

    [HttpGet("disponibilidad")]
    public async Task<IActionResult> Disponibilidad([FromQuery] string? titulo, CancellationToken ct)
    {
        if (!TokenValido()) return Unauthorized(new { mensaje = "Token de extensión inválido." });
        titulo = titulo?.Trim();
        if (string.IsNullOrEmpty(titulo) || titulo.Length > 150)
            return BadRequest(new { mensaje = "Indica un título de hasta 150 caracteres." });

        var libros = await _catalogo.BuscarAsync(null, titulo, "compra", null, false, 5, ct, soloTitulo: true);
        var opciones = libros.Select(l => new
        {
            l.Titulo, l.Autor, l.Stock, l.Enlace,
            disponibleCompra = l.Disponible, disponibleAlquiler = l.Disponible
        }).ToList();
        var mensaje = opciones.Count == 0
            ? "No encontré ese título en el catálogo actual. Confirma el nombre del libro."
            : string.Join("\n", opciones.Select(l => l.disponibleCompra
                ? $"{l.Titulo} — {l.Autor}: disponible para compra o alquiler ({l.Stock} ejemplar(es)). {l.Enlace}"
                : $"{l.Titulo} — {l.Autor}: agotado para compra y alquiler. Solicita un aviso en {l.Enlace}"));
        return Ok(new { cantidad = opciones.Count, libros = opciones, mensaje });
    }

    [HttpGet("politicas")]
    public IActionResult Politicas()
    {
        if (!TokenValido()) return Unauthorized(new { mensaje = "Token de extensión inválido." });
        return Ok(new
        {
            plazoAlquilerDias = 30,
            pagosEnLinea = false,
            boletaElectronicaSunat = false,
            mensaje = "Busca el título en el catálogo y abre su ficha para ver los precios y la disponibilidad. " +
                      "Inicia sesión y selecciona Comprar o Rentar. Puedes consultar el recibo en Mi perfil. " +
                      "Si está agotado, solicita un aviso desde la ficha y revísalo en Mi perfil. " +
                      "Los alquileres se registran con una fecha de devolución de 30 días desde la operación. " +
                      "El prototipo muestra los precios de compra y alquiler y genera recibos internos en PDF, " +
                      "que NO sustituyen boletas o facturas electrónicas de SUNAT. " +
                      "No procesa pagos en línea. La disponibilidad se consulta desde el catálogo actual. " +
                      "No tengo información verificada sobre dirección, horarios, envíos o promociones."
        });
    }
}
