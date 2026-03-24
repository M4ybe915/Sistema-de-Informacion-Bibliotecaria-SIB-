using System.Collections.Generic;

namespace sistema_de_informacion_bibliotecaria_sib.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Carnet { get; set; }

        // Relación
        public ICollection<Prestamo> Prestamos { get; set; }
    }
}