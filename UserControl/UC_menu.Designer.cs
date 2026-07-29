namespace SistemaSuperior
{
    partial class UC_menu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lbl_usuario = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lbl_fecha = new Guna.UI2.WinForms.Guna2HtmlLabel();
            panelAlumnos = new Guna.UI2.WinForms.Guna2Panel();
            lbl_cantidadAlumnos = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lbl_nombreAlumnos = new Guna.UI2.WinForms.Guna2HtmlLabel();
            panelDocentes = new Guna.UI2.WinForms.Guna2Panel();
            lbl_cantidadDocentes = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lbl_nombreDocentes = new Guna.UI2.WinForms.Guna2HtmlLabel();
            panelMaterias = new Guna.UI2.WinForms.Guna2Panel();
            lbl_cantidadMaterias = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lbl_nombreMaterias = new Guna.UI2.WinForms.Guna2HtmlLabel();
            panelExamenes = new Guna.UI2.WinForms.Guna2Panel();
            lbl_cantidadExamenes = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lbl_nombreExamenes = new Guna.UI2.WinForms.Guna2HtmlLabel();
            SuspendLayout();
            // 
            // lbl_usuario
            // 
            lbl_usuario.AutoSize = false;
            lbl_usuario.BackColor = Color.Transparent;
            lbl_usuario.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_usuario.ForeColor = Color.FromArgb(44, 62, 80);
            lbl_usuario.Location = new Point(0, 60);
            lbl_usuario.Name = "lbl_usuario";
            lbl_usuario.Size = new Size(1007, 60);
            lbl_usuario.TabIndex = 1;
            lbl_usuario.Text = "Bienvenido";
            // 
            // lbl_fecha
            // 
            lbl_fecha.AutoSize = false;
            lbl_fecha.BackColor = Color.Transparent;
            lbl_fecha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_fecha.ForeColor = Color.FromArgb(127, 140, 141);
            lbl_fecha.Location = new Point(0, 130);
            lbl_fecha.Name = "lbl_fecha";
            lbl_fecha.Size = new Size(1007, 30);
            lbl_fecha.TabIndex = 2;
            lbl_fecha.Text = "";
            // 
            // panelAlumnos
            // 
            panelAlumnos.BorderRadius = 15;
            panelAlumnos.Controls.Add(lbl_cantidadAlumnos);
            panelAlumnos.Controls.Add(lbl_nombreAlumnos);
            panelAlumnos.CustomizableEdges = customizableEdges1;
            panelAlumnos.FillColor = Color.FromArgb(52, 152, 219);
            panelAlumnos.Location = new Point(80, 280);
            panelAlumnos.Name = "panelAlumnos";
            panelAlumnos.ShadowDecoration.CustomizableEdges = customizableEdges2;
            panelAlumnos.Size = new Size(200, 120);
            panelAlumnos.TabIndex = 3;
            // 
            // lbl_cantidadAlumnos
            // 
            lbl_cantidadAlumnos.BackColor = Color.Transparent;
            lbl_cantidadAlumnos.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_cantidadAlumnos.ForeColor = Color.White;
            lbl_cantidadAlumnos.Location = new Point(20, 20);
            lbl_cantidadAlumnos.Name = "lbl_cantidadAlumnos";
            lbl_cantidadAlumnos.Size = new Size(80, 56);
            lbl_cantidadAlumnos.TabIndex = 0;
            lbl_cantidadAlumnos.Text = "0";
            // 
            // lbl_nombreAlumnos
            // 
            lbl_nombreAlumnos.BackColor = Color.Transparent;
            lbl_nombreAlumnos.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_nombreAlumnos.ForeColor = Color.White;
            lbl_nombreAlumnos.Location = new Point(20, 80);
            lbl_nombreAlumnos.Name = "lbl_nombreAlumnos";
            lbl_nombreAlumnos.Size = new Size(160, 29);
            lbl_nombreAlumnos.TabIndex = 1;
            lbl_nombreAlumnos.Text = "Alumnos";
            // 
            // panelDocentes
            // 
            panelDocentes.BorderRadius = 15;
            panelDocentes.Controls.Add(lbl_cantidadDocentes);
            panelDocentes.Controls.Add(lbl_nombreDocentes);
            panelDocentes.CustomizableEdges = customizableEdges3;
            panelDocentes.FillColor = Color.FromArgb(46, 204, 113);
            panelDocentes.Location = new Point(305, 280);
            panelDocentes.Name = "panelDocentes";
            panelDocentes.ShadowDecoration.CustomizableEdges = customizableEdges4;
            panelDocentes.Size = new Size(200, 120);
            panelDocentes.TabIndex = 4;
            // 
            // lbl_cantidadDocentes
            // 
            lbl_cantidadDocentes.BackColor = Color.Transparent;
            lbl_cantidadDocentes.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_cantidadDocentes.ForeColor = Color.White;
            lbl_cantidadDocentes.Location = new Point(20, 20);
            lbl_cantidadDocentes.Name = "lbl_cantidadDocentes";
            lbl_cantidadDocentes.Size = new Size(80, 56);
            lbl_cantidadDocentes.TabIndex = 0;
            lbl_cantidadDocentes.Text = "0";
            // 
            // lbl_nombreDocentes
            // 
            lbl_nombreDocentes.BackColor = Color.Transparent;
            lbl_nombreDocentes.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_nombreDocentes.ForeColor = Color.White;
            lbl_nombreDocentes.Location = new Point(20, 80);
            lbl_nombreDocentes.Name = "lbl_nombreDocentes";
            lbl_nombreDocentes.Size = new Size(160, 29);
            lbl_nombreDocentes.TabIndex = 1;
            lbl_nombreDocentes.Text = "Docentes";
            // 
            // panelMaterias
            // 
            panelMaterias.BorderRadius = 15;
            panelMaterias.Controls.Add(lbl_cantidadMaterias);
            panelMaterias.Controls.Add(lbl_nombreMaterias);
            panelMaterias.CustomizableEdges = customizableEdges5;
            panelMaterias.FillColor = Color.FromArgb(231, 76, 60);
            panelMaterias.Location = new Point(530, 280);
            panelMaterias.Name = "panelMaterias";
            panelMaterias.ShadowDecoration.CustomizableEdges = customizableEdges6;
            panelMaterias.Size = new Size(200, 120);
            panelMaterias.TabIndex = 5;
            // 
            // lbl_cantidadMaterias
            // 
            lbl_cantidadMaterias.BackColor = Color.Transparent;
            lbl_cantidadMaterias.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_cantidadMaterias.ForeColor = Color.White;
            lbl_cantidadMaterias.Location = new Point(20, 20);
            lbl_cantidadMaterias.Name = "lbl_cantidadMaterias";
            lbl_cantidadMaterias.Size = new Size(80, 56);
            lbl_cantidadMaterias.TabIndex = 0;
            lbl_cantidadMaterias.Text = "0";
            // 
            // lbl_nombreMaterias
            // 
            lbl_nombreMaterias.BackColor = Color.Transparent;
            lbl_nombreMaterias.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_nombreMaterias.ForeColor = Color.White;
            lbl_nombreMaterias.Location = new Point(20, 80);
            lbl_nombreMaterias.Name = "lbl_nombreMaterias";
            lbl_nombreMaterias.Size = new Size(160, 29);
            lbl_nombreMaterias.TabIndex = 1;
            lbl_nombreMaterias.Text = "Materias";
            // 
            // panelExamenes
            // 
            panelExamenes.BorderRadius = 15;
            panelExamenes.Controls.Add(lbl_cantidadExamenes);
            panelExamenes.Controls.Add(lbl_nombreExamenes);
            panelExamenes.CustomizableEdges = customizableEdges7;
            panelExamenes.FillColor = Color.FromArgb(243, 156, 18);
            panelExamenes.Location = new Point(755, 280);
            panelExamenes.Name = "panelExamenes";
            panelExamenes.ShadowDecoration.CustomizableEdges = customizableEdges8;
            panelExamenes.Size = new Size(200, 120);
            panelExamenes.TabIndex = 6;
            // 
            // lbl_cantidadExamenes
            // 
            lbl_cantidadExamenes.BackColor = Color.Transparent;
            lbl_cantidadExamenes.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_cantidadExamenes.ForeColor = Color.White;
            lbl_cantidadExamenes.Location = new Point(20, 20);
            lbl_cantidadExamenes.Name = "lbl_cantidadExamenes";
            lbl_cantidadExamenes.Size = new Size(80, 56);
            lbl_cantidadExamenes.TabIndex = 0;
            lbl_cantidadExamenes.Text = "0";
            // 
            // lbl_nombreExamenes
            // 
            lbl_nombreExamenes.BackColor = Color.Transparent;
            lbl_nombreExamenes.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_nombreExamenes.ForeColor = Color.White;
            lbl_nombreExamenes.Location = new Point(20, 80);
            lbl_nombreExamenes.Name = "lbl_nombreExamenes";
            lbl_nombreExamenes.Size = new Size(160, 29);
            lbl_nombreExamenes.TabIndex = 1;
            lbl_nombreExamenes.Text = "Exámenes";
            // 
            // UC_menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 250);
            Controls.Add(panelExamenes);
            Controls.Add(panelMaterias);
            Controls.Add(panelDocentes);
            Controls.Add(panelAlumnos);
            Controls.Add(lbl_fecha);
            Controls.Add(lbl_usuario);
            Name = "UC_menu";
            Size = new Size(1007, 661);
            Load += UC_menu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_usuario;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_fecha;
        private Guna.UI2.WinForms.Guna2Panel panelAlumnos;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_cantidadAlumnos;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_nombreAlumnos;
        private Guna.UI2.WinForms.Guna2Panel panelDocentes;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_cantidadDocentes;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_nombreDocentes;
        private Guna.UI2.WinForms.Guna2Panel panelMaterias;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_cantidadMaterias;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_nombreMaterias;
        private Guna.UI2.WinForms.Guna2Panel panelExamenes;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_cantidadExamenes;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_nombreExamenes;
    }
}
