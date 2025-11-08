using Guna.UI2.WinForms;
using SistemaSuperior.Gestores;
using SistemaSuperior.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static TheArtOfDevHtmlRenderer.Adapters.RGraphicsPath;

namespace SistemaSuperior
{
    public partial class FormCargarMateria : Form
    {
        GestorMaterias gestorMaterias = new GestorMaterias();
        public FormCargarMateria()
        {
            InitializeComponent();
        }
        private void FormCargarMateria_Load(object sender, EventArgs e)
        {
            List<Carreras> carreras = gestorMaterias.ObtenerCarreras();

            cbx_carrera.DataSource = carreras;
            cbx_carrera.DisplayMember = "Nombre";
            cbx_carrera.ValueMember = "Id";
        }
        private void btn_guardar_Click(object sender, EventArgs e)
        {
            string codigo = txt_codigo.Text;
            string nombre = txt_nombre.Text;
            string anio = cbx_anio.Text;
            string duracion = cbx_duracion.Text;

            //Obtenemos el id de la carrera seleccionada
            if (cbx_carrera.SelectedValue is null)
            {
                MessageBox.Show("Debe seleccionar una carrera.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int idCarrera = Convert.ToInt32(cbx_carrera.SelectedValue);

            if (txt_nombre.Text == "")
            {
                MessageBox.Show("El campo NOMBRE no puede estar vacio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txt_codigo.Text == "")
            {
                MessageBox.Show("El campo APELLIDO no puede estar vacio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (cbx_anio.Text == "")
            {
                MessageBox.Show("El campo AÑO no puede estar vacio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            gestorMaterias.AgregarMaterias(codigo, nombre, anio, duracion, idCarrera); //Llamamos al metodo para agregar la materia.
        }

        private void txt_codigo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}