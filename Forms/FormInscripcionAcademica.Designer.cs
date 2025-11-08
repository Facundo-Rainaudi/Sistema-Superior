namespace SistemaSuperior
{
    partial class FormInscripcionAcademica
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInscripcionAcademica));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            dgv_materias = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            dtp_fechaInscripcion = new Guna.UI2.WinForms.Guna2HtmlLabel();
            dtp_inscripcion = new Guna.UI2.WinForms.Guna2DateTimePicker();
            guna2ImageCheckBox1 = new Guna.UI2.WinForms.Guna2ImageCheckBox();
            cbx_carrera = new Guna.UI2.WinForms.Guna2ComboBox();
            cbx_anio = new Guna.UI2.WinForms.Guna2ComboBox();
            guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btn_guardarInscripcion = new Guna.UI2.WinForms.Guna2Button();
            btn_seleccionarTodas = new Guna.UI2.WinForms.Guna2Button();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lbl_alumno = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ((System.ComponentModel.ISupportInitialize)dgv_materias).BeginInit();
            guna2GroupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_materias
            // 
            dgv_materias.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgv_materias.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgv_materias.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(25, 118, 210);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgv_materias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgv_materias.ColumnHeadersHeight = 36;
            dgv_materias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgv_materias.DefaultCellStyle = dataGridViewCellStyle3;
            dgv_materias.GridColor = Color.FromArgb(231, 229, 255);
            dgv_materias.Location = new Point(12, 231);
            dgv_materias.Name = "dgv_materias";
            dgv_materias.RowHeadersVisible = false;
            dgv_materias.RowHeadersWidth = 51;
            dgv_materias.Size = new Size(1158, 454);
            dgv_materias.TabIndex = 26;
            dgv_materias.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgv_materias.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgv_materias.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgv_materias.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgv_materias.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgv_materias.ThemeStyle.BackColor = Color.Gainsboro;
            dgv_materias.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgv_materias.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgv_materias.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv_materias.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgv_materias.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgv_materias.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv_materias.ThemeStyle.HeaderStyle.Height = 36;
            dgv_materias.ThemeStyle.ReadOnly = false;
            dgv_materias.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgv_materias.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_materias.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgv_materias.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgv_materias.ThemeStyle.RowsStyle.Height = 29;
            dgv_materias.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgv_materias.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // guna2GroupBox1
            // 
            guna2GroupBox1.BackColor = Color.White;
            guna2GroupBox1.BorderRadius = 5;
            guna2GroupBox1.Controls.Add(dtp_fechaInscripcion);
            guna2GroupBox1.Controls.Add(dtp_inscripcion);
            guna2GroupBox1.Controls.Add(guna2ImageCheckBox1);
            guna2GroupBox1.Controls.Add(cbx_carrera);
            guna2GroupBox1.Controls.Add(cbx_anio);
            guna2GroupBox1.Controls.Add(guna2HtmlLabel5);
            guna2GroupBox1.Controls.Add(guna2HtmlLabel4);
            guna2GroupBox1.CustomBorderColor = Color.WhiteSmoke;
            guna2GroupBox1.CustomizableEdges = customizableEdges8;
            guna2GroupBox1.FillColor = Color.WhiteSmoke;
            guna2GroupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2GroupBox1.ForeColor = Color.Black;
            guna2GroupBox1.Location = new Point(12, 80);
            guna2GroupBox1.Name = "guna2GroupBox1";
            guna2GroupBox1.ShadowDecoration.CustomizableEdges = customizableEdges9;
            guna2GroupBox1.Size = new Size(1158, 100);
            guna2GroupBox1.TabIndex = 27;
            guna2GroupBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // dtp_fechaInscripcion
            // 
            dtp_fechaInscripcion.BackColor = Color.Transparent;
            dtp_fechaInscripcion.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtp_fechaInscripcion.Location = new Point(669, 20);
            dtp_fechaInscripcion.Name = "dtp_fechaInscripcion";
            dtp_fechaInscripcion.Size = new Size(179, 30);
            dtp_fechaInscripcion.TabIndex = 13;
            dtp_fechaInscripcion.Text = "Fecha de inscripción";
            // 
            // dtp_inscripcion
            // 
            dtp_inscripcion.BorderColor = Color.DimGray;
            dtp_inscripcion.BorderRadius = 5;
            dtp_inscripcion.Checked = true;
            dtp_inscripcion.CustomizableEdges = customizableEdges1;
            dtp_inscripcion.FillColor = Color.White;
            dtp_inscripcion.Font = new Font("Segoe UI", 9F);
            dtp_inscripcion.Format = DateTimePickerFormat.Short;
            dtp_inscripcion.Location = new Point(669, 56);
            dtp_inscripcion.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtp_inscripcion.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtp_inscripcion.Name = "dtp_inscripcion";
            dtp_inscripcion.ShadowDecoration.CustomizableEdges = customizableEdges2;
            dtp_inscripcion.Size = new Size(179, 36);
            dtp_inscripcion.TabIndex = 12;
            dtp_inscripcion.Value = new DateTime(2025, 10, 7, 19, 4, 58, 9);
            // 
            // guna2ImageCheckBox1
            // 
            guna2ImageCheckBox1.CheckedState.Image = (Image)resources.GetObject("resource.Image");
            guna2ImageCheckBox1.Image = (Image)resources.GetObject("guna2ImageCheckBox1.Image");
            guna2ImageCheckBox1.ImageOffset = new Point(0, 0);
            guna2ImageCheckBox1.ImageRotate = 0F;
            guna2ImageCheckBox1.ImageSize = new Size(130, 100);
            guna2ImageCheckBox1.Location = new Point(1058, 0);
            guna2ImageCheckBox1.Name = "guna2ImageCheckBox1";
            guna2ImageCheckBox1.ShadowDecoration.CustomizableEdges = customizableEdges3;
            guna2ImageCheckBox1.Size = new Size(100, 100);
            guna2ImageCheckBox1.TabIndex = 11;
            // 
            // cbx_carrera
            // 
            cbx_carrera.BackColor = Color.Transparent;
            cbx_carrera.BorderColor = Color.DimGray;
            cbx_carrera.BorderRadius = 5;
            cbx_carrera.CustomizableEdges = customizableEdges4;
            cbx_carrera.DrawMode = DrawMode.OwnerDrawFixed;
            cbx_carrera.DropDownStyle = ComboBoxStyle.DropDownList;
            cbx_carrera.FocusedColor = Color.FromArgb(94, 148, 255);
            cbx_carrera.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cbx_carrera.Font = new Font("Segoe UI", 10F);
            cbx_carrera.ForeColor = Color.Black;
            cbx_carrera.ItemHeight = 30;
            cbx_carrera.Location = new Point(20, 56);
            cbx_carrera.Name = "cbx_carrera";
            cbx_carrera.ShadowDecoration.CustomizableEdges = customizableEdges5;
            cbx_carrera.Size = new Size(524, 36);
            cbx_carrera.TabIndex = 6;
            // 
            // cbx_anio
            // 
            cbx_anio.BackColor = Color.Transparent;
            cbx_anio.BorderColor = Color.DimGray;
            cbx_anio.BorderRadius = 5;
            cbx_anio.CustomizableEdges = customizableEdges6;
            cbx_anio.DrawMode = DrawMode.OwnerDrawFixed;
            cbx_anio.DropDownStyle = ComboBoxStyle.DropDownList;
            cbx_anio.FocusedColor = Color.FromArgb(94, 148, 255);
            cbx_anio.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cbx_anio.Font = new Font("Segoe UI", 10F);
            cbx_anio.ForeColor = Color.Black;
            cbx_anio.ItemHeight = 30;
            cbx_anio.Location = new Point(550, 56);
            cbx_anio.Name = "cbx_anio";
            cbx_anio.ShadowDecoration.CustomizableEdges = customizableEdges7;
            cbx_anio.Size = new Size(113, 36);
            cbx_anio.TabIndex = 5;
            // 
            // guna2HtmlLabel5
            // 
            guna2HtmlLabel5.BackColor = Color.Transparent;
            guna2HtmlLabel5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel5.Location = new Point(550, 20);
            guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            guna2HtmlLabel5.Size = new Size(39, 30);
            guna2HtmlLabel5.TabIndex = 2;
            guna2HtmlLabel5.Text = "Año";
            // 
            // guna2HtmlLabel4
            // 
            guna2HtmlLabel4.BackColor = Color.Transparent;
            guna2HtmlLabel4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel4.Location = new Point(20, 20);
            guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            guna2HtmlLabel4.Size = new Size(66, 30);
            guna2HtmlLabel4.TabIndex = 1;
            guna2HtmlLabel4.Text = "Carrera";
            // 
            // guna2HtmlLabel3
            // 
            guna2HtmlLabel3.BackColor = Color.Transparent;
            guna2HtmlLabel3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel3.Location = new Point(12, 186);
            guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            guna2HtmlLabel3.Size = new Size(116, 39);
            guna2HtmlLabel3.TabIndex = 28;
            guna2HtmlLabel3.Text = "Materias";
            // 
            // btn_guardarInscripcion
            // 
            btn_guardarInscripcion.BorderRadius = 5;
            btn_guardarInscripcion.CustomizableEdges = customizableEdges10;
            btn_guardarInscripcion.DisabledState.BorderColor = Color.DarkGray;
            btn_guardarInscripcion.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_guardarInscripcion.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_guardarInscripcion.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_guardarInscripcion.FillColor = Color.FromArgb(22, 160, 133);
            btn_guardarInscripcion.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_guardarInscripcion.ForeColor = Color.White;
            btn_guardarInscripcion.Location = new Point(950, 691);
            btn_guardarInscripcion.Name = "btn_guardarInscripcion";
            btn_guardarInscripcion.ShadowDecoration.CustomizableEdges = customizableEdges11;
            btn_guardarInscripcion.Size = new Size(220, 50);
            btn_guardarInscripcion.TabIndex = 29;
            btn_guardarInscripcion.Text = "Guardar Inscripción";
            btn_guardarInscripcion.Click += btn_guardarInscripcion_Click;
            // 
            // btn_seleccionarTodas
            // 
            btn_seleccionarTodas.BorderRadius = 5;
            btn_seleccionarTodas.CustomizableEdges = customizableEdges12;
            btn_seleccionarTodas.DisabledState.BorderColor = Color.DarkGray;
            btn_seleccionarTodas.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_seleccionarTodas.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_seleccionarTodas.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_seleccionarTodas.FillColor = Color.Silver;
            btn_seleccionarTodas.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_seleccionarTodas.ForeColor = Color.Black;
            btn_seleccionarTodas.Location = new Point(739, 691);
            btn_seleccionarTodas.Name = "btn_seleccionarTodas";
            btn_seleccionarTodas.ShadowDecoration.CustomizableEdges = customizableEdges13;
            btn_seleccionarTodas.Size = new Size(205, 50);
            btn_seleccionarTodas.TabIndex = 33;
            btn_seleccionarTodas.Text = "Seleccionar todas";
            btn_seleccionarTodas.Click += btn_seleccionarTodas_Click;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(32, 20);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(370, 47);
            guna2HtmlLabel1.TabIndex = 0;
            guna2HtmlLabel1.Text = "Inscripción Académica - ";
            // 
            // lbl_alumno
            // 
            lbl_alumno.BackColor = Color.Transparent;
            lbl_alumno.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_alumno.Location = new Point(408, 20);
            lbl_alumno.Name = "lbl_alumno";
            lbl_alumno.Size = new Size(120, 47);
            lbl_alumno.TabIndex = 34;
            lbl_alumno.Text = "alumno";
            // 
            // FormInscripcionAcademica
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 753);
            Controls.Add(lbl_alumno);
            Controls.Add(btn_seleccionarTodas);
            Controls.Add(btn_guardarInscripcion);
            Controls.Add(guna2HtmlLabel3);
            Controls.Add(guna2GroupBox1);
            Controls.Add(dgv_materias);
            Controls.Add(guna2HtmlLabel1);
            MaximizeBox = false;
            Name = "FormInscripcionAcademica";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inscripción Académica";
            Load += FormInscripcionAcademica_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_materias).EndInit();
            guna2GroupBox1.ResumeLayout(false);
            guna2GroupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Guna.UI2.WinForms.Guna2DataGridView dgv_materias;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2ComboBox cbx_carrera;
        private Guna.UI2.WinForms.Guna2ComboBox cbx_anio;
        private Guna.UI2.WinForms.Guna2Button btn_guardarInscripcion;
        private Guna.UI2.WinForms.Guna2ImageCheckBox guna2ImageCheckBox1;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtp_inscripcion;
        private Guna.UI2.WinForms.Guna2HtmlLabel dtp_fechaInscripcion;
        private Guna.UI2.WinForms.Guna2Button btn_seleccionarTodas;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_alumno;
    }
}