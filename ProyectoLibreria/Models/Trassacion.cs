namespace ProyectoLibreria.Models
{
    public class Transaccion
    {
        public int Id { get; set; }
        public string NumeroRecibo { get; set; } = string.Empty;
        public int LibroId { get; set; }
        public Libro? Libro { get; set; }
        public string TipoOperacion { get; set; } = string.Empty; // Compra o Renta
        public decimal MontoTotal { get; set; }
        public DateTime FechaTransaccion { get; set; } = DateTime.Now;
        public int? UsuarioId { get; set; }
        public DateTime? FechaDevolucionEsperada { get; set; }
        public string EstadoDevolucion { get; set; } = "N/A";
    }
}