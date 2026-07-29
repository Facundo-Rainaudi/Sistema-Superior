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
    public partial class Inicio_de_sesion : Form
    {
        private GestorInicioSesion gestorInicioSesion = new GestorInicioSesion(); // Instancia del gestor de inicio de sesión
        public Inicio_de_sesion()
        {
            InitializeComponent();

        }
        private void Inicio_de_sesion_Load(object sender, EventArgs e)
        {

        }
        private void btn_ingresar_Click(object sender, EventArgs e)
        {
            string usuario = txt_usuario.Text;
            string contrasena = txt_contrasenia.Text;

            bool valido = gestorInicioSesion.ValidarInicioSesion(usuario, contrasena);

            if (valido)
            {

                //MessageBox.Show("Inicio de sesión exitoso");
                FormMenuPrincipal menuPrincipal = new FormMenuPrincipal(usuario);
                menuPrincipal.Show();
                this.Hide(); // Ocultar el formulario de inicio de sesión
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }
    }
}