using System;

namespace LibrarySystem.Models
{
    public class Prestamo
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int LibroId { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public DateTime FechaRegistro { get; set; }

        public string? NombreUsuario { get; set; }
        public string? TituloLibro { get; set; }
    }
}
