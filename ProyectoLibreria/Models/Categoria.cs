namespace ProyectoLibreria.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        // Propiedad de navegación inversa (opcional)
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}