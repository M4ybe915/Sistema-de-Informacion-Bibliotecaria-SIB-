using System.Collections.Generic;

namespace sistema_de_informacion_bibliotecaria_sib.Models
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; }

        // Relación
        public ICollection<Libro> Libros { get; set; }
    }
}