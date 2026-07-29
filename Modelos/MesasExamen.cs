using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSuperior.Modelos
{
    public class MesasExamen
    {
        public int IdMesa { get; set; }
        public int IdMateria { get; set; }
        public int IdDocenteTitular { get; set; }
        public int? IdDocenteAcomp1 { get; set; }
        public int? IdDocenteAcomp2 { get; set; }
        public int Llamado { get; set; }
        public string FechaExamen { get; set; }

        public MesasExamen() { }

        public MesasExamen(int idMesa, int idMateria, int idDocenteTitular, int? idDocenteAcomp1, int? idDocenteAcomp2, int llamado, string fechaExamen)
        {
            IdMesa = idMesa;
            IdMateria = idMateria;
            IdDocenteTitular = idDocenteTitular;
            IdDocenteAcomp1 = idDocenteAcomp1;
            IdDocenteAcomp2 = idDocenteAcomp2;
            Llamado = llamado;
            FechaExamen = fechaExamen;
        }
    }
}
