using Guna.UI2.WinForms;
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
    public partial class UC_materias : UserControl
    {
        //--------------------------------------------------------------------------------------
        private GestorMaterias gestorMaterias = new GestorMaterias();
        //--------------------------------------------------------------------------------------
        public UC_materias()
        {
            InitializeComponent();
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
            dgv_materias.Columns["Id_materia"].Visible = false; //Ocultamos la columna Id
        }
        private void btn_agregarMateria_Click(object sender, EventArgs e)
        {
            FormCargarMateria formCargarMateria = new FormCargarMateria();
            formCargarMateria.Show();
        }
        private void txt_buscarMateria_TextChanged(object sender, EventArgs e)
        {
            string texto = txt_buscarMateria.Text; //Obtenemos el texto del TextBox

            if (string.IsNullOrWhiteSpace(texto)) //Si el texto esta vacio, cargamos todas las materias
            {
                dgv_materias.DataSource = gestorMaterias.CargarGrillaMaterias();
            }
            else //Si el texto no esta vacio, buscamos las materias que coincidan con el texto
            {
                dgv_materias.DataSource = gestorMaterias.buscarMateria(texto);
            }
        }
        private void btn_cargarNotas_Click(object sender, EventArgs e)
        {
            if (dgv_materias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una materia primero", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var fila = dgv_materias.CurrentRow;
            if (fila.Cells["Id_materia"] == null || fila.Cells["Id_materia"].Value == null)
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
            cargarNotas.Show();
        }
    }
}