namespace SistemaSuperior
{
    partial class UC_docentes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_docentes));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            btn_agregarDocente = new Guna.UI2.WinForms.Guna2Button();
            btn_imprimir = new Guna.UI2.WinForms.Guna2Button();
            dgv_docentes = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txt_buscarDocente = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)dgv_docentes).BeginInit();
            SuspendLayout();
            // 
            // btn_agregarDocente
            // 
            btn_agregarDocente.BorderRadius = 5;
            btn_agregarDocente.CustomizableEdges = customizableEdges1;
            btn_agregarDocente.DisabledState.BorderColor = Color.DarkGray;
            btn_agregarDocente.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_agregarDocente.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_agregarDocente.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_agregarDocente.FillColor = Color.FromArgb(22, 160, 133);
            btn_agregarDocente.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_agregarDocente.ForeColor = Color.White;
            btn_agregarDocente.Location = new Point(826, 61);
            btn_agregarDocente.Name = "btn_agregarDocente";
            btn_agregarDocente.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btn_agregarDocente.Size = new Size(161, 52);
            btn_agregarDocente.TabIndex = 27;
            btn_agregarDocente.Text = "Agregar Docente";
            btn_agregarDocente.Click += btn_agregarDocente_Click;
            // 
            // btn_imprimir
            // 
            btn_imprimir.BorderRadius = 5;
            btn_imprimir.CustomizableEdges = customizableEdges1;
            btn_imprimir.DisabledState.BorderColor = Color.DarkGray;
            btn_imprimir.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_imprimir.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_imprimir.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_imprimir.FillColor = Color.FromArgb(22, 160, 133);
            btn_imprimir.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_imprimir.ForeColor = Color.White;
            btn_imprimir.Location = new Point(716, 61);
            btn_imprimir.Name = "btn_imprimir";
            btn_imprimir.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btn_imprimir.Size = new Size(104, 52);
            btn_imprimir.TabIndex = 28;
            btn_imprimir.Text = "Imprimir";
            btn_imprimir.Click += btn_imprimir_Click;
            // 
            // dgv_docentes
            // 
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgv_docentes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgv_docentes.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(25, 118, 210);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgv_docentes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgv_docentes.ColumnHeadersHeight = 36;
            dgv_docentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgv_docentes.DefaultCellStyle = dataGridViewCellStyle3;
            dgv_docentes.GridColor = Color.FromArgb(231, 229, 255);
            dgv_docentes.Location = new Point(3, 126);
            dgv_docentes.Name = "dgv_docentes";
            dgv_docentes.RowHeadersVisible = false;
            dgv_docentes.RowHeadersWidth = 51;
            dgv_docentes.Size = new Size(1001, 527);
            dgv_docentes.TabIndex = 26;
            dgv_docentes.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgv_docentes.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgv_docentes.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgv_docentes.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgv_docentes.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgv_docentes.ThemeStyle.BackColor = Color.Gainsboro;
            dgv_docentes.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgv_docentes.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgv_docentes.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv_docentes.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgv_docentes.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgv_docentes.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv_docentes.ThemeStyle.HeaderStyle.Height = 36;
            dgv_docentes.ThemeStyle.ReadOnly = false;
            dgv_docentes.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgv_docentes.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_docentes.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgv_docentes.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgv_docentes.ThemeStyle.RowsStyle.Height = 29;
            dgv_docentes.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgv_docentes.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(332, 7);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(321, 47);
            guna2HtmlLabel2.TabIndex = 25;
            guna2HtmlLabel2.Text = "Gestión de Docentes";
            // 
            // txt_buscarDocente
            // 
            txt_buscarDocente.BorderColor = Color.DimGray;
            txt_buscarDocente.BorderRadius = 5;
            txt_buscarDocente.CustomizableEdges = customizableEdges3;
            txt_buscarDocente.DefaultText = "";
            txt_buscarDocente.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_buscarDocente.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_buscarDocente.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_buscarDocente.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_buscarDocente.FillColor = Color.WhiteSmoke;
            txt_buscarDocente.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_buscarDocente.Font = new Font("Segoe UI", 9F);
            txt_buscarDocente.ForeColor = Color.DimGray;
            txt_buscarDocente.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_buscarDocente.IconLeft = (Image)resources.GetObject("txt_buscarDocente.IconLeft");
            txt_buscarDocente.Location = new Point(228, 61);
            txt_buscarDocente.Margin = new Padding(3, 4, 3, 4);
            txt_buscarDocente.Name = "txt_buscarDocente";
            txt_buscarDocente.PlaceholderForeColor = Color.DimGray;
            txt_buscarDocente.PlaceholderText = "Buscar docente";
            txt_buscarDocente.SelectedText = "";
            txt_buscarDocente.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txt_buscarDocente.Size = new Size(482, 52);
            txt_buscarDocente.TabIndex = 23;
            txt_buscarDocente.TextChanged += txt_buscarDocente_TextChanged;
            // 
            // UC_docentes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btn_imprimir);
            Controls.Add(btn_agregarDocente);
            Controls.Add(dgv_docentes);
            Controls.Add(guna2HtmlLabel2);
            Controls.Add(txt_buscarDocente);
            Name = "UC_docentes";
            Size = new Size(1007, 661);
            Load += UC_docentes_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_docentes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btn_agregarDocente;
        private Guna.UI2.WinForms.Guna2Button btn_imprimir;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_docentes;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2TextBox txt_buscarDocente;
    }
}
