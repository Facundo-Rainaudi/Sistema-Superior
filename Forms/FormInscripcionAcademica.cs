using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using SistemaSuperior.Gestores;
using SistemaSuperior.Modelos;

namespace SistemaSuperior
{
    public partial class FormInscripcionAcademica : Form
    {
        //--------------------------------------------------------------------------------------
        private GestorAlumnos gestorAlumno = new GestorAlumnos();

        private int selectedAlumnoId = 0;
        //--------------------------------------------------------------------------------------
        public FormInscripcionAcademica()
        {
            InitializeComponent();
        }
        //--------------------------------------------------------------------------------------
        private void FormInscripcionAcademica_Load(object sender, EventArgs e)
        {
            dtp_inscripcion.Value = DateTime.Today;
            //Cargamos las carreras en nuestro ComboBox
            List<Carreras> carreras = gestorAlumno.ObtenerCarreras();
            cbx_carrera.DataSource = carreras;
            cbx_carrera.DisplayMember = "Nombre";
            cbx_carrera.ValueMember = "Id";

            //Cargamos los años según la carrera seleccionada 
            ActualizarAnios();

            //Conectamos los eventos 
            cbx_carrera.SelectedIndexChanged += cbx_carrera_or_anio_SelectedIndexChanged;
            cbx_anio.SelectedIndexChanged += cbx_carrera_or_anio_SelectedIndexChanged;

            //Cargar materias iniciales si hay selección
            ActualizarMaterias();

            //Modificamos el estilo del DataGridView (color y filas)
            dgv_materias.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8F9F9");
            dgv_materias.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv_materias.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }
        //--------------------------------------------------------------------------------------
        private void cbx_carrera_or_anio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender == cbx_carrera)
                ActualizarAnios();
            ActualizarMaterias();
        }
        //--------------------------------------------------------------------------------------
        private void ActualizarMaterias()
        {
            if (cbx_carrera.SelectedValue != null && cbx_anio.SelectedValue != null) //Verificamos que haya una selección válida
            {
                int idCarrera = (int)cbx_carrera.SelectedValue;
                int anio = (int)cbx_anio.SelectedValue;

                //Obtenemos y mostramos las materias según la carrera y el año seleccionados
                dgv_materias.DataSource = gestorAlumno.ObtenerMateriasPorCarreraYAnio(idCarrera, anio);
                dgv_materias.Columns["Id_materia"].Visible = false; //Ocultamos la columna Id_materia

                // Si la columna de selección no existe, la agregamos
                if (!dgv_materias.Columns.Contains("Seleccionar"))
                {
                    DataGridViewCheckBoxColumn colSeleccionar = new DataGridViewCheckBoxColumn();//Creamos una nueva columna de tipo CheckBox
                    colSeleccionar.Name = "Seleccionar"; //Asignamos un nombre a la columna
                    colSeleccionar.HeaderText = "Inscribir"; //Texto del encabezado
                    dgv_materias.Columns.Insert(0, colSeleccionar); //Insertamos la columna al inicio
                }
            }
            else
            {
                dgv_materias.DataSource = null; //Limpiamos el DataGridView si no hay selección
            }
        }
        //--------------------------------------------------------------------------------------
        private void ActualizarAnios()
        {
            if (cbx_carrera.SelectedValue != null)
            {
                int idCarrera = (int)cbx_carrera.SelectedValue; //Obtenemos el Id de la carrera seleccionada

                List<int> carrerasTresAnios = new List<int> { 2, 6 }; //Ajustamos estos Id según nuestras carreras de 3 años
                int maxAnios = carrerasTresAnios.Contains(idCarrera) ? 3 : 4; //Determinamos el máximo de años según la carrera (por su id)
                List<int> listaAnios = new List<int>(); //Creamos una nueva lista para los años

                for (int i = 1; i <= maxAnios; i++) //Llenamos la lista de años
                {
                    listaAnios.Add(i); //Agregamos el año a la lista
                }
                cbx_anio.DataSource = listaAnios; //Actualizamos el DataSource de cbx_anio
            }
        }
        //--------------------------------------------------------------------------------------
        private List<int> ObtenerMateriasSeleccionadas()
        {
            List<int> materiasSeleccionadas = new List<int>();
            foreach (DataGridViewRow row in dgv_materias.Rows)
            {
                bool inscribir = row.Cells["Seleccionar"].Value != null && (bool)row.Cells["Seleccionar"].Value;
                if (inscribir)
                {
                    int idMateria = Convert.ToInt32(row.Cells["Id_materia"].Value);
                    materiasSeleccionadas.Add(idMateria);
                }
            }
            return materiasSeleccionadas;
        }
        //--------------------------------------------------------------------------------------
        private bool todasSeleccionadas = false; //Variable global para el estado de seleccion
        private void btn_seleccionarTodas_Click(object sender, EventArgs e)
        {
            //Cambiamos el estado de selección global
            todasSeleccionadas = !todasSeleccionadas;

            //Marcamos o desmarcamos todas las materias según el estado
            foreach (DataGridViewRow row in dgv_materias.Rows)
            {
                if (row.IsNewRow) continue;
                row.Cells["Seleccionar"].Value = todasSeleccionadas;
            }

            //Cambiamos el texto del botón según el estado
            btn_seleccionarTodas.Text = todasSeleccionadas ? "Cancelar" : "Seleccionar todas";
        }
        //--------------------------------------------------------------------------------------
        private void btn_guardarInscripcion_Click(object sender, EventArgs e)
        { 
            if (selectedAlumnoId <= 0)
            {
                MessageBox.Show("No se ha seleccionado ningún alumno.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbx_carrera.SelectedValue == null || cbx_anio.SelectedValue == null)
            {
                MessageBox.Show("Seleccione carrera y año.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idCarrera = (int)cbx_carrera.SelectedValue; //Obtenemos los valores seleccionados 
            int anio = (int)cbx_anio.SelectedValue; 
            List<int> materias = ObtenerMateriasSeleccionadas(); //Obtenemos las materias seleccionadas

            if (materias.Count == 0)
            {
                MessageBox.Show("No hay materias seleccionadas para inscribir", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener la fecha desde el DateTimePicker y formatearla como cadena (tu columna es VARCHAR)
            string fechaInscripcion = dtp_inscripcion.Text;

            //Guardamos la inscripción usando el gestor
            bool ok = gestorAlumno.GuardarInscripcion(selectedAlumnoId, fechaInscripcion, materias);
            if (ok)
            {
                foreach (DataGridViewRow row in dgv_materias.Rows) row.Cells["Seleccionar"].Value = false; //Desmarcamos todas las materias
                lbl_alumno.Text = ""; //Limpiamos el label del alumno
                selectedAlumnoId = 0; //Reseteamos el Id del alumno
            }
        }
        //--------------------------------------------------------------------------------------
        //Agregagos este método público para recibir el Id (y mostrar el nombre) desde otros formularios
        public void AlumnoSeleccionado(int idAlumno, string nombreCompleto)
        {
            selectedAlumnoId = idAlumno;
            lbl_alumno.Text = nombreCompleto ?? "";
        }
        //--------------------------------------------------------------------------------------
    }
}