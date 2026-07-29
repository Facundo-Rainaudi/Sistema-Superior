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
    public partial class UC_alumnos : UserControl
    {
        //--------------------------------------------------------------------------------------
        private GestorAlumnos gestorAlumnos = new GestorAlumnos();
        //--------------------------------------------------------------------------------------
        public UC_alumnos()
        {
            InitializeComponent();

            //Asignamos el evento de doble clic en la celda del DataGridView
            dgv_alumnos.CellDoubleClick += dgv_alumnos_CellDoubleClick;
        }
        //--------------------------------------------------------------------------------------
        private void UC_alumnos_Load(object sender, EventArgs e)
        {
            cargarAlumnos(); //Llamamos al metodo y cargamos los alumnos en el DataGridView

            //Modificamos el estilo del DataGridView (color y filas)
            dgv_alumnos.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8F9F9");
            dgv_alumnos.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv_alumnos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }
        //--------------------------------------------------------------------------------------
        private void btn_agregarAlumno_Click(object sender, EventArgs e)
        {
            FormCargarAlumno cargarAlumno= new FormCargarAlumno(); //Instanciamos el formulario de cargar alumno
            if (cargarAlumno.ShowDialog() == DialogResult.OK) //Si el "DialogResult" es OK, significa que se agrego un nuevo alumno
            {
                cargarAlumnos(); //Recargamos la lista de alumnos despues de agregar uno nuevo
            }
        }
        //--------------------------------------------------------------------------------------
        private void cargarAlumnos()
        {
            //Llamamos a nuestro "GestorAlumnos" y a el metodo "CargarGrillaAlumnos()" y cargamos los alumnos en el DataGridView
            dgv_alumnos.DataSource = gestorAlumnos.CargarGrillaAlumnos(); 
            dgv_alumnos.Columns["Id_alumno"].Visible = false; //Ocultamos la columna Id del DataGridView
        }
        //--------------------------------------------------------------------------------------
        private void dgv_alumnos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) //Asegura que no haga doble clic en el encabezado
            {
                if (dgv_alumnos.Rows[e.RowIndex].DataBoundItem is DataRowView datosFila) //Verificamos que el elemento seleccionado sea un DataRowView
                {
                    DataRow row = datosFila.Row; //Obtenemos la fila de datos

                    /*Obtenemos el ID del alumno desde la fila seleccionada:
                     * "row.Table.Columns.Contains("Id_alumno")" => Verifica si la columna "Id_alumno" existe en la tabla, para evitar errores
                     * "row["Id_alumno"] != DBNull.Value" => Verifica q el valor de la columna no sea nulo en la base de datos
                     * "? :" => Operador ternario para asignar el valor del ID o 0 si no se cumple alguna condicion
                     */
                    int idAlumno = row.Table.Columns.Contains("Id_alumno") && row["Id_alumno"] != DBNull.Value
                        ? Convert.ToInt32(row["Id_alumno"])
                        : 0;

                    //Consulta todos los datos del alumno por su ID
                    Alumnos alumnoSeleccionado = gestorAlumnos.ObtenerAlumnoPorId(idAlumno);

                    if (alumnoSeleccionado != null) //Verificamos que el alumno no sea nulo
                    {
                        //Abrimos el formulario de detalle del alumno con los datos obtenidos
                        FormDetalleAlumno formDetalle2 = new FormDetalleAlumno(alumnoSeleccionado); 

                        formDetalle2.alumnosModificados += ActualizarTablaAlumnosAutomaticamente; //Asignamos el metodo para actualizar la tabla automaticamente

                        formDetalle2.Show(); //Mostramos el formulario
                    }
                    else
                    {
                        MessageBox.Show("No se pudo obtener la información del alumno seleccionado.", "Error");
                    }
                }
                else
                {
                    MessageBox.Show("No se pudo obtener la fila seleccionada.", "Error");
                }
            }
        }
        //--------------------------------------------------------------------------------------
        private void txt_buscarAlumno_TextChanged(object sender, EventArgs e)
        {
            string texto = txt_buscarAlumno.Text; //Obtenemos lo q el usuario escribio del TextBox

            if (string.IsNullOrWhiteSpace(texto)) //Si el texto esta vacio, cargamos todos los alumnos
            {
                dgv_alumnos.DataSource = gestorAlumnos.CargarGrillaAlumnos(); 
            }
            else //Si el texto no esta vacio, buscamos los alumnos que coincidan con el texto
            {
                dgv_alumnos.DataSource = gestorAlumnos.buscarAlumno(texto);
            }
        }
        //--------------------------------------------------------------------------------------
        private void ActualizarTablaAlumnosAutomaticamente()
        {
            dgv_alumnos.DataSource = gestorAlumnos.CargarGrillaAlumnos(); //Recargamos los alumnos en el DataGridView
        }
        //--------------------------------------------------------------------------------------
        private void btn_imprimir_Click(object sender, EventArgs e)
        {
            DataTable datos = gestorAlumnos.CargarGrillaAlumnos();
            if (datos.Columns.Contains("Id_alumno"))
                datos.Columns.Remove("Id_alumno");
            HelperImpresion.ImprimirListado(datos, "Listado de Alumnos");
        }
        //--------------------------------------------------------------------------------------
    }
}