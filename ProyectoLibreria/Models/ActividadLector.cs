using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ProyectoLibreria.Models;

[PrimaryKey(nameof(UsuarioId), nameof(LibroId))]
public sealed class Resena
{
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public int LibroId { get; set; }
    public Libro Libro { get; set; } = null!;
    public int Calificacion { get; set; }
    [MaxLength(1000)]
    public string Comentario { get; set; } = "";
    public DateTime ActualizadaUtc { get; set; }
}

[PrimaryKey(nameof(UsuarioId), nameof(LibroId))]
public sealed class Deseo
{
    public int UsuarioId { get; set; }
    public int LibroId { get; set; }
    public Libro Libro { get; set; } = null!;
}

[PrimaryKey(nameof(UsuarioId), nameof(LibroId), nameof(Modalidad))]
public sealed class AvisoDisponibilidad
{
    public const string Compra = "Compra";
    public const string Alquiler = "Alquiler";

    public int UsuarioId { get; set; }
    public int LibroId { get; set; }
    public Libro Libro { get; set; } = null!;
    [MaxLength(12)]
    public string Modalidad { get; set; } = "";
    public DateTime SolicitadoUtc { get; set; }
    public DateTime? NotificadoUtc { get; set; }
    public DateTime? LeidoUtc { get; set; }

    public static bool ModalidadValida(string? modalidad) => modalidad is Compra or Alquiler;
}
