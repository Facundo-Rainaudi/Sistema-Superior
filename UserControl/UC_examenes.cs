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
    public partial class UC_examenes : UserControl
    {
        //--------------------------------------------------------------------------------------
        private GestorExamenes gestorExamenes = new GestorExamenes();
        //--------------------------------------------------------------------------------------
        public UC_examenes()
        {
            InitializeComponent();
        }
        //--------------------------------------------------------------------------------------
        private void btn_agregarExamen_Click(object sender, EventArgs e)
        {
            FormCargarExamen cargarExamen = new FormCargarExamen();
            cargarExamen.ShowDialog();
            cargarExamenes(); //Recargamos la lista de mesas después de agregar una nueva
        }
        //--------------------------------------------------------------------------------------
        private void UC_examenes_Load(object sender, EventArgs e)
        {
            cargarExamenes();

            //Modificamos el estilo del DataGridView (color y filas)
            dgv_examenes.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8F9F9");
            dgv_examenes.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv_examenes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }
        //--------------------------------------------------------------------------------------
        private void cargarExamenes()
        {
            dgv_examenes.DataSource = gestorExamenes.CargarGrillaMesas();
            if (dgv_examenes.Columns.Contains("Id_mesa"))
            {
                dgv_examenes.Columns["Id_mesa"].Visible = false;
            }

            //Renombramos las columnas para mejor visualización
            var nombresColumnas = new Dictionary<string, string>
            {
                {"Materia", "Materia"},
                {"Llamado", "Llamado"},
                {"Fecha_examen", "Fecha Examen"},
                {"DocenteTitular", "Docente Titular"},
                {"DocenteAcomp1", "Docente Acompañante 1"},
                {"DocenteAcomp2", "Docente Acompañante 2"}
            };

            foreach (var kvp in nombresColumnas)
            {
                if (dgv_examenes.Columns.Contains(kvp.Key))
                {
                    dgv_examenes.Columns[kvp.Key].HeaderText = kvp.Value;
                }
            }
        }
        //--------------------------------------------------------------------------------------
        private void txt_buscarExamen_TextChanged(object sender, EventArgs e)
        {
            string texto = txt_buscarExamen.Text;

            if (string.IsNullOrWhiteSpace(texto))
            {
                dgv_examenes.DataSource = gestorExamenes.CargarGrillaMesas();
            }
            else
            {
                dgv_examenes.DataSource = gestorExamenes.buscarExamen(texto);
            }

            if (dgv_examenes.Columns.Contains("Id_mesa"))
            {
                dgv_examenes.Columns["Id_mesa"].Visible = false;
            }
        }
        //--------------------------------------------------------------------------------------
        private void dgv_examenes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (dgv_examenes.Rows[e.RowIndex].DataBoundItem is DataRowView datosFila)
                {
                    DataRow row = datosFila.Row;

                    int idMesa = row.Table.Columns.Contains("Id_mesa") && row["Id_mesa"] != DBNull.Value
                        ? Convert.ToInt32(row["Id_mesa"])
                        : 0;

                    if (idMesa > 0)
                    {
                        MesasExamen? mesaSeleccionada = gestorExamenes.ObtenerMesaPorId(idMesa);

                        if (mesaSeleccionada != null)
                        {
                            FormDetalleExamen formDetalle = new FormDetalleExamen(mesaSeleccionada);
                            formDetalle.examenesModificados += cargarExamenes;
                            formDetalle.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo obtener la información de la mesa seleccionada.", "Error");
                        }
                    }
                }
            }
        }
        //--------------------------------------------------------------------------------------
        private void btn_imprimir_Click(object sender, EventArgs e)
        {
            DataTable datos = gestorExamenes.CargarGrillaMesas();
            if (datos.Columns.Contains("Id_mesa"))
                datos.Columns.Remove("Id_mesa");
            HelperImpresion.ImprimirListado(datos, "Listado de Mesas de Exámen");
        }
        //--------------------------------------------------------------------------------------
    }
}
