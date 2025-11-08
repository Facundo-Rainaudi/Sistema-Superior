using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSuperior.Modelos
{
    public class Carreras
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public Carreras(int id, string codigo, string nombre)
        {
            Id = id;
            Codigo = codigo;
            Nombre = nombre;
        }

        public override string ToString()
        {
            return Nombre; // Esto hará que el ComboBox muestre el nombre de la carrera
        }
    }
}