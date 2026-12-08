namespace CentroSalud.UI
{
    partial class FrmEspecialidadDetalle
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
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblEstado = new Label();
            chkActivo = new CheckBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            lblTipoPersona = new Label();
            cmbTipoPersona = new ComboBox();
            btnDatosPersona = new Button();
            lblResumen = new Label();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(0, 121, 107);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(434, 68);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 16F);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(16, 0, 0, 0);
            lblTitulo.Size = new Size(434, 68);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Especialidad";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(24, 96);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(140, 92);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(270, 27);
            txtNombre.TabIndex = 2;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(24, 142);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(87, 20);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(140, 138);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(270, 90);
            txtDescripcion.TabIndex = 4;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(24, 411);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(54, 20);
            lblEstado.TabIndex = 5;
            lblEstado.Text = "Estado";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(140, 410);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(73, 24);
            chkActivo.TabIndex = 6;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(0, 121, 107);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(34, 456);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 36);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(84, 110, 122);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(163, 456);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 36);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblTipoPersona
            // 
            lblTipoPersona.AutoSize = true;
            lblTipoPersona.Location = new Point(12, 254);
            lblTipoPersona.Name = "lblTipoPersona";
            lblTipoPersona.Size = new Size(110, 20);
            lblTipoPersona.TabIndex = 9;
            lblTipoPersona.Text = "Registrar como";
            // 
            // cmbTipoPersona
            // 
            cmbTipoPersona.FormattingEnabled = true;
            cmbTipoPersona.Location = new Point(140, 251);
            cmbTipoPersona.Name = "cmbTipoPersona";
            cmbTipoPersona.Size = new Size(270, 28);
            cmbTipoPersona.TabIndex = 10;
            cmbTipoPersona.SelectedIndexChanged += cmbTipoPersona_SelectedIndexChanged;
            // 
            // btnDatosPersona
            // 
            btnDatosPersona.BackColor = Color.FromArgb(0, 89, 79);
            btnDatosPersona.Enabled = false;
            btnDatosPersona.FlatAppearance.BorderSize = 0;
            btnDatosPersona.FlatStyle = FlatStyle.Flat;
            btnDatosPersona.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDatosPersona.ForeColor = Color.White;
            btnDatosPersona.Location = new Point(140, 306);
            btnDatosPersona.Name = "btnDatosPersona";
            btnDatosPersona.Size = new Size(270, 34);
            btnDatosPersona.TabIndex = 11;
            btnDatosPersona.Text = "Agregar persona...";
            btnDatosPersona.UseVisualStyleBackColor = false;
            btnDatosPersona.Click += btnDatosPersona_Click;
            // 
            // lblResumen
            // 
            lblResumen.ForeColor = Color.FromArgb(96, 125, 139);
            lblResumen.Location = new Point(140, 370);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(270, 22);
            lblResumen.TabIndex = 12;
            lblResumen.Text = "(vacío)";
            // 
            // FrmEspecialidadDetalle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 515);
            Controls.Add(lblResumen);
            Controls.Add(btnDatosPersona);
            Controls.Add(cmbTipoPersona);
            Controls.Add(lblTipoPersona);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(chkActivo);
            Controls.Add(lblEstado);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEspecialidadDetalle";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Especialidad";
            pnlEncabezado.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblEstado;
        private CheckBox chkActivo;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblTipoPersona;
        private ComboBox cmbTipoPersona;
        private Button btnDatosPersona;
        private Label lblResumen;
    }
}