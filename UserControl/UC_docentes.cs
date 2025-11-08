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
    public partial class UC_docentes : UserControl
    {
        public UC_docentes()
        {
            InitializeComponent();

            //Modificamos el estilo del DataGridView (color y filas)
            dgv_docentes.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#EBF5F4");
            dgv_docentes.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv_docentes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }

        private void UC_docentes_Load(object sender, EventArgs e)
        {

        }
        private void btn_agregarDocente_Click(object sender, EventArgs e)
        {
            //FormDetalleAlumno detalleAlumno = new FormDetalleAlumno();
            //detalleAlumno.Show();
            //this.Hide();
        }
        private void txt_buscarDocente_TextChanged(object sender, EventArgs e)
        {
            //string texto = txt_buscarDocente.Text; //Obtenemos el texto del TextBox

            //if (string.IsNullOrWhiteSpace(texto)) //Si el texto esta vacio, cargamos todos los alumnos
            //{
            //    dgv_docentes.DataSource = gestorDocentes.CargarGrillaAlumnos();
            //}
            //else //Si el texto no esta vacio, buscamos los alumnos que coincidan con el texto
            //{
            //    dgv_docentes.DataSource = gestorDocentes.buscarAlumno(texto);
            //}
        }
    }
}