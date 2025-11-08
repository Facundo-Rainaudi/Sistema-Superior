using SistemaSuperior.Gestores;
using SistemaSuperior.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaSuperior
{
    public partial class FormCargarNotas : Form
    {
        //--------------------------------------------------------------------------------------
        private GestorInscripcion gestorNotas = new GestorInscripcion();
        private DataTable? _alumnosData; //Cache de la tabla ligada al DataGridView
        //--------------------------------------------------------------------------------------
        //--------------------------------------------------------------------------------------
        public FormCargarNotas()
        {
            InitializeComponent();
        }
        //--------------------------------------------------------------------------------------
        private void FormCargarNotas_Load(object sender, EventArgs e)
        {
            //Modificamos el estilo del DataGridView (color y filas)
            dgv_cargarNotas.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8F9F9");
            dgv_cargarNotas.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv_cargarNotas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }
        //--------------------------------------------------------------------------------------
        public FormCargarNotas(int idMateria) : this()
        {
            var alumnos = gestorNotas.ObtenerAlumnosPorMateria(idMateria); //Obtenemos los alumnos inscriptos en la materia
            _alumnosData = alumnos; //Guardamos la tabla en la variable de instancia para futuras referencias
            dgv_cargarNotas.DataSource = _alumnosData; //Ligamos el DataTable al DataGridView

            //Nos aseguramos de comprobar cada columna por separado
            if (dgv_cargarNotas.Columns.Contains("Id_alumno"))
            {
                dgv_cargarNotas.Columns["Id_alumno"].Visible = false;
            }

            if (dgv_cargarNotas.Columns.Contains("Id_inscripcion"))
            {
                dgv_cargarNotas.Columns["Id_inscripcion"].Visible = false;
            }
        }
        //--------------------------------------------------------------------------------------
        private void btn_guardarNotas_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgv_cargarNotas.DataSource is not DataTable)
                {
                    MessageBox.Show("No hay datos cargados para guardar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<Inscripcion> notas = new List<Inscripcion>();

                foreach (DataGridViewRow row in dgv_cargarNotas.Rows)
                {
                    if (row.IsNewRow) continue;

                    int idInscripcion = 0;
                    if (dgv_cargarNotas.Columns.Contains("Id_inscripcion"))
                    {
                        var valorCelda = row.Cells["Id_inscripcion"].Value; //Obtenemos el valor de la celda
                        if (valorCelda != null && valorCelda != DBNull.Value)
                        {
                            int.TryParse(valorCelda.ToString(), out idInscripcion); //Intentamos convertir a entero
                        }
                    }

                    //Construimos el objeto "Inscripcion" leyendo las celdas (nullable strings)
                    Inscripcion inscripcion = new Inscripcion
                    {
                        IdInscripcion = idInscripcion,
                        Parcial1 = SafeCellToString(row, "PrimerParcial"),
                        Parcial2 = SafeCellToString(row, "SegundoParcial"),
                        Parcial3 = SafeCellToString(row, "TercerParcial"),
                        IEFI = SafeCellToString(row, "IEFI"),
                        Recup1 = SafeCellToString(row, "PrimerRecuperatorio"),
                        Recup2 = SafeCellToString(row, "SegundoRecuperatorio"),
                        NotaFinal = SafeCellToString(row, "NotaFinal")
                    };

                    //Si no hay id y todas las notas están vacías, lo saltamos
                    bool tieneNotasIngresadas = !string.IsNullOrWhiteSpace(inscripcion.Parcial1) ||
                                    !string.IsNullOrWhiteSpace(inscripcion.Parcial2) ||
                                    !string.IsNullOrWhiteSpace(inscripcion.Parcial3) ||
                                    !string.IsNullOrWhiteSpace(inscripcion.IEFI) ||
                                    !string.IsNullOrWhiteSpace(inscripcion.Recup1) ||
                                    !string.IsNullOrWhiteSpace(inscripcion.Recup2) ||
                                    !string.IsNullOrWhiteSpace(inscripcion.NotaFinal);

                    if (inscripcion.IdInscripcion > 0 || tieneNotasIngresadas) //Solo agregamos si tiene id o alguna nota ingresada
                    {
                        notas.Add(inscripcion);
                    }
                }

                if (notas.Count == 0)
                {
                    MessageBox.Show("No hay notas para guardar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                bool ok = gestorNotas.GuardarNotasDetalles(notas);
                if (ok)
                {
                    MessageBox.Show("Notas guardadas correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Cierra el formulario después de guardar correctamente
                }
                else
                {
                    MessageBox.Show("Ocurrió un error al guardar las notas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar las notas: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        //Metodo auxiliar para obtener el valor de una celda como string de forma segura
        private static string? SafeCellToString(DataGridViewRow row, string columnName) 
        {
            if (row.DataGridView.Columns.Contains(columnName)) //Verificamos que la columna exista
            {
                var v = row.Cells[columnName].Value; //Obtenemos el valor de la celda
                if (v == null || v == DBNull.Value) return null; //Manejamos nulos
                return v.ToString()?.Trim(); //Convertimos a string y eliminamos espacios
            }
            return null;
        }
        //--------------------------------------------------------------------------------------
        private void txt_buscarAlumno_TextChanged(object sender, EventArgs e)
        {
            string texto = txt_buscarAlumno.Text ?? string.Empty; //Obtenemos el texto del "txt_buscarAlumno", manejando null

            //Solo filtramos las filas que ya están cargadas en el "dgv_cargarNotas"
            if (dgv_cargarNotas.DataSource is not DataTable dt) return;

            var dv = dt.DefaultView; //Obtenemos la vista por defecto del DataTable
            if (string.IsNullOrWhiteSpace(texto))
            {
                dv.RowFilter = string.Empty; //Mostramos todo
                return;
            }

            // Escapar comillas simples para evitar errores en RowFilter
            var esc = texto.Replace("'", "''");

            // Filtrar por DNI, Nombre o Apellido dentro de la tabla ya cargada
            dv.RowFilter = $"((DNI, 'System.String') LIKE '%{esc}%') OR (Nombre LIKE '%{esc}%') OR (Apellido LIKE '%{esc}%')";
        }
        //--------------------------------------------------------------------------------------
    }
}