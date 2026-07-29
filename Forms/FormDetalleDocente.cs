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
    public partial class FormDetalleDocente : Form
    {
        //--------------------------------------------------------------------------------------
        private Docentes docente;
        private GestorDocentes gestorDocentes = new GestorDocentes();
        public event Action? docentesModificados;
        //--------------------------------------------------------------------------------------

        //Metodos
        public FormDetalleDocente(Docentes docente)
        {
            InitializeComponent();

            this.docente = docente ?? throw new ArgumentNullException(nameof(docente));
            MostrarDatos();
        }
        //--------------------------------------------------------------------------------------
        private void MostrarDatos()
        {
            //Asignamos los datos del alumno a los controles del formulario
            txt_nombre.Text = docente.Nombre;
            txt_apellido.Text = docente.Apellido;
            txt_dni.Text = docente.Dni;
            cbx_genero.Text = docente.Genero;
            txt_domicilio.Text = docente.Domicilio;
            txt_celular.Text = docente.Celular;
            txt_legajo.Text = docente.Legajo.ToString();
            cbx_estadoCivil.Text = docente.Estado_civil;
        }
        //--------------------------------------------------------------------------------------
        private void btn_guardar_Click(object sender, EventArgs e)
        {
            //Obtener los datos actualizados desde los controles del formulario
            string dni = txt_dni.Text;
            string nombre = txt_nombre.Text;
            string apellido = txt_apellido.Text;
            string domicilio = txt_domicilio.Text;
            string celular = txt_celular.Text;
            string legajo = txt_legajo.Text;
            string genero = cbx_genero.Text;
            string estadoCivil = cbx_estadoCivil.Text;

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

            //Agregamos el parámetro id (docente.Id) como primer argumento requerido por el método
            gestorDocentes.ModificarDocentes(docente.Id, dni, nombre, apellido, domicilio, celular, string.IsNullOrWhiteSpace(legajo) ? 0 : int.Parse(legajo), genero, estadoCivil);

            docentesModificados?.Invoke(); //Disparamos el evento para notificar que los docentes han sido modificados
            this.Close();
        }
        //-------------------------------------------------------------------------------------
    }
}