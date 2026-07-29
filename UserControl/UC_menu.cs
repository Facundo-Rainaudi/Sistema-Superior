using System;
using System.Windows.Forms;
using SistemaSuperior.Gestores;

namespace SistemaSuperior
{
    public partial class UC_menu : UserControl
    {
        private System.Windows.Forms.Timer timerFecha;

        public UC_menu(string usuario)
        {
            InitializeComponent();
            lbl_usuario.Text = "<center>Bienvenido " + usuario + "</center>";

            timerFecha = new System.Windows.Forms.Timer();
            timerFecha.Interval = 1000;
            timerFecha.Tick += TimerFecha_Tick;
            timerFecha.Start();
            ActualizarFecha();
        }

        private void TimerFecha_Tick(object sender, EventArgs e)
        {
            ActualizarFecha();
        }

        private void ActualizarFecha()
        {
            lbl_fecha.Text = "<center>" + DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy  |  HH:mm:ss") + "</center>";
        }

        private void UC_menu_Load(object sender, EventArgs e)
        {
            CargarEstadisticas();
        }

        private void CargarEstadisticas()
        {
            try
            {
                var gestorAlumnos = new GestorAlumnos();
                lbl_cantidadAlumnos.Text = gestorAlumnos.ContarAlumnos().ToString();
            }
            catch { lbl_cantidadAlumnos.Text = "0"; }

            try
            {
                var gestorDocentes = new GestorDocentes();
                lbl_cantidadDocentes.Text = gestorDocentes.ContarDocentes().ToString();
            }
            catch { lbl_cantidadDocentes.Text = "0"; }

            try
            {
                var gestorMaterias = new GestorMaterias();
                lbl_cantidadMaterias.Text = gestorMaterias.ContarMaterias().ToString();
            }
            catch { lbl_cantidadMaterias.Text = "0"; }

            try
            {
                var gestorExamenes = new GestorExamenes();
                lbl_cantidadExamenes.Text = gestorExamenes.ContarExamenes().ToString();
            }
            catch { lbl_cantidadExamenes.Text = "0"; }
        }
    }
}
