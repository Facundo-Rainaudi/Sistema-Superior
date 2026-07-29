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

            //Insertamos placeholder
            carreras.Insert(0, new Carreras(0, string.Empty, "Seleccione una carrera"));

            cbx_carrera.DataSource = carreras;
            cbx_carrera.DisplayMember = "Nombre";
            cbx_carrera.ValueMember = "Id";
            cbx_carrera.SelectedIndex = 0;

            //Placeholder para docente
            var placeholder = new Docentes(0, string.Empty, "Seleccione un docente", string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty);
            cbx_docente.DataSource = new List<Docentes> { placeholder };
            cbx_docente.DisplayMember = "NombreCompleto";
            cbx_docente.ValueMember = "Id";
            cbx_docente.SelectedIndex = 0;
        }
        private void cbx_carrera_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idCarrera = 0;
            if (cbx_carrera.SelectedItem is Carreras carrera)
            {
                idCarrera = carrera.Id;
            }
            else if (cbx_carrera.SelectedValue != null)
            {
                int.TryParse(cbx_carrera.SelectedValue.ToString(), out idCarrera);
            }

            var placeholder = new Docentes(0, string.Empty, "Seleccione un docente", string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty);

            if (idCarrera > 0)
            {
                var docentes = gestorMaterias.ObtenerDocentesPorCarrera(idCarrera) ?? new List<Docentes>();
                docentes.Insert(0, placeholder);

                cbx_docente.DataSource = null;
                cbx_docente.DataSource = docentes;
                cbx_docente.DisplayMember = "NombreCompleto";
                cbx_docente.ValueMember = "Id";
                cbx_docente.SelectedIndex = 0;
            }
            else
            {
                cbx_docente.DataSource = new List<Docentes> { placeholder };
                cbx_docente.DisplayMember = "NombreCompleto";
                cbx_docente.ValueMember = "Id";
                cbx_docente.SelectedIndex = 0;
            }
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

            //Obtenemos el id del docente seleccionado (puede ser null)
            int? idDocente = null;
            if (cbx_docente.SelectedItem is Docentes docente && docente.Id > 0)
            {
                idDocente = docente.Id;
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El campo NOMBRE no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("El campo CÓDIGO no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(anio))
            {
                MessageBox.Show("El campo AÑO no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(duracion))
            {
                MessageBox.Show("Debe seleccionar una duración.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (gestorMaterias.ExisteCodigo(codigo))
            {
                MessageBox.Show("No se puede agregar la materia. El código ingresado ya se encuentra registrado.", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                gestorMaterias.AgregarMaterias(codigo, nombre, anio, duracion, idCarrera, idDocente);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySql.Data.MySqlClient.MySqlException)
            {
                MessageBox.Show("No se puede agregar la materia. El código ingresado ya se encuentra registrado.", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la materia: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_codigo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}