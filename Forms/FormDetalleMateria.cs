using MySql.Data.MySqlClient;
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
    public partial class FormDetalleMateria : Form
    {
        //--------------------------------------------------------------------------------------
        private Materias materia;
        private GestorMaterias gestorMaterias = new GestorMaterias();
        private GestorDocentes gestorDocentes = new GestorDocentes();
        public event Action? materiasModificadas;
        //--------------------------------------------------------------------------------------

        public FormDetalleMateria(Materias materia)
        {
            InitializeComponent();
            this.materia = materia;
        }

        private void FormDetalleMateria_Load(object sender, EventArgs e)
        {
            //Cargar carreras
            List<Carreras> carreras = gestorMaterias.ObtenerCarreras();
            cbx_carrera.DataSource = carreras;
            cbx_carrera.DisplayMember = "Nombre";
            cbx_carrera.ValueMember = "Id";

            //Cargar años
            cbx_anio.Items.AddRange(new object[] { "1", "2", "3", "4" });

            //Cargar duración
            cbx_duracion.Items.AddRange(new object[] { "Anual", "Cuatrimestral" });

            //Mostrar datos de la materia
            txt_codigo.Text = materia.Codigo;
            txt_nombre.Text = materia.Nombre;
            cbx_anio.Text = materia.Anio;
            cbx_duracion.Text = materia.Duracion;

            //Seleccionar la carrera de la materia
            try
            {
                string consulta = "SELECT Id_carrera FROM Materias WHERE Id_materia = @idMateria";
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idMateria", materia.Id);
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            int idCarrera = Convert.ToInt32(result);
                            cbx_carrera.SelectedValue = idCarrera;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar carrera de la materia: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Cargar docentes de esa carrera
            CargarDocentesPorCarrera();

            //Seleccionar el docente actual de la materia
            try
            {
                string consultaDocente = "SELECT Id_docente FROM Materias WHERE Id_materia = @idMateria";
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consultaDocente, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idMateria", materia.Id);
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            int idDocente = Convert.ToInt32(result);
                            cbx_docente.SelectedValue = idDocente;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar docente de la materia: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Evento para cuando cambie la carrera
            cbx_carrera.SelectedIndexChanged += cbx_carrera_SelectedIndexChanged;
        }

        private void cbx_carrera_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDocentesPorCarrera();
        }

        private void CargarDocentesPorCarrera()
        {
            if (cbx_carrera.SelectedValue is int idCarrera && idCarrera > 0)
            {
                var docentes = gestorMaterias.ObtenerDocentesPorCarrera(idCarrera) ?? new List<Docentes>();

                //Placeholder
                var placeholder = new Docentes(0, string.Empty, "Sin docente titular", string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty);
                docentes.Insert(0, placeholder);

                cbx_docente.DataSource = null;
                cbx_docente.DataSource = docentes;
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

            if (cbx_carrera.SelectedValue is null)
            {
                MessageBox.Show("Debe seleccionar una carrera.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int idCarrera = Convert.ToInt32(cbx_carrera.SelectedValue);

            //Obtener docente seleccionado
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

            gestorMaterias.ModificarMateria(materia.Id, codigo, nombre, anio, duracion, idCarrera, idDocente);

            materiasModificadas?.Invoke();
            this.Close();
        }
    }
}
