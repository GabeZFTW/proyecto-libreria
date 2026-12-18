using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLibreria.Models;

// Metadatos editoriales para el asistente conversacional y la cita a ciegas sin spoilers.
public sealed class PerfilLecturaLibro
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [ForeignKey(nameof(Libro))]
    public int LibroId { get; set; }
    public Libro Libro { get; set; } = null!;

    [Required, MaxLength(40)]
    public string EstadoAnimo { get; set; } = "aventura"; // aventura, suspenso, reflexion, emocional, aprender

    [Required, MaxLength(20)]
    public string Ritmo { get; set; } = "equilibrado"; // agil, equilibrado, inmersivo

    [Required, MaxLength(20)]
    public string Extension { get; set; } = "media"; // corta, media, larga

    public int PaginasAprox { get; set; } = 250;

    [Required, MaxLength(160)]
    public string Pista1 { get; set; } = "";

    [Required, MaxLength(160)]
    public string Pista2 { get; set; } = "";

    [Required, MaxLength(160)]
    public string Pista3 { get; set; } = "";
}
