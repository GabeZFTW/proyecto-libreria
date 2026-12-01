namespace ProyectoLibreria.Models.ViewModels;

public sealed record ResenaPublica(int UsuarioId, string Nombre, int Calificacion,
    string Comentario, DateTime ActualizadaUtc);

public sealed record LibroDetalleViewModel(Libro Libro, bool Guardado,
    IReadOnlyList<ResenaPublica> Resenas, ResenaPublica? MiResena,
    IReadOnlyList<string> AvisosActivos);

public enum PerfilSeccion { Historial, Deseos, Avisos }

public sealed record PerfilViewModel(string Nombre, string Email, string Rol, PerfilSeccion Seccion,
    IReadOnlyList<Transaccion> Historial, IReadOnlyList<Libro> Deseos,
    IReadOnlyList<AvisoDisponibilidad> Avisos);
