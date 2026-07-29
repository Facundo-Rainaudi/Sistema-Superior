using SistemaSuperior.Gestores;
using SistemaSuperior.Modelos;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SistemaSuperior
{
    public partial class FormHistorialAlumno : Form
    {
        //--------------------------------------------------------------------------------------
        private Alumnos alumno;
        private GestorAlumnos gestorAlumnos = new GestorAlumnos();
        //--------------------------------------------------------------------------------------
        public FormHistorialAlumno(Alumnos alumno)
        {
            InitializeComponent();
            this.alumno = alumno ?? throw new ArgumentNullException(nameof(alumno));
        }
        //--------------------------------------------------------------------------------------
        private void FormHistorialAlumno_Load(object sender, EventArgs e)
        {
            MostrarDatosAlumno();
            MostrarDatosCarrera();

            //Modificamos el estilo del DataGridView (color y filas)
            dgv_materias.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8F9F9");
            dgv_materias.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv_materias.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }
        //--------------------------------------------------------------------------------------
        private void MostrarDatosAlumno()
        {
            lbl_legajo.Text = alumno.Legajo;
            lbl_nombre.Text = alumno.Nombre;
            lbl_apellido.Text = alumno.Apellido;
            lbl_dni.Text = alumno.Dni;
        }
        //--------------------------------------------------------------------------------------
        private void MostrarDatosCarrera()
        {
            dgv_materias.AutoGenerateColumns = true; //Permitimos que el DataGridView genere columnas automáticamente

            var dtHistorial = gestorAlumnos.MostrarMateriasHistorialAlumno(alumno.Id); //Obtenemos el historial de materias del alumno

            if (dtHistorial != null && dtHistorial.Rows.Count > 0) //Validamos q haya materias en el historial y q haya mas de una fila
            {
                dgv_materias.DataSource = dtHistorial; //Asignamos el DataTable

                //Ocultamos las columnas en el DataGridView (dejamos visibles Materia y FechaInscripcion)
                string[] columnasOcultar = { "IdCarrera", "Id_inscripcion", "IdInscripcion", "IdAlumno", "Id_alumno", "IdMateria", "Id_materia", "Carrera", "Codigo" };

                foreach (var nombre in columnasOcultar) //Recorremos el array de nombres de columnas a ocultar
                {
                    if (dgv_materias.Columns.Contains(nombre))
                        dgv_materias.Columns[nombre].Visible = false;
                }

                //Renombramos el nombre de cada columna (ajusta según los nombres reales de tus columnas)
                var nombresColumnas = new System.Collections.Generic.Dictionary<string, string>
                {
                    {"Materia", "Materia"},
                    {"FechaInscripcion", "Inscripción"},
                    {"Año", "Año"},
                    {"PrimerParcial", "1er P."},
                    {"SegundoParcial", "2do P."},
                    {"TercerParcial", "3er P."},
                    {"IEFI", "IEFI"},
                    {"PrimerRecuperatorio", "1er R."},
                    {"SegundoRecuperatorio", "2do R."},
                    {"NotaFinal", "Nota final"}
                };

                foreach (var kvp in nombresColumnas)
                {
                    if (dgv_materias.Columns.Contains(kvp.Key))
                    {
                        dgv_materias.Columns[kvp.Key].HeaderText = kvp.Value;
                        // Mostrar texto cuando el valor sea NULL
                        //dgv_materias.Columns[kvp.Key].DefaultCellStyle.NullValue = "Sin nota";
                    }
                }

                //Rellenamos los labels con la primera fila (nombre y código de la carrera)
                lbl_carrera.Text = dtHistorial.Columns.Contains("Carrera") ? dtHistorial.Rows[0]["Carrera"]?.ToString() ?? "" : "";
                lbl_codigo.Text = dtHistorial.Columns.Contains("Codigo") ? dtHistorial.Rows[0]["Codigo"]?.ToString() ?? "" : "";
                lbl_fechaIngreso.Text = alumno.FechaIngreso?.Split(' ')[0] ?? "";
            }
            else
            {
                dgv_materias.DataSource = null;
                lbl_carrera.Text = "";
                lbl_codigo.Text = "";
                lbl_fechaIngreso.Text = alumno.FechaIngreso;
            }
        }
        //--------------------------------------------------------------------------------------
    }
}