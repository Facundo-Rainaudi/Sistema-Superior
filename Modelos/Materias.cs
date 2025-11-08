using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSuperior.Modelos
{
    public class Materias
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Anio { get; set; }
        public string Duracion { get; set; }
        public Materias(int id, string codigo, string nombre, string anio, string duracion)
        {
            Id = id;
            Codigo = codigo;
            Nombre = nombre;
            Anio = anio;
            Duracion = duracion;
        }
        public override string ToString()
        {
            return Nombre; // Esto hará que el ComboBox muestre el nombre de la materia
        }
    }
}