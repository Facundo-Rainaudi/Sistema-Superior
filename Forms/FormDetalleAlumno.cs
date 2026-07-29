using SistemaSuperior.Gestores;
using SistemaSuperior.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaSuperior
{
    public partial class FormDetalleAlumno : Form
    {
        //private int idAlumno;
        //--------------------------------------------------------------------------------------
        private Alumnos alumno; //Almacenamos el alumno seleccionado
        private GestorAlumnos gestorAlumnos = new GestorAlumnos(); //Instanciamos el gestor de alumnos
        public event Action? alumnosModificados; //Evento para notificar que los alumnos han sido modificados
        //--------------------------------------------------------------------------------------
        public FormDetalleAlumno(Alumnos alumno)
        {
            InitializeComponent();

            this.alumno = alumno; //Asignamos el alumno recibido al campo de la clase
            dtp_ingreso.Value = DateTime.Today;
            MostrarDatos(); //Mostramos los datos del alumno en los controles del formulario
        }
        //--------------------------------------------------------------------------------------
        private void FormDetalleAlumno2_Load(object sender, EventArgs e)
        {

        }
        //--------------------------------------------------------------------------------------
        private void MostrarDatos()
        {
            //Asignamos los datos del alumno a los controles del formulario
            txt_nombre.Text = alumno.Nombre;
            txt_apellido.Text = alumno.Apellido;
            txt_dni.Text = alumno.Dni;
            txt_genero.Text = alumno.Genero;
            txt_domicilio.Text = alumno.Domicilio;
            txt_celular.Text = alumno.Celular;
            txt_cp.Text = alumno.CP;
            txt_legajo.Text = alumno.Legajo;
            if (!string.IsNullOrEmpty(alumno.FechaIngreso))
            {
                if (DateTime.TryParse(alumno.FechaIngreso, out DateTime fecha))
                    dtp_ingreso.Value = fecha;
            }
            txt_email.Text = alumno.Email;
        }
        //--------------------------------------------------------------------------------------
        /*
         * En este metodo asignamos el formulario de inscripcion academica desde el btn_inscripcion,
         * pero tambien guardamos el Id y nombre completo del alumno seleccionado para usarlo
         * en el formulario de inscripcion (FormInscripcionAcademica).
         */
        private void btn_inscripcion_Click(object sender, EventArgs e)
        {
            if (alumno == null) { MessageBox.Show("No hay alumno cargado."); return; } //Validamos q haya un alumno cargado.

            /*
             * "Aplication.OpenForms" => Nos permite acceder a todos los formularios abiertos en la aplicación
             * ".OfType<FormInscripcionAcademica>()" => Filtramos los formularios para obtener solo aquellos del tipo "FormInscripcionAcademica"
             * ".FirstOrDefault()" => Obtenemos el primer formulario que coincida con el tipo especificado, o null si no hay ninguno
             */
            var formIns = Application.OpenForms.OfType<FormInscripcionAcademica>().FirstOrDefault();
            if (formIns == null)
            {
                formIns = new FormInscripcionAcademica();
                formIns.Show();
            }

            // Pasamos solo el Id y nombre completo (la lógica de materias/fecha queda en el formulario de inscripción)
            string nombreCompleto = $"{alumno.Nombre} {alumno.Apellido}";
            formIns.AlumnoSeleccionado(alumno.Id, nombreCompleto); //Llamamos al metodo para pasar el Id y nombre completo

            formIns.Focus();
        }
        //--------------------------------------------------------------------------------------
        private void btn_guardar_Click(object sender, EventArgs e)
        {
            //Obtener los datos actualizados desde los controles del formulario
            string dni = txt_dni.Text;
            string genero = txt_genero.Text;
            string nombre = txt_nombre.Text;
            string apellido = txt_apellido.Text;
            string celular = txt_celular.Text;
            string domicilio = txt_domicilio.Text;
            string codigoPostal = txt_cp.Text;
            string legajo = txt_legajo.Text;
            string fechaIngreso = dtp_ingreso.Value.ToString("yyyy-MM-dd");
            string email = txt_email.Text;

            //Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El campo NOMBRE no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(apellido))
            {
                MessageBox.Show("El campo APELLIDO no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(dni))
            {
                MessageBox.Show("El campo DNI no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(dni, out _) || dni.Length < 7 || dni.Length > 8)
            {
                MessageBox.Show("El campo DNI debe ser un número de 7 u 8 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!string.IsNullOrWhiteSpace(legajo) && !int.TryParse(legajo, out _))
            {
                MessageBox.Show("El campo LEGAJO debe ser un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(celular))
            {
                MessageBox.Show("El campo CELULAR no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!long.TryParse(celular, out _) || celular.Length != 10)
            {
                MessageBox.Show("El campo CELULAR debe ser un número de 10 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!string.IsNullOrWhiteSpace(email) && !email.Contains("@"))
            {
                MessageBox.Show("El campo EMAIL no tiene un formato válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Agregamos el parámetro id (alumno.Id) como primer argumento requerido por el método
            gestorAlumnos.ModificarAlumnos(alumno.Id, dni, genero, nombre, apellido, celular, domicilio, codigoPostal, legajo, fechaIngreso, email);

            alumnosModificados?.Invoke(); //Disparamos el evento para notificar que los alumnos han sido modificados
            this.Close();
        }
        //
        private void btn_datosCarrera_Click(object sender, EventArgs e)
        {
            FormHistorialAlumno formHistorial = new FormHistorialAlumno(alumno);
            formHistorial.Show();
        }
        //--------------------------------------------------------------------------------------
    }
}