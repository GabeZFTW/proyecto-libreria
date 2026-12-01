using System.Security.Claims;

namespace ProyectoLibreria.Services;

public static class IdentidadLector
{
    public static bool UsuarioActual(this ClaimsPrincipal principal, out int usuarioId)
    {
        var identificador = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirst("UsuarioId")?.Value;
        return int.TryParse(identificador, out usuarioId) && usuarioId > 0;
    }
}
