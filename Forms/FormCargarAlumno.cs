using SistemaSuperior.Gestores;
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
    public partial class FormCargarAlumno : Form
    {
        //--------------------------------------------------------------------------------------
        private GestorAlumnos gestorAlumnos = new GestorAlumnos();
        public event Action? alumnosModificados; //Evento para notificar que los alumnos han sido modificados
        //--------------------------------------------------------------------------------------
        public FormCargarAlumno()
        {
            InitializeComponent();
        }
        //--------------------------------------------------------------------------------------
        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }
        //--------------------------------------------------------------------------------------
        private void FormDetalleAlumno_Load(object sender, EventArgs e)
        {

        }
        //--------------------------------------------------------------------------------------
        private void btn_guardar_Click(object sender, EventArgs e)
        {
            string dni = txt_dni.Text;
            string genero = cbx_genero.Text;
            string nombre = txt_nombre.Text;
            string apellido = txt_apellido.Text;
            string celular = txt_celular.Text;
            string domicilio = txt_domicilio.Text;
            string codigoPostal = txt_cp.Text;
            string legajo = txt_legajo.Text;
            string fechaIngreso = dtp_ingreso.Value.ToString("yyyy-MM-dd");
            string correo = txt_email.Text;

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

            try
            {
                gestorAlumnos.AgregarAlumnos(dni, genero, nombre, apellido, celular, domicilio, codigoPostal, legajo, fechaIngreso, correo);

                // Notificar éxito al llamador de forma simple
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el alumno: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
    }
}