using Guna.UI2.WinForms;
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
    public partial class UC_materias : UserControl
    {
        //--------------------------------------------------------------------------------------
        private GestorMaterias gestorMaterias = new GestorMaterias();
        //--------------------------------------------------------------------------------------
        public UC_materias()
        {
            InitializeComponent();

            //Asignamos el evento de doble clic en la celda del DataGridView
            dgv_materias.CellDoubleClick += dgv_materias_CellDoubleClick;
        }
        //--------------------------------------------------------------------------------------
        private void UC_materias_Load(object sender, EventArgs e)
        {
            cargarMaterias();

            //Modificamos el estilo del DataGridView (color y filas)
            dgv_materias.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8F9F9");
            dgv_materias.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv_materias.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }
        //--------------------------------------------------------------------------------------
        private void cargarMaterias()
        {
            dgv_materias.DataSource = gestorMaterias.CargarGrillaMaterias();
            if (dgv_materias.Columns.Contains("Id_materia"))
                dgv_materias.Columns["Id_materia"].Visible = false;

            //Renombramos columnas
            if (dgv_materias.Columns.Contains("CodigoCarrera"))
            {
                dgv_materias.Columns["CodigoCarrera"].HeaderText = "Carrera";
            }
            if (dgv_materias.Columns.Contains("DocenteTitular"))
            {
                dgv_materias.Columns["DocenteTitular"].HeaderText = "Docente Titular";
            }
        }
        //--------------------------------------------------------------------------------------
        private void btn_agregarMateria_Click(object sender, EventArgs e)
        {
            FormCargarMateria formCargarMateria = new FormCargarMateria();
            formCargarMateria.ShowDialog();
            cargarMaterias(); //Recargamos la grilla después de agregar
        }
        //--------------------------------------------------------------------------------------
        private void txt_buscarMateria_TextChanged(object sender, EventArgs e)
        {
            string texto = txt_buscarMateria.Text;

            if (string.IsNullOrWhiteSpace(texto))
            {
                dgv_materias.DataSource = gestorMaterias.CargarGrillaMaterias();
            }
            else
            {
                dgv_materias.DataSource = gestorMaterias.buscarMateria(texto);
            }
        }
        //--------------------------------------------------------------------------------------
        private void btn_cargarNotas_Click(object sender, EventArgs e)
        {
            if (dgv_materias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una materia primero", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var fila = dgv_materias.CurrentRow;
            if (!dgv_materias.Columns.Contains("Id_materia") || fila.Cells["Id_materia"].Value == null)
            {
                MessageBox.Show("No se pudo obtener el identificador de la materia seleccionada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(fila.Cells["Id_materia"].Value.ToString(), out int idMateria))
            {
                MessageBox.Show("Identificador de materia inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FormCargarNotas cargarNotas = new FormCargarNotas(idMateria);
            cargarNotas.ShowDialog();
            cargarMaterias();
        }
        //--------------------------------------------------------------------------------------
        private void dgv_materias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) //Asegura que no haga doble clic en el encabezado
            {
                if (dgv_materias.Rows[e.RowIndex].DataBoundItem is DataRowView datosFila)
                {
                    DataRow row = datosFila.Row;

                    int idMateria = row.Table.Columns.Contains("Id_materia") && row["Id_materia"] != DBNull.Value
                        ? Convert.ToInt32(row["Id_materia"])
                        : 0;

                    if (idMateria > 0)
                    {
                        Materias? materiaSeleccionada = gestorMaterias.ObtenerMateriaPorId(idMateria);

                        if (materiaSeleccionada != null)
                        {
                            FormDetalleMateria formDetalle = new FormDetalleMateria(materiaSeleccionada);
                            formDetalle.materiasModificadas += cargarMaterias; //Actualizar grilla al modificar
                            formDetalle.Show();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo obtener la información de la materia seleccionada.", "Error");
                        }
                    }
                }
            }
        }
        //--------------------------------------------------------------------------------------
        private void btn_imprimir_Click(object sender, EventArgs e)
        {
            DataTable datos = gestorMaterias.CargarGrillaMaterias();
            if (datos.Columns.Contains("Id_materia"))
                datos.Columns.Remove("Id_materia");
            HelperImpresion.ImprimirListado(datos, "Listado de Materias");
        }
    }
}