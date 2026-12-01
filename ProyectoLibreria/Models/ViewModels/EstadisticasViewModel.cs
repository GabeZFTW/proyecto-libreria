namespace ProyectoLibreria.Models.ViewModels;

public sealed record EstadisticaLibro(int Id, string Titulo, string Autor, long Cantidad);

public sealed record EstadisticaGenero(string Nombre, long Compras);

public sealed record EstadisticasViewModel(
    IReadOnlyList<EstadisticaLibro> LibrosComprados,
    IReadOnlyList<EstadisticaGenero> GenerosComprados,
    IReadOnlyList<EstadisticaLibro> LibrosDeseados,
    IReadOnlyList<EstadisticaLibro> LibrosVistosSinCompras);
