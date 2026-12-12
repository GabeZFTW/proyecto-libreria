using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLibreria.Models;

// Las preferencias se almacenan solo para la cuenta que las configura.
public sealed class PreferenciaLectura
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [ForeignKey(nameof(Usuario))]
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    [MaxLength(500)]
    public string CategoriaIds { get; set; } = "";

    [MaxLength(500)]
    public string LibroIds { get; set; } = "";

    // El análisis del historial requiere autorización explícita del lector.
    public bool AnalizarHistorial { get; set; }
    public DateTime ActualizadaUtc { get; set; } = DateTime.UtcNow;
}
