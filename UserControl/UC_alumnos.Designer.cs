namespace SistemaSuperior
{
    partial class UC_alumnos
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_alumnos));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            btn_agregarAlumno = new Guna.UI2.WinForms.Guna2Button();
            btn_imprimir = new Guna.UI2.WinForms.Guna2Button();
            dgv_alumnos = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txt_buscarAlumno = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)dgv_alumnos).BeginInit();
            SuspendLayout();
            // 
            // btn_agregarAlumno
            // 
            btn_agregarAlumno.BorderRadius = 5;
            btn_agregarAlumno.CustomizableEdges = customizableEdges5;
            btn_agregarAlumno.DisabledState.BorderColor = Color.DarkGray;
            btn_agregarAlumno.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_agregarAlumno.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_agregarAlumno.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_agregarAlumno.FillColor = Color.RoyalBlue;
            btn_agregarAlumno.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_agregarAlumno.ForeColor = Color.White;
            btn_agregarAlumno.Location = new Point(812, 66);
            btn_agregarAlumno.Name = "btn_agregarAlumno";
            btn_agregarAlumno.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btn_agregarAlumno.Size = new Size(161, 52);
            btn_agregarAlumno.TabIndex = 22;
            btn_agregarAlumno.Text = "Agregar Alumno";
            btn_agregarAlumno.Click += btn_agregarAlumno_Click;
            // 
            // btn_imprimir
            // 
            btn_imprimir.BorderRadius = 5;
            btn_imprimir.CustomizableEdges = customizableEdges5;
            btn_imprimir.DisabledState.BorderColor = Color.DarkGray;
            btn_imprimir.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_imprimir.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_imprimir.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_imprimir.FillColor = Color.RoyalBlue;
            btn_imprimir.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_imprimir.ForeColor = Color.White;
            btn_imprimir.Location = new Point(701, 66);
            btn_imprimir.Name = "btn_imprimir";
            btn_imprimir.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btn_imprimir.Size = new Size(105, 52);
            btn_imprimir.TabIndex = 23;
            btn_imprimir.Text = "Imprimir";
            btn_imprimir.Click += btn_imprimir_Click;
            // 
            // dgv_alumnos
            // 
            dataGridViewCellStyle4.BackColor = Color.Silver;
            dgv_alumnos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgv_alumnos.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(25, 118, 210);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgv_alumnos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgv_alumnos.ColumnHeadersHeight = 36;
            dgv_alumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgv_alumnos.DefaultCellStyle = dataGridViewCellStyle6;
            dgv_alumnos.GridColor = Color.FromArgb(231, 229, 255);
            dgv_alumnos.Location = new Point(3, 131);
            dgv_alumnos.Name = "dgv_alumnos";
            dgv_alumnos.RowHeadersVisible = false;
            dgv_alumnos.RowHeadersWidth = 51;
            dgv_alumnos.Size = new Size(1001, 527);
            dgv_alumnos.TabIndex = 21;
            dgv_alumnos.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgv_alumnos.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgv_alumnos.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgv_alumnos.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgv_alumnos.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgv_alumnos.ThemeStyle.BackColor = Color.Gainsboro;
            dgv_alumnos.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgv_alumnos.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgv_alumnos.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv_alumnos.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgv_alumnos.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgv_alumnos.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv_alumnos.ThemeStyle.HeaderStyle.Height = 36;
            dgv_alumnos.ThemeStyle.ReadOnly = false;
            dgv_alumnos.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgv_alumnos.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_alumnos.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgv_alumnos.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgv_alumnos.ThemeStyle.RowsStyle.Height = 29;
            dgv_alumnos.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgv_alumnos.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(332, 12);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(314, 47);
            guna2HtmlLabel2.TabIndex = 20;
            guna2HtmlLabel2.Text = "Gestión de Alumnos";
            // 
            // txt_buscarAlumno
            // 
            txt_buscarAlumno.BorderColor = Color.DimGray;
            txt_buscarAlumno.BorderRadius = 5;
            txt_buscarAlumno.CustomizableEdges = customizableEdges7;
            txt_buscarAlumno.DefaultText = "";
            txt_buscarAlumno.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_buscarAlumno.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_buscarAlumno.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_buscarAlumno.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_buscarAlumno.FillColor = Color.WhiteSmoke;
            txt_buscarAlumno.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_buscarAlumno.Font = new Font("Segoe UI", 9F);
            txt_buscarAlumno.ForeColor = Color.DimGray;
            txt_buscarAlumno.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_buscarAlumno.IconLeft = (Image)resources.GetObject("txt_buscarAlumno.IconLeft");
            txt_buscarAlumno.Location = new Point(179, 66);
            txt_buscarAlumno.Margin = new Padding(3, 4, 3, 4);
            txt_buscarAlumno.Name = "txt_buscarAlumno";
            txt_buscarAlumno.PlaceholderForeColor = Color.DimGray;
            txt_buscarAlumno.PlaceholderText = "Buscar alumno";
            txt_buscarAlumno.SelectedText = "";
            txt_buscarAlumno.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txt_buscarAlumno.Size = new Size(516, 52);
            txt_buscarAlumno.TabIndex = 18;
            txt_buscarAlumno.TextChanged += txt_buscarAlumno_TextChanged;
            // 
            // UC_alumnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btn_imprimir);
            Controls.Add(btn_agregarAlumno);
            Controls.Add(dgv_alumnos);
            Controls.Add(guna2HtmlLabel2);
            Controls.Add(txt_buscarAlumno);
            Name = "UC_alumnos";
            Size = new Size(1007, 661);
            Load += UC_alumnos_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_alumnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button btn_agregarAlumno;
        private Guna.UI2.WinForms.Guna2Button btn_imprimir;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_alumnos;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2TextBox txt_buscarAlumno;
    }
}
