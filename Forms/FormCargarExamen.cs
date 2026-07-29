using SistemaSuperior.Gestores;
using SistemaSuperior.Modelos;
using System;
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
    public partial class FormCargarExamen : Form
    {
        private GestorDocentes gestorDocentes = new GestorDocentes();
        private GestorExamenes gestorExamenes = new GestorExamenes();

        public FormCargarExamen()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {

        }
        private void FormCargarExamen_Load(object sender, EventArgs e)
        {
            dtp_fechaExamen.Value = DateTime.Today;
            //Cargamos las carreras en nuestro ComboBox
            List<Carreras> carreras = gestorDocentes.ObtenerCarreras();

            //Insertamos un placeholder para que el ComboBox muestre una opción
            carreras.Insert(0, new Carreras(0, string.Empty, "Seleccione una carrera"));

            cbx_carrera.DataSource = carreras; //Asignamos la lista de carreras como fuente de datos
            cbx_carrera.DisplayMember = "Nombre";
            cbx_carrera.ValueMember = "Id";
            cbx_carrera.SelectedIndex = 0;

            //Insertamos un placeholder para materias y los asignamos desde el inicio 
            var placeholderMateria = new Materias(0, string.Empty, "Seleccione una materia", string.Empty, string.Empty);
            var listaMateriasInicial = new List<Materias> { placeholderMateria };
            cbx_materia.DataSource = listaMateriasInicial; //Asignamos la lista de materias como fuente de datos
            cbx_materia.DisplayMember = "Nombre";
            cbx_materia.ValueMember = "Id";
            cbx_materia.SelectedIndex = 0;

            //Limpiamos el campo docente
            txt_docenteTitular.Text = string.Empty;

            //Conectamos los eventos después de preparar los ComboBoxes
            cbx_carrera.SelectedIndexChanged += cbx_carrera_SelectedIndexChanged;
            cbx_materia.SelectedIndexChanged += cbx_materia_SelectedIndexChanged;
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

            //Placeholder para materias
            var placeholderMateria = new Materias(0, string.Empty, "Seleccione una materia", string.Empty, string.Empty);

            //Limpiamos antes de asignar para forzar refresco
            cbx_materia.DataSource = null;

            if (idCarrera > 0)
            {
                var materias = gestorDocentes.ObtenerMaterias(idCarrera) ?? new List<Materias>();

                //Insertamos el placeholder al inicio si no existe
                if (materias.Count == 0 || materias[0].Id != 0)
                {
                    materias.Insert(0, placeholderMateria);
                }

                cbx_materia.DataSource = materias;
                cbx_materia.DisplayMember = "Nombre";
                cbx_materia.ValueMember = "Id";
                cbx_materia.SelectedIndex = 0;
                txt_docenteTitular.Text = string.Empty;
            }
            else
            {
                cbx_materia.DataSource = new List<Materias> { placeholderMateria };
                cbx_materia.DisplayMember = "Nombre";
                cbx_materia.ValueMember = "Id";
                cbx_materia.SelectedIndex = 0;
                txt_docenteTitular.Text = string.Empty;
            }

            //Limpiar combos de docentes acompañantes hasta que se seleccione una materia
            var placeholder = new Docentes(0, string.Empty, "Seleccione un docente", string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty);
            cbx_docente1.DataSource = new List<Docentes> { placeholder };
            cbx_docente1.DisplayMember = "NombreCompleto";
            cbx_docente1.ValueMember = "Id";
            cbx_docente1.SelectedIndex = 0;

            cbx_docente2.DataSource = new List<Docentes> { placeholder };
            cbx_docente2.DisplayMember = "NombreCompleto";
            cbx_docente2.ValueMember = "Id";
            cbx_docente2.SelectedIndex = 0;
        }

        private void cbx_materia_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Verificamos que SelectedValue sea int (Id de materia)
            if (cbx_materia.SelectedValue is int idMateria && idMateria > 0)
            {
                var docente = gestorDocentes.ObtenerDocentePorMateria(idMateria);
                if (docente != null)
                {
                    txt_docenteTitular.Text = $"{docente.Nombre} {docente.Apellido}";

                    //Obtenemos el idCarrera actual
                    int idCarrera = 0;
                    if (cbx_carrera.SelectedItem is Carreras carrera) idCarrera = carrera.Id;
                    else if (cbx_carrera.SelectedValue != null) int.TryParse(cbx_carrera.SelectedValue.ToString(), out idCarrera);

                    //Llenar combos de docentes acompañantes excluyendo al titular
                    if (idCarrera > 0)
                    {
                        LlenarCombosDocentesPorCarrera(idCarrera, docente.Id);
                    }
                }
                else
                {
                    txt_docenteTitular.Text = "No asignado";
                    //Limpiar combos si no hay docente titular
                    var placeholder = new Docentes(0, string.Empty, "Seleccione un docente", string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty);
                    cbx_docente1.DataSource = new List<Docentes> { placeholder };
                    cbx_docente1.DisplayMember = "NombreCompleto";
                    cbx_docente1.ValueMember = "Id";
                    cbx_docente1.SelectedIndex = 0;
                    cbx_docente2.DataSource = new List<Docentes> { placeholder };
                    cbx_docente2.DisplayMember = "NombreCompleto";
                    cbx_docente2.ValueMember = "Id";
                    cbx_docente2.SelectedIndex = 0;
                }
            }
            else
            {
                txt_docenteTitular.Text = string.Empty;
                //Limpiar combos cuando no hay materia seleccionada
                var placeholder = new Docentes(0, string.Empty, "Seleccione un docente", string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty);
                cbx_docente1.DataSource = new List<Docentes> { placeholder };
                cbx_docente1.DisplayMember = "NombreCompleto";
                cbx_docente1.ValueMember = "Id";
                cbx_docente1.SelectedIndex = 0;
                cbx_docente2.DataSource = new List<Docentes> { placeholder };
                cbx_docente2.DisplayMember = "NombreCompleto";
                cbx_docente2.ValueMember = "Id";
                cbx_docente2.SelectedIndex = 0;
            }
        }
        private void LlenarCombosDocentesPorCarrera(int idCarrera, int excludeDocenteId = 0)
        {
            //Placeholder para los combos
            var placeholder = new Docentes(0, string.Empty, "Seleccione un docente", string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty);

            //Obtenemos docentes de cada carrera
            var lista = gestorDocentes.ObtenerDocentesPorCarrera(idCarrera) ?? new List<Docentes>();

            //Excluir titular si se indica
            var listaFiltrada = lista.Where(d => d.Id != excludeDocenteId).ToList();

            //Insertamos el placeholder al inicio
            listaFiltrada.Insert(0, placeholder);

            //Asignamos a ambos comboboxes
            cbx_docente1.DataSource = null;
            cbx_docente1.DataSource = listaFiltrada;
            cbx_docente1.DisplayMember = "NombreCompleto";
            cbx_docente1.ValueMember = "Id";
            cbx_docente1.SelectedIndex = 0;

            //Creamos copia para el segundo combo (para evitar compartir la misma instancia de lista)
            var copia = listaFiltrada.Select(d => d).ToList();
            cbx_docente2.DataSource = null;
            cbx_docente2.DataSource = copia;
            cbx_docente2.DisplayMember = "NombreCompleto";
            cbx_docente2.ValueMember = "Id";
            cbx_docente2.SelectedIndex = 0;
        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            //Validamos que se haya seleccionado una materia
            if (cbx_materia.SelectedValue == null || !(cbx_materia.SelectedValue is int idMateria) || idMateria <= 0)
            {
                MessageBox.Show("Debe seleccionar una materia.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Validamos que se haya seleccionado un llamado
            if (cbx_llamado.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un llamado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Validamos que la fecha sea futura o igual a hoy
            if (dtp_fechaExamen.Value.Date < DateTime.Today)
            {
                MessageBox.Show("La fecha del examen no puede ser anterior a la fecha actual.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Obtenemos los valores
            if (!int.TryParse(cbx_llamado.SelectedItem?.ToString(), out int llamado))
            {
                MessageBox.Show("Debe seleccionar un llamado válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string fechaExamen = dtp_fechaExamen.Value.ToString("yyyy-MM-dd");

            //Obtenemos el docente titular (obligatorio)
            int idDocenteTitular = 0;
            if (txt_docenteTitular.Text == "No asignado" || string.IsNullOrEmpty(txt_docenteTitular.Text))
            {
                MessageBox.Show("La materia seleccionada no tiene docente titular asignado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Obtener el Id del docente titular desde la materia
            var docenteTitular = gestorDocentes.ObtenerDocentePorMateria(idMateria);
            if (docenteTitular == null)
            {
                MessageBox.Show("No se pudo obtener el docente titular.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            idDocenteTitular = docenteTitular.Id;

            //Obtenemos los docentes acompañantes (opcionales)
            int? idDocenteAcomp1 = null;
            int? idDocenteAcomp2 = null;

            if (cbx_docente1.SelectedItem is Docentes doc1 && doc1.Id > 0)
            {
                idDocenteAcomp1 = doc1.Id;
            }

            if (cbx_docente2.SelectedItem is Docentes doc2 && doc2.Id > 0)
            {
                idDocenteAcomp2 = doc2.Id;
            }

            //Validar que no haya docentes duplicados
            if (idDocenteAcomp1.HasValue && idDocenteAcomp1.Value == idDocenteTitular)
            {
                MessageBox.Show("El docente acompañante 1 no puede ser el mismo que el docente titular.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (idDocenteAcomp2.HasValue && idDocenteAcomp2.Value == idDocenteTitular)
            {
                MessageBox.Show("El docente acompañante 2 no puede ser el mismo que el docente titular.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (idDocenteAcomp1.HasValue && idDocenteAcomp2.HasValue && idDocenteAcomp1.Value == idDocenteAcomp2.Value)
            {
                MessageBox.Show("Los docentes acompañantes no pueden ser la misma persona.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Creamos la mesa de examen
            try
            {
                gestorExamenes.CrearMesa(idMateria, idDocenteTitular, idDocenteAcomp1, idDocenteAcomp2, llamado, fechaExamen);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySql.Data.MySqlClient.MySqlException)
            {
                MessageBox.Show("No se puede crear la mesa de examen. Ya existe una mesa para esta materia en el mismo llamado y fecha.", "Mesa duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear la mesa de examen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}