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
    public partial class FormCargarDocente : Form
    {
        private GestorDocentes gestorDocentes = new GestorDocentes();
        public FormCargarDocente()
        {
            InitializeComponent();
        }

        private void FormCargarDocente_Load(object sender, EventArgs e)
        {
            //Cargamos las carreras en el ComboBox
            List<Carreras> carreras = gestorDocentes.ObtenerCarreras();

            //Insertamos un placeholder
            carreras.Insert(0, new Carreras(0, string.Empty, "Seleccione una carrera (opcional)"));

            cbx_carrera.DataSource = carreras;
            cbx_carrera.DisplayMember = "Nombre";
            cbx_carrera.ValueMember = "Id";
            cbx_carrera.SelectedIndex = 0;
        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            string nombre = txt_nombre.Text;
            string apellido = txt_apellido.Text;
            string dni = txt_dni.Text;
            string domicilio = txt_domicilio.Text;
            string celular = txt_celular.Text;
            string legajo = txt_legajo.Text;
            string genero = cbx_genero.Text;
            string estadoCivil = cbx_estadoCivil.Text;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El campo NOMBRE no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(apellido))
            {
                MessageBox.Show("El campo APELLIDO no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(dni))
            {
                MessageBox.Show("El campo DNI no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(dni, out _) || dni.Length < 7 || dni.Length > 8)
            {
                MessageBox.Show("El campo DNI debe ser un número de 7 u 8 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Conversión del legajo a int
            if (!int.TryParse(legajo, out int legajoInt))
            {
                MessageBox.Show("El campo LEGAJO debe ser un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(celular))
            {
                MessageBox.Show("El campo CELULAR no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!long.TryParse(celular, out _) || celular.Length != 10)
            {
                MessageBox.Show("El campo CELULAR debe ser un número de 10 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                //Obtenemos el id de la carrera seleccionada (puede ser 0 si no seleccionó ninguna)
                int idCarrera = 0;
                if (cbx_carrera.SelectedValue is int idC && idC > 0)
                {
                    idCarrera = idC;
                }

                // Primero agregamos el docente
                gestorDocentes.AgregarDocentes(nombre, apellido, dni, genero, domicilio, celular, legajoInt, estadoCivil);

                // Si seleccionó una carrera, la asignamos al docente
                if (idCarrera > 0)
                {
                    // Obtenemos el último docente agregado (el que acabamos de crear)
                    // Necesitamos obtener el Id del docente recién creado
                    // Como no tenemos retorno, hacemos una búsqueda por DNI y Legajo
                    var docentes = gestorDocentes.ActualizarGrillaDocentes();
                    var docenteCreado = docentes.LastOrDefault(d => d.Dni == dni && d.Legajo == legajoInt);

                    if (docenteCreado != null)
                    {
                        gestorDocentes.AsignarCarreraADocente(docenteCreado.Id, idCarrera);
                    }
                }

                // Notificar éxito al llamador de forma simple
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySql.Data.MySqlClient.MySqlException)
            {
                MessageBox.Show("No se puede agregar el docente. El DNI ingresado ya se encuentra registrado.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el docente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}