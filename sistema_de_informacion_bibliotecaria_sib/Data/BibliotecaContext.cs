using sistema_de_informacion_bibliotecaria_sib;
using System;

namespace sistema_de_informacion_bibliotecaria_sib.Models
{
    public class Prestamos
    {
        public int IdPrestamo { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string Estado { get; set; }

        // Relación con Usuario
        public int IdUsuario { get; set; }
        public Usuario Usuario { get; set; }

        // Relación con Libro
        public int IdLibro { get; set; }
        public Libro Libro { get; set; }
    }
}