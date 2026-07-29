using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSuperior.Modelos
{
    public class Docentes
    {
        public int Id { get; set; }
        public string Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Domicilio { get; set; }
        public string Celular { get; set; }
        public int Legajo { get; set; }
        public string Genero { get; set; }
        public string Estado_civil { get; set; }
        public string NombreCompleto => $"{Nombre} {Apellido}";
        // Constructor
        public Docentes(int id, string dni, string nombre, string apellido, string domicilio, string celular, int legajo, string genero, string estadoCivil)
        {
            Id = id;
            Dni = dni;
            Nombre = nombre;
            Apellido = apellido;
            Domicilio = domicilio;
            Celular = celular;
            Legajo = legajo;
            Genero = genero;
            Estado_civil = estadoCivil;
        }
        public override string ToString()
        {
            return Nombre; // Esto hará que el ComboBox muestre el nombre del docente
        }
    }
}