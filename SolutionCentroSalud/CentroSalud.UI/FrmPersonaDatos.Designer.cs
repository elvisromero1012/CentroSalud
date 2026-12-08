namespace CentroSalud.UI
{
    partial class FrmPersonaDatos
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
            lblNombres = new Label();
            lblApellidos = new Label();
            lblNif = new Label();
            lblNss = new Label();
            lblTelefono = new Label();
            lblDireccion = new Label();
            lblPoblacion = new Label();
            lblProvincia = new Label();
            lblCodigoPostal = new Label();
            lblColegiado = new Label();
            lblCategoria = new Label();
            lblTipoMedico = new Label();
            lblDepartamento = new Label();
            lblNacimiento = new Label();
            lblIngreso = new Label();
            lblMedico = new Label();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtNif = new TextBox();
            txtNss = new TextBox();
            txtTelefono = new TextBox();
            txtDireccion = new TextBox();
            txtPoblacion = new TextBox();
            txtProvincia = new TextBox();
            txtCodigoPostal = new TextBox();
            txtColegiado = new TextBox();
            cmbTipoMedico = new ComboBox();
            cmbCategoria = new ComboBox();
            cmbMedico = new ComboBox();
            cmbDepartamento = new ComboBox();
            dtpIngreso = new DateTimePicker();
            dtpNacimiento = new DateTimePicker();
            btnAceptar = new Button();
            btnCancelar = new Button();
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
            pnlEncabezado.Size = new Size(767, 68);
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
            lblTitulo.Size = new Size(767, 68);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Datos";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(46, 108);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(70, 20);
            lblNombres.TabIndex = 1;
            lblNombres.Text = "Nombres";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(46, 158);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(72, 20);
            lblApellidos.TabIndex = 2;
            lblApellidos.Text = "Apellidos";
            // 
            // lblNif
            // 
            lblNif.AutoSize = true;
            lblNif.Location = new Point(46, 206);
            lblNif.Name = "lblNif";
            lblNif.Size = new Size(91, 20);
            lblNif.TabIndex = 3;
            lblNif.Text = "NIF / Cédula";
            // 
            // lblNss
            // 
            lblNss.AutoSize = true;
            lblNss.Location = new Point(46, 252);
            lblNss.Name = "lblNss";
            lblNss.Size = new Size(138, 20);
            lblNss.TabIndex = 4;
            lblNss.Text = "Nº seguridad social";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(46, 302);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(67, 20);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "Teléfono";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(46, 355);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(72, 20);
            lblDireccion.TabIndex = 6;
            lblDireccion.Text = "Dirección";
            // 
            // lblPoblacion
            // 
            lblPoblacion.AutoSize = true;
            lblPoblacion.Location = new Point(46, 403);
            lblPoblacion.Name = "lblPoblacion";
            lblPoblacion.Size = new Size(74, 20);
            lblPoblacion.TabIndex = 7;
            lblPoblacion.Text = "Población";
            // 
            // lblProvincia
            // 
            lblProvincia.AutoSize = true;
            lblProvincia.Location = new Point(46, 447);
            lblProvincia.Name = "lblProvincia";
            lblProvincia.Size = new Size(69, 20);
            lblProvincia.TabIndex = 8;
            lblProvincia.Text = "Provincia";
            // 
            // lblCodigoPostal
            // 
            lblCodigoPostal.AutoSize = true;
            lblCodigoPostal.Location = new Point(46, 491);
            lblCodigoPostal.Name = "lblCodigoPostal";
            lblCodigoPostal.Size = new Size(103, 20);
            lblCodigoPostal.TabIndex = 9;
            lblCodigoPostal.Text = "Código postal";
            // 
            // lblColegiado
            // 
            lblColegiado.AutoSize = true;
            lblColegiado.Location = new Point(46, 540);
            lblColegiado.Name = "lblColegiado";
            lblColegiado.Size = new Size(97, 20);
            lblColegiado.TabIndex = 10;
            lblColegiado.Text = "Nº colegiado";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(436, 162);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(74, 20);
            lblCategoria.TabIndex = 11;
            lblCategoria.Text = "Categoría";
            // 
            // lblTipoMedico
            // 
            lblTipoMedico.AutoSize = true;
            lblTipoMedico.Location = new Point(416, 108);
            lblTipoMedico.Name = "lblTipoMedico";
            lblTipoMedico.Size = new Size(114, 20);
            lblTipoMedico.TabIndex = 12;
            lblTipoMedico.Text = "Tipo de médico";
            // 
            // lblDepartamento
            // 
            lblDepartamento.AutoSize = true;
            lblDepartamento.Location = new Point(424, 210);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(106, 20);
            lblDepartamento.TabIndex = 13;
            lblDepartamento.Text = "Departamento";
            // 
            // lblNacimiento
            // 
            lblNacimiento.AutoSize = true;
            lblNacimiento.Location = new Point(490, 410);
            lblNacimiento.Name = "lblNacimiento";
            lblNacimiento.Size = new Size(146, 20);
            lblNacimiento.TabIndex = 14;
            lblNacimiento.Text = "Fecha de nacimiento";
            // 
            // lblIngreso
            // 
            lblIngreso.AutoSize = true;
            lblIngreso.Location = new Point(503, 320);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new Size(121, 20);
            lblIngreso.TabIndex = 15;
            lblIngreso.Text = "Fecha de ingreso";
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(416, 259);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(124, 20);
            lblMedico.TabIndex = 16;
            lblMedico.Text = "Médico asignado";
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(205, 108);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(125, 27);
            txtNombres.TabIndex = 17;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(205, 155);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(125, 27);
            txtApellidos.TabIndex = 18;
            // 
            // txtNif
            // 
            txtNif.Location = new Point(205, 203);
            txtNif.Name = "txtNif";
            txtNif.Size = new Size(125, 27);
            txtNif.TabIndex = 19;
            // 
            // txtNss
            // 
            txtNss.Location = new Point(205, 252);
            txtNss.Name = "txtNss";
            txtNss.Size = new Size(125, 27);
            txtNss.TabIndex = 20;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(205, 302);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 21;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(205, 355);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(125, 27);
            txtDireccion.TabIndex = 22;
            // 
            // txtPoblacion
            // 
            txtPoblacion.Location = new Point(205, 403);
            txtPoblacion.Name = "txtPoblacion";
            txtPoblacion.Size = new Size(125, 27);
            txtPoblacion.TabIndex = 23;
            // 
            // txtProvincia
            // 
            txtProvincia.Location = new Point(205, 447);
            txtProvincia.Name = "txtProvincia";
            txtProvincia.Size = new Size(125, 27);
            txtProvincia.TabIndex = 24;
            // 
            // txtCodigoPostal
            // 
            txtCodigoPostal.Location = new Point(205, 491);
            txtCodigoPostal.Name = "txtCodigoPostal";
            txtCodigoPostal.Size = new Size(125, 27);
            txtCodigoPostal.TabIndex = 25;
            // 
            // txtColegiado
            // 
            txtColegiado.Location = new Point(205, 540);
            txtColegiado.Name = "txtColegiado";
            txtColegiado.Size = new Size(125, 27);
            txtColegiado.TabIndex = 26;
            // 
            // cmbTipoMedico
            // 
            cmbTipoMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoMedico.FormattingEnabled = true;
            cmbTipoMedico.Location = new Point(579, 105);
            cmbTipoMedico.Name = "cmbTipoMedico";
            cmbTipoMedico.Size = new Size(151, 28);
            cmbTipoMedico.TabIndex = 27;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(579, 158);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(151, 28);
            cmbCategoria.TabIndex = 28;
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(579, 259);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(151, 28);
            cmbMedico.TabIndex = 29;
            // 
            // cmbDepartamento
            // 
            cmbDepartamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartamento.FormattingEnabled = true;
            cmbDepartamento.Location = new Point(579, 210);
            cmbDepartamento.Name = "cmbDepartamento";
            cmbDepartamento.Size = new Size(151, 28);
            cmbDepartamento.TabIndex = 30;
            // 
            // dtpIngreso
            // 
            dtpIngreso.Format = DateTimePickerFormat.Short;
            dtpIngreso.Location = new Point(436, 355);
            dtpIngreso.Name = "dtpIngreso";
            dtpIngreso.Size = new Size(250, 27);
            dtpIngreso.TabIndex = 31;
            // 
            // dtpNacimiento
            // 
            dtpNacimiento.Format = DateTimePickerFormat.Short;
            dtpNacimiento.Location = new Point(436, 447);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(250, 27);
            dtpNacimiento.TabIndex = 32;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(0, 121, 107);
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(436, 524);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(110, 36);
            btnAceptar.TabIndex = 33;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(84, 110, 122);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(579, 524);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 36);
            btnCancelar.TabIndex = 34;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmPersonaDatos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(767, 593);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(dtpNacimiento);
            Controls.Add(dtpIngreso);
            Controls.Add(cmbDepartamento);
            Controls.Add(cmbMedico);
            Controls.Add(cmbCategoria);
            Controls.Add(cmbTipoMedico);
            Controls.Add(txtColegiado);
            Controls.Add(txtCodigoPostal);
            Controls.Add(txtProvincia);
            Controls.Add(txtPoblacion);
            Controls.Add(txtDireccion);
            Controls.Add(txtTelefono);
            Controls.Add(txtNss);
            Controls.Add(txtNif);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(lblMedico);
            Controls.Add(lblIngreso);
            Controls.Add(lblNacimiento);
            Controls.Add(lblDepartamento);
            Controls.Add(lblTipoMedico);
            Controls.Add(lblCategoria);
            Controls.Add(lblColegiado);
            Controls.Add(lblCodigoPostal);
            Controls.Add(lblProvincia);
            Controls.Add(lblPoblacion);
            Controls.Add(lblDireccion);
            Controls.Add(lblTelefono);
            Controls.Add(lblNss);
            Controls.Add(lblNif);
            Controls.Add(lblApellidos);
            Controls.Add(lblNombres);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPersonaDatos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Datos de la persona";
            Load += FrmPersonaDatos_Load;
            pnlEncabezado.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblNombres;
        private Label lblApellidos;
        private Label lblNif;
        private Label lblNss;
        private Label lblTelefono;
        private Label lblDireccion;
        private Label lblPoblacion;
        private Label lblProvincia;
        private Label lblCodigoPostal;
        private Label lblColegiado;
        private Label lblCategoria;
        private Label lblTipoMedico;
        private Label lblDepartamento;
        private Label lblNacimiento;
        private Label lblIngreso;
        private Label lblMedico;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtNif;
        private TextBox txtNss;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private TextBox txtPoblacion;
        private TextBox txtProvincia;
        private TextBox txtCodigoPostal;
        private TextBox txtColegiado;
        private ComboBox cmbTipoMedico;
        private ComboBox cmbCategoria;
        private ComboBox cmbMedico;
        private ComboBox cmbDepartamento;
        private DateTimePicker dtpIngreso;
        private DateTimePicker dtpNacimiento;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}