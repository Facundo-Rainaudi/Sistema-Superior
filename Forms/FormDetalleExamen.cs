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
    public partial class FormDetalleExamen : Form
    {
        private GestorDocentes gestorDocentes = new GestorDocentes();
        private GestorExamenes gestorExamenes = new GestorExamenes();
        private GestorMaterias gestorMaterias = new GestorMaterias();
        private MesasExamen mesaOriginal;

        public event Action examenesModificados;

        public FormDetalleExamen(MesasExamen mesa)
        {
            InitializeComponent();
            mesaOriginal = mesa;
        }

        private void FormDetalleExamen_Load(object sender, EventArgs e)
        {
            dtp_fechaExamen.Value = DateTime.Today;
            //Cargamos las carreras
            List<Carreras> carreras = gestorDocentes.ObtenerCarreras();
            carreras.Insert(0, new Carreras(0, string.Empty, "Seleccione una carrera"));
            cbx_carrera.DataSource = carreras;
            cbx_carrera.DisplayMember = "Nombre";
            cbx_carrera.ValueMember = "Id";

            //Cargar materias de la carrera de la materia original
            Materias? materiaOriginal = gestorMaterias.ObtenerMateriaPorId(mesaOriginal.IdMateria);
            if (materiaOriginal != null)
            {
                //Encontrar la carrera de la materia usando el código
                //Buscamos en qué carrera está la materia
                int idCarreraEncontrada = 0;
                foreach (var carrera in carreras)
                {
                    if (carrera.Id > 0)
                    {
                        var materiasCarrera = gestorDocentes.ObtenerMaterias(carrera.Id);
                        if (materiasCarrera != null && materiasCarrera.Any(m => m.Id == mesaOriginal.IdMateria))
                        {
                            idCarreraEncontrada = carrera.Id;
                            break;
                        }
                    }
                }

                if (idCarreraEncontrada > 0)
                {
                    cbx_carrera.SelectedValue = idCarreraEncontrada;
                    cbx_carrera_SelectedIndexChanged(cbx_carrera, EventArgs.Empty);

                    //Seleccionar la materia
                    cbx_materia.SelectedValue = mesaOriginal.IdMateria;
                    cbx_materia_SelectedIndexChanged(cbx_materia, EventArgs.Empty);
                }
            }

            //Seleccionar llamado
            for (int i = 0; i < cbx_llamado.Items.Count; i++)
            {
                if (cbx_llamado.Items[i].ToString() == mesaOriginal.Llamado.ToString())
                {
                    cbx_llamado.SelectedIndex = i;
                    break;
                }
            }

            //Seleccionar fecha
            if (DateTime.TryParse(mesaOriginal.FechaExamen, out DateTime fecha))
            {
                dtp_fechaExamen.Value = fecha;
            }

            //Seleccionar docentes acompañantes
            if (mesaOriginal.IdDocenteAcomp1.HasValue && mesaOriginal.IdDocenteAcomp1.Value > 0)
            {
                cbx_docente1.SelectedValue = mesaOriginal.IdDocenteAcomp1.Value;
            }
            if (mesaOriginal.IdDocenteAcomp2.HasValue && mesaOriginal.IdDocenteAcomp2.Value > 0)
            {
                cbx_docente2.SelectedValue = mesaOriginal.IdDocenteAcomp2.Value;
            }

            //Conectamos los eventos
            cbx_carrera.SelectedIndexChanged += cbx_carrera_SelectedIndexChanged;
            cbx_materia.SelectedIndexChanged += cbx_materia_SelectedIndexChanged;
        }

        private void cbx_carrera_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idCarrera = 0;
            if (cbx_carrera.SelectedItem is Carreras carrera) idCarrera = carrera.Id;
            else if (cbx_carrera.SelectedValue != null) int.TryParse(cbx_carrera.SelectedValue.ToString(), out idCarrera);

            var placeholderMateria = new Materias(0, string.Empty, "Seleccione una materia", string.Empty, string.Empty);
            cbx_materia.DataSource = null;

            if (idCarrera > 0)
            {
                var materias = gestorDocentes.ObtenerMaterias(idCarrera) ?? new List<Materias>();
                if (materias.Count == 0 || materias[0].Id != 0)
                    materias.Insert(0, placeholderMateria);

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
            if (cbx_materia.SelectedValue is int idMateria && idMateria > 0)
            {
                var docente = gestorDocentes.ObtenerDocentePorMateria(idMateria);
                if (docente != null)
                {
                    txt_docenteTitular.Text = $"{docente.Nombre} {docente.Apellido}";
                    int idCarrera = 0;
                    if (cbx_carrera.SelectedItem is Carreras carrera) idCarrera = carrera.Id;
                    else if (cbx_carrera.SelectedValue != null) int.TryParse(cbx_carrera.SelectedValue.ToString(), out idCarrera);

                    if (idCarrera > 0)
                    {
                        LlenarCombosDocentesPorCarrera(idCarrera, docente.Id);
                    }
                }
                else
                {
                    txt_docenteTitular.Text = "No asignado";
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
        }

        private void LlenarCombosDocentesPorCarrera(int idCarrera, int excludeDocenteId = 0)
        {
            var placeholder = new Docentes(0, string.Empty, "Seleccione un docente", string.Empty, string.Empty, string.Empty, 0, string.Empty, string.Empty);
            var lista = gestorDocentes.ObtenerDocentesPorCarrera(idCarrera) ?? new List<Docentes>();
            var listaFiltrada = lista.Where(d => d.Id != excludeDocenteId).ToList();
            listaFiltrada.Insert(0, placeholder);

            cbx_docente1.DataSource = null;
            cbx_docente1.DataSource = listaFiltrada;
            cbx_docente1.DisplayMember = "NombreCompleto";
            cbx_docente1.ValueMember = "Id";
            cbx_docente1.SelectedIndex = 0;

            var copia = listaFiltrada.Select(d => d).ToList();
            cbx_docente2.DataSource = null;
            cbx_docente2.DataSource = copia;
            cbx_docente2.DisplayMember = "NombreCompleto";
            cbx_docente2.ValueMember = "Id";
            cbx_docente2.SelectedIndex = 0;
        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            if (cbx_materia.SelectedValue == null || !(cbx_materia.SelectedValue is int idMateria) || idMateria <= 0)
            {
                MessageBox.Show("Debe seleccionar una materia.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cbx_llamado.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un llamado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dtp_fechaExamen.Value.Date < DateTime.Today)
            {
                MessageBox.Show("La fecha del examen no puede ser anterior a la fecha actual.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(cbx_llamado.SelectedItem?.ToString(), out int llamado))
            {
                MessageBox.Show("Debe seleccionar un llamado válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string fechaExamen = dtp_fechaExamen.Value.ToString("yyyy-MM-dd");

            int idDocenteTitular = 0;
            if (txt_docenteTitular.Text == "No asignado" || string.IsNullOrEmpty(txt_docenteTitular.Text))
            {
                MessageBox.Show("La materia seleccionada no tiene docente titular asignado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var docenteTitular = gestorDocentes.ObtenerDocentePorMateria(idMateria);
            if (docenteTitular == null)
            {
                MessageBox.Show("No se pudo obtener el docente titular.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            idDocenteTitular = docenteTitular.Id;

            int? idDocenteAcomp1 = null;
            int? idDocenteAcomp2 = null;

            if (cbx_docente1.SelectedItem is Docentes doc1 && doc1.Id > 0)
                idDocenteAcomp1 = doc1.Id;

            if (cbx_docente2.SelectedItem is Docentes doc2 && doc2.Id > 0)
                idDocenteAcomp2 = doc2.Id;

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

            gestorExamenes.ModificarMesa(mesaOriginal.IdMesa, idMateria, idDocenteTitular, idDocenteAcomp1, idDocenteAcomp2, llamado, fechaExamen);

            examenesModificados?.Invoke();
            this.Close();
        }
    }
}
