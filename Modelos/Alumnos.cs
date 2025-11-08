using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSuperior.Modelos
{
    public class Alumnos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public string Genero { get; set; }
        public string Domicilio { get; set; }
        public string Celular { get; set; }
        public string CP { get; set; }
        public string Legajo { get; set; }
        public string FechaIngreso { get; set; }
        public string Email { get; set; }

        // Constructor
        public Alumnos(int id,  string nombre, string apellido, string dni, string genero, string domicilio, string celular, string cp, string legajo, string fechaIngreso, string email)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            Dni = dni;
            Genero = genero;
            Domicilio = domicilio;
            Celular = celular;
            CP = cp;
            Legajo = legajo;
            FechaIngreso = fechaIngreso;
            Email = email;
        }
        public override string ToString()
        {
            return Nombre; // Esto hará que el ComboBox muestre el nombre del alumno
        }
    }
}