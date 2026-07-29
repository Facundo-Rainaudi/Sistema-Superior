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
    public partial class UC_docentes : UserControl
    {
        //Gestores
        //--------------------------------------------------------------------------------------
        private GestorDocentes gestorDocentes = new GestorDocentes();
        //--------------------------------------------------------------------------------------
        public UC_docentes()
        {
            InitializeComponent();

            //Asignamos el evento de doble clic en la celda del DataGridView
            dgv_docentes.CellDoubleClick += dgv_docentes_CellDoubleClick;
        }
        //--------------------------------------------------------------------------------------

        //--------------------------------------------------------------------------------------
        private void UC_docentes_Load(object sender, EventArgs e)
        {
            cargarDocentes(); //Llamamos al metodo y cargamos los docentes en el DataGridView

            //Modificamos el estilo del DataGridView (color y filas)
            dgv_docentes.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8F9F9");
            dgv_docentes.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv_docentes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }
        //--------------------------------------------------------------------------------------
        private void btn_agregarDocente_Click(object sender, EventArgs e)
        {
            FormCargarDocente cargarDocente = new FormCargarDocente();
            if (cargarDocente.ShowDialog() == DialogResult.OK) //Si el "DialogResult" es OK, significa que se agrego un nuevo docente
            {
                cargarDocentes(); //Recargamos la lista de docentes despues de agregar uno nuevo
            }
        }
        //--------------------------------------------------------------------------------------
        private void cargarDocentes()
        {
            //Llamamos a nuestro "GestorDocentes" y a el metodo "CargarGrillaDocentes()" y cargamos los alumnos en el DataGridView
            dgv_docentes.DataSource = gestorDocentes.CargarGrillaDocentes();
            dgv_docentes.Columns["Id_docente"].Visible = false; //Ocultamos la columna Id del DataGridView
        }
        //--------------------------------------------------------------------------------------
        private void ActualizarTablaDocentesAutomaticamente()
        {
            dgv_docentes.DataSource = gestorDocentes.CargarGrillaDocentes(); //Recargamos los alumnos en el DataGridView
        }
        //--------------------------------------------------------------------------------------
        private void btn_imprimir_Click(object sender, EventArgs e)
        {
            DataTable datos = gestorDocentes.CargarGrillaDocentes();
            if (datos.Columns.Contains("Id_docente"))
                datos.Columns.Remove("Id_docente");
            HelperImpresion.ImprimirListado(datos, "Listado de Docentes");
        }
        //--------------------------------------------------------------------------------------
        private void txt_buscarDocente_TextChanged(object sender, EventArgs e)
        {
            string texto = txt_buscarDocente.Text; //Obtenemos el texto del TextBox

            if (string.IsNullOrWhiteSpace(texto)) //Si el texto esta vacio, cargamos todos los docentes
            {
                dgv_docentes.DataSource = gestorDocentes.CargarGrillaDocentes();
            }
            else //Si el texto no esta vacio, buscamos los docentes que coincidan con el texto
            {
                dgv_docentes.DataSource = gestorDocentes.buscarDocente(texto);
            }
        }
        //--------------------------------------------------------------------------------------
        private void dgv_docentes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) //Asegura que no haga doble clic en el encabezado
            {
                if (dgv_docentes.Rows[e.RowIndex].DataBoundItem is DataRowView datosFila) //Verificamos que el elemento seleccionado sea un DataRowView
                {
                    DataRow row = datosFila.Row; //Obtenemos la fila de datos

                    /*Obtenemos el ID del alumno desde la fila seleccionada:
                     * "row.Table.Columns.Contains("Id_alumno")" => Verifica si la columna "Id_alumno" existe en la tabla, para evitar errores
                     * "row["Id_alumno"] != DBNull.Value" => Verifica q el valor de la columna no sea nulo en la base de datos
                     * "? :" => Operador ternario para asignar el valor del ID o 0 si no se cumple alguna condicion
                     */
                    int idDocente = row.Table.Columns.Contains("Id_docente") && row["Id_docente"] != DBNull.Value
                        ? Convert.ToInt32(row["Id_docente"])
                        : 0;

                    //Consulta todos los datos del alumno por su ID
                    Docentes? docenteSeleccionado = gestorDocentes.ObtenerDocentePorId(idDocente);

                    if ( docenteSeleccionado != null) //Verificamos que el docente no sea nulo
                    {
                        //Abrimos el formulario de detalle del docente con los datos obtenidos
                        FormDetalleDocente detalleDocente = new FormDetalleDocente(docenteSeleccionado);

                        detalleDocente.docentesModificados += ActualizarTablaDocentesAutomaticamente; //Asignamos el metodo para actualizar la tabla automaticamente

                        detalleDocente.Show(); //Mostramos el formulario
                    }
                    else
                    {
                        MessageBox.Show("No se pudo obtener la información del docente seleccionado.", "Error");
                    }
                }
                else
                {
                    MessageBox.Show("No se pudo obtener la fila seleccionada.", "Error");
                }
            }
        }
        //--------------------------------------------------------------------------------------
    }
}