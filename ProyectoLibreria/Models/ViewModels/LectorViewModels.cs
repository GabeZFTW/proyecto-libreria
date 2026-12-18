using ProyectoLibreria.Services;

namespace ProyectoLibreria.Models.ViewModels;

public sealed record ResenaPublica(int UsuarioId, string Nombre, int Calificacion,
    string Comentario, DateTime ActualizadaUtc);

public sealed record LibroDetalleViewModel(Libro Libro, bool Guardado,
    IReadOnlyList<ResenaPublica> Resenas, ResenaPublica? MiResena,
    IReadOnlyList<string> AvisosActivos);

public enum PerfilSeccion { Historial, Deseos, Avisos, Gustos }

public sealed record PerfilGustosViewModel(
    IReadOnlyList<Categoria> Categorias,
    IReadOnlyList<Libro> LibrosParaElegir,
    int[] CategoriasPreferidas,
    int[] ObrasFavoritas,
    bool AnalizarHistorial,
    IReadOnlyList<RecomendacionLector> RecomendacionesPersonales);

public sealed record PerfilViewModel(string Nombre, string Email, string Rol, PerfilSeccion Seccion,
    IReadOnlyList<Transaccion> Historial, IReadOnlyList<Libro> Deseos,
    IReadOnlyList<AvisoDisponibilidad> Avisos, PerfilGustosViewModel? Gustos = null);
