using System.ComponentModel.DataAnnotations;

namespace ProyectoLibreria.Models
{
    public class Libro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El autor es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Autor { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal PrecioCompra { get; set; }

        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El precio de alquiler debe ser mayor que cero.")]
        public decimal PrecioRenta { get; set; }

        [StringLength(255, ErrorMessage = "La URL de portada es demasiado larga.")]
        public string? ImagenUrl { get; set; }

        [StringLength(10000, ErrorMessage = "La descripción es demasiado larga.")]
        public string? Descripcion { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        public int? CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
    }
}
