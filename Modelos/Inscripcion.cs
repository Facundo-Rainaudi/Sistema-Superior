using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSuperior.Modelos
{
    internal class Inscripcion
    {
        public int IdInscripcion { get; set; }
        public int IdMateria { get; set; }
        public int IdAlumno { get; set; }

        public string? Parcial1 { get; set; }
        public string? Parcial2 { get; set; }
        public string? Parcial3 { get; set; }
        public string? IEFI { get; set; }
        public string? Recup1 { get; set; }
        public string? Recup2 { get; set; }
        public string? NotaFinal { get; set; }
    }
}