using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Mejora_BBDD
{
    public class Ingreso
    {
        public int Id { get; set; }
        public int IdPaciente { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaAlta { get; set; } // Puede estar en curso
        public string Motivo { get; set; }
        public string Habitacion { get; set; }
        public string Especialidad { get; set; }

    }
}
