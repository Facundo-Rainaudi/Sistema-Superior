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
            dtp_ingreso.Value = DateTime.Today;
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
            if (!int.TryParse(dni, out _) || dni.Length < 7 || dni.Length > 8)
            {
                MessageBox.Show("El campo DNI debe ser un número de 7 u 8 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(legajo))
            {
                MessageBox.Show("El campo LEGAJO no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(legajo, out _))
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
            if (!string.IsNullOrWhiteSpace(correo) && !correo.Contains("@"))
            {
                MessageBox.Show("El campo EMAIL no tiene un formato válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                gestorAlumnos.AgregarAlumnos(dni, genero, nombre, apellido, celular, domicilio, codigoPostal, legajo, fechaIngreso, correo);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySql.Data.MySqlClient.MySqlException)
            {
                MessageBox.Show("No se puede agregar el alumno. El DNI ingresado ya se encuentra registrado.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el alumno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
    }
}