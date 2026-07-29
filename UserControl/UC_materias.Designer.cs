namespace SistemaSuperior
{
    partial class UC_materias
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_materias));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            btn_agregarMateria = new Guna.UI2.WinForms.Guna2Button();
            btn_imprimir = new Guna.UI2.WinForms.Guna2Button();
            dgv_materias = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txt_buscarMateria = new Guna.UI2.WinForms.Guna2TextBox();
            btn_cargarNotas = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)dgv_materias).BeginInit();
            SuspendLayout();
            // 
            // btn_agregarMateria
            // 
            btn_agregarMateria.BorderRadius = 5;
            btn_agregarMateria.CustomizableEdges = customizableEdges1;
            btn_agregarMateria.DisabledState.BorderColor = Color.DarkGray;
            btn_agregarMateria.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_agregarMateria.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_agregarMateria.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_agregarMateria.FillColor = Color.FromArgb(108, 92, 231);
            btn_agregarMateria.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_agregarMateria.ForeColor = Color.White;
            btn_agregarMateria.Location = new Point(699, 61);
            btn_agregarMateria.Name = "btn_agregarMateria";
            btn_agregarMateria.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btn_agregarMateria.Size = new Size(161, 52);
            btn_agregarMateria.TabIndex = 27;
            btn_agregarMateria.Text = "Agregar Materia";
            btn_agregarMateria.Click += btn_agregarMateria_Click;
            // 
            // btn_imprimir
            // 
            btn_imprimir.BorderRadius = 5;
            btn_imprimir.CustomizableEdges = customizableEdges1;
            btn_imprimir.DisabledState.BorderColor = Color.DarkGray;
            btn_imprimir.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_imprimir.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_imprimir.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_imprimir.FillColor = Color.FromArgb(108, 92, 231);
            btn_imprimir.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_imprimir.ForeColor = Color.White;
            btn_imprimir.Location = new Point(66, 61);
            btn_imprimir.Name = "btn_imprimir";
            btn_imprimir.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btn_imprimir.Size = new Size(104, 52);
            btn_imprimir.TabIndex = 30;
            btn_imprimir.Text = "Imprimir";
            btn_imprimir.Click += btn_imprimir_Click;
            // 
            // dgv_materias
            // 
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
            dgv_materias.Location = new Point(3, 126);
            dgv_materias.Name = "dgv_materias";
            dgv_materias.RowHeadersVisible = false;
            dgv_materias.RowHeadersWidth = 51;
            dgv_materias.Size = new Size(1001, 527);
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
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(332, 7);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(313, 47);
            guna2HtmlLabel2.TabIndex = 25;
            guna2HtmlLabel2.Text = "Gestión de Materias";
            // 
            // txt_buscarMateria
            // 
            txt_buscarMateria.BorderColor = Color.DimGray;
            txt_buscarMateria.BorderRadius = 5;
            txt_buscarMateria.CustomizableEdges = customizableEdges3;
            txt_buscarMateria.DefaultText = "";
            txt_buscarMateria.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_buscarMateria.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_buscarMateria.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_buscarMateria.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_buscarMateria.FillColor = Color.WhiteSmoke;
            txt_buscarMateria.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_buscarMateria.Font = new Font("Segoe UI", 9F);
            txt_buscarMateria.ForeColor = Color.DimGray;
            txt_buscarMateria.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_buscarMateria.IconLeft = (Image)resources.GetObject("txt_buscarMateria.IconLeft");
            txt_buscarMateria.Location = new Point(232, 61);
            txt_buscarMateria.Margin = new Padding(3, 4, 3, 4);
            txt_buscarMateria.Name = "txt_buscarMateria";
            txt_buscarMateria.PlaceholderForeColor = Color.DimGray;
            txt_buscarMateria.PlaceholderText = "Buscar materia";
            txt_buscarMateria.SelectedText = "";
            txt_buscarMateria.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txt_buscarMateria.Size = new Size(461, 52);
            txt_buscarMateria.TabIndex = 23;
            txt_buscarMateria.TextChanged += txt_buscarMateria_TextChanged;
            // 
            // btn_cargarNotas
            // 
            btn_cargarNotas.BorderRadius = 5;
            btn_cargarNotas.CustomizableEdges = customizableEdges5;
            btn_cargarNotas.DisabledState.BorderColor = Color.DarkGray;
            btn_cargarNotas.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_cargarNotas.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_cargarNotas.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_cargarNotas.FillColor = Color.FromArgb(108, 92, 231);
            btn_cargarNotas.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_cargarNotas.ForeColor = Color.White;
            btn_cargarNotas.Location = new Point(866, 61);
            btn_cargarNotas.Name = "btn_cargarNotas";
            btn_cargarNotas.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btn_cargarNotas.Size = new Size(128, 52);
            btn_cargarNotas.TabIndex = 29;
            btn_cargarNotas.Text = "Cargar notas";
            btn_cargarNotas.Click += btn_cargarNotas_Click;
            // 
            // UC_materias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_imprimir);
            Controls.Add(btn_cargarNotas);
            Controls.Add(btn_agregarMateria);
            Controls.Add(dgv_materias);
            Controls.Add(guna2HtmlLabel2);
            Controls.Add(txt_buscarMateria);
            Name = "UC_materias";
            Size = new Size(1007, 661);
            Load += UC_materias_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_materias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btn_agregarMateria;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_materias;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2TextBox txt_buscarMateria;
        private Guna.UI2.WinForms.Guna2Button btn_cargarNotas;
        private Guna.UI2.WinForms.Guna2Button btn_imprimir;
    }
}
