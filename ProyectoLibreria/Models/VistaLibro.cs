using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLibreria.Models;

public sealed class VistaLibro
{
    [Key]
    public int LibroId { get; set; }
    [ForeignKey(nameof(LibroId))]
    public Libro Libro { get; set; } = null!;
    public long Total { get; set; }
}
