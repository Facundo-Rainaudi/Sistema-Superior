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
    public partial class FormMenuPrincipal : Form
    {
        private string usuario;
        //--------------------------------------------------------------------------------------
        public FormMenuPrincipal(string usuario)
        {
            InitializeComponent();
            this.usuario = usuario;
            LoadUserControl(new UC_menu(usuario));
        }
        //--------------------------------------------------------------------------------------
        private void FormAlumnos_Load(object sender, EventArgs e)
        {

        }
        //--------------------------------------------------------------------------------------
        //Metodo donde utilizamos los UserControl para cargar los formularios dentro del panel principal
        private void LoadUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            PanelPrincipal.Controls.Clear();
            PanelPrincipal.Controls.Add(userControl);
            userControl.BringToFront();
        }
        //--------------------------------------------------------------------------------------
        private void btn_menu_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_menu(usuario));
        }
        //--------------------------------------------------------------------------------------
        private void btn_alumnos_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_alumnos());
        }
        //--------------------------------------------------------------------------------------
        private void btn_docentes_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_docentes());
        }
        //--------------------------------------------------------------------------------------
        private void btn_materias_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_materias());
        }
        //--------------------------------------------------------------------------------------
        private void btn_examenes_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_examenes());
        }
        //
    }
}
