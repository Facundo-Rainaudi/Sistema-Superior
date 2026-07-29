namespace SistemaSuperior
{
    partial class FormCargarNotas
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCargarNotas));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            txt_buscarAlumno = new Guna.UI2.WinForms.Guna2TextBox();
            dgv_cargarNotas = new Guna.UI2.WinForms.Guna2DataGridView();
            btn_guardarNotas = new Guna.UI2.WinForms.Guna2Button();
            guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_cargarNotas).BeginInit();
            SuspendLayout();
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(427, 23);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(288, 61);
            guna2HtmlLabel1.TabIndex = 6;
            guna2HtmlLabel1.Text = "Gestión Notas";
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = Color.WhiteSmoke;
            guna2Panel1.BorderRadius = 5;
            guna2Panel1.Controls.Add(txt_buscarAlumno);
            guna2Panel1.Controls.Add(dgv_cargarNotas);
            guna2Panel1.Controls.Add(btn_guardarNotas);
            guna2Panel1.CustomizableEdges = customizableEdges5;
            guna2Panel1.Location = new Point(2, 99);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2Panel1.Size = new Size(1183, 657);
            guna2Panel1.TabIndex = 9;
            // 
            // txt_buscarAlumno
            // 
            txt_buscarAlumno.BackColor = Color.White;
            txt_buscarAlumno.BorderColor = Color.DimGray;
            txt_buscarAlumno.BorderRadius = 5;
            txt_buscarAlumno.CustomizableEdges = customizableEdges1;
            txt_buscarAlumno.DefaultText = "";
            txt_buscarAlumno.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_buscarAlumno.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_buscarAlumno.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_buscarAlumno.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_buscarAlumno.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_buscarAlumno.Font = new Font("Segoe UI", 9F);
            txt_buscarAlumno.ForeColor = Color.Black;
            txt_buscarAlumno.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_buscarAlumno.IconLeft = (Image)resources.GetObject("txt_buscarAlumno.IconLeft");
            txt_buscarAlumno.Location = new Point(322, 50);
            txt_buscarAlumno.Margin = new Padding(3, 4, 3, 4);
            txt_buscarAlumno.Name = "txt_buscarAlumno";
            txt_buscarAlumno.PlaceholderForeColor = Color.DimGray;
            txt_buscarAlumno.PlaceholderText = "Buscar alumno";
            txt_buscarAlumno.SelectedText = "";
            txt_buscarAlumno.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txt_buscarAlumno.Size = new Size(510, 52);
            txt_buscarAlumno.TabIndex = 32;
            txt_buscarAlumno.TextChanged += txt_buscarAlumno_TextChanged;
            // 
            // dgv_cargarNotas
            // 
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgv_cargarNotas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(25, 118, 210);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgv_cargarNotas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgv_cargarNotas.ColumnHeadersHeight = 36;
            dgv_cargarNotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgv_cargarNotas.DefaultCellStyle = dataGridViewCellStyle3;
            dgv_cargarNotas.GridColor = Color.FromArgb(231, 229, 255);
            dgv_cargarNotas.Location = new Point(10, 132);
            dgv_cargarNotas.Name = "dgv_cargarNotas";
            dgv_cargarNotas.RowHeadersVisible = false;
            dgv_cargarNotas.RowHeadersWidth = 51;
            dgv_cargarNotas.Size = new Size(1158, 437);
            dgv_cargarNotas.TabIndex = 31;
            dgv_cargarNotas.CellValidating += dgv_cargarNotas_CellValidating;
            dgv_cargarNotas.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgv_cargarNotas.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgv_cargarNotas.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgv_cargarNotas.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgv_cargarNotas.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgv_cargarNotas.ThemeStyle.BackColor = Color.White;
            dgv_cargarNotas.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgv_cargarNotas.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgv_cargarNotas.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv_cargarNotas.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgv_cargarNotas.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgv_cargarNotas.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv_cargarNotas.ThemeStyle.HeaderStyle.Height = 36;
            dgv_cargarNotas.ThemeStyle.ReadOnly = false;
            dgv_cargarNotas.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgv_cargarNotas.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_cargarNotas.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgv_cargarNotas.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgv_cargarNotas.ThemeStyle.RowsStyle.Height = 29;
            dgv_cargarNotas.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgv_cargarNotas.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // btn_guardarNotas
            // 
            btn_guardarNotas.BorderRadius = 5;
            btn_guardarNotas.CustomizableEdges = customizableEdges3;
            btn_guardarNotas.DisabledState.BorderColor = Color.DarkGray;
            btn_guardarNotas.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_guardarNotas.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_guardarNotas.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_guardarNotas.FillColor = Color.FromArgb(22, 160, 133);
            btn_guardarNotas.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_guardarNotas.ForeColor = Color.White;
            btn_guardarNotas.Location = new Point(948, 592);
            btn_guardarNotas.Name = "btn_guardarNotas";
            btn_guardarNotas.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btn_guardarNotas.Size = new Size(220, 50);
            btn_guardarNotas.TabIndex = 30;
            btn_guardarNotas.Text = "Guardar notas";
            btn_guardarNotas.Click += btn_guardarNotas_Click;
            // 
            // FormCargarNotas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 753);
            Controls.Add(guna2Panel1);
            Controls.Add(guna2HtmlLabel1);
            Name = "FormCargarNotas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cargar Notas";
            Load += FormCargarNotas_Load;
            guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_cargarNotas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button btn_guardarNotas;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_cargarNotas;
        private Guna.UI2.WinForms.Guna2TextBox txt_buscarAlumno;
    }
}