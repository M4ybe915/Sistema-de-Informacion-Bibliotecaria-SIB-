using sistema_de_informacion_bibliotecaria_sib;
using System.Collections.Generic;

namespace sistema_de_informacion_bibliotecaria_sib.Models
{
    public class Libro
    {
        public int IdLibro { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Editorial { get; set; }
        public int Anio { get; set; }
        public string Estado { get; set; }

        // Relación con Categoría
        public int IdCategoria { get; set; }
        public Categoria Categoria { get; set; }

        // Relación con Préstamos
        public ICollection<Prestamo> Prestamos { get; set; }
    }
}