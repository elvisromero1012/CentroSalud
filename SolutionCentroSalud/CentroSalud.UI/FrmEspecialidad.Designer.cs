namespace CentroSalud.UI
{
    partial class FrmEspecialidad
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
            pnlSuperior = new Panel();
            btnCargar = new Button();
            cmbFiltroTipo = new ComboBox();
            lblFiltro = new Label();
            btnAgregar = new Button();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            dgvEspecialidad = new DataGridView();
            pnlSuperior.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEspecialidad).BeginInit();
            SuspendLayout();
            // 
            // pnlSuperior
            // 
            pnlSuperior.Controls.Add(btnCargar);
            pnlSuperior.Controls.Add(cmbFiltroTipo);
            pnlSuperior.Controls.Add(lblFiltro);
            pnlSuperior.Controls.Add(btnAgregar);
            pnlSuperior.Controls.Add(pnlEncabezado);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(882, 124);
            pnlSuperior.TabIndex = 0;
            // 
            // btnCargar
            // 
            btnCargar.BackColor = Color.FromArgb(0, 89, 79);
            btnCargar.Cursor = Cursors.Hand;
            btnCargar.FlatAppearance.BorderSize = 0;
            btnCargar.FlatStyle = FlatStyle.Flat;
            btnCargar.Font = new Font("Segoe UI", 10F);
            btnCargar.ForeColor = Color.White;
            btnCargar.Location = new Point(510, 80);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(150, 36);
            btnCargar.TabIndex = 5;
            btnCargar.Text = "Cargar datos";
            btnCargar.UseVisualStyleBackColor = false;
            btnCargar.Click += btnCargar_Click;
            // 
            // cmbFiltroTipo
            // 
            cmbFiltroTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroTipo.FormattingEnabled = true;
            cmbFiltroTipo.Location = new Point(320, 86);
            cmbFiltroTipo.Name = "cmbFiltroTipo";
            cmbFiltroTipo.Size = new Size(170, 28);
            cmbFiltroTipo.TabIndex = 4;
            cmbFiltroTipo.SelectedIndexChanged += cmbFiltroTipo_SelectedIndexChanged;
            // 
            // lblFiltro
            // 
            lblFiltro.AutoSize = true;
            lblFiltro.Location = new Point(250, 90);
            lblFiltro.Name = "lblFiltro";
            lblFiltro.Size = new Size(63, 20);
            lblFiltro.TabIndex = 2;
            lblFiltro.Text = "Mostrar:";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(0, 121, 107);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(12, 80);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(210, 36);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "+ Agregar especialidad";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(0, 121, 107);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(882, 68);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI Variable Display", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(16, 0, 0, 0);
            lblTitulo.Size = new Size(882, 68);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Especialidades";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvEspecialidad
            // 
            dgvEspecialidad.AllowUserToAddRows = false;
            dgvEspecialidad.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEspecialidad.Dock = DockStyle.Fill;
            dgvEspecialidad.Location = new Point(0, 124);
            dgvEspecialidad.Name = "dgvEspecialidad";
            dgvEspecialidad.ReadOnly = true;
            dgvEspecialidad.RowHeadersWidth = 51;
            dgvEspecialidad.Size = new Size(882, 349);
            dgvEspecialidad.TabIndex = 1;
            dgvEspecialidad.CellClick += dgvEspecialidad_CellClick;
            // 
            // FrmEspecialidad
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 473);
            Controls.Add(dgvEspecialidad);
            Controls.Add(pnlSuperior);
            Name = "FrmEspecialidad";
            Text = "Especialidades";
            Load += FrmEspecialidad_Load;
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEspecialidad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSuperior;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Button btnAgregar;
        private DataGridView dgvEspecialidad;
        private Label lblFiltro;
        private ComboBox cmbFiltroTipo;
        private Button btnCargar;
    }
}