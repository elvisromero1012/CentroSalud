namespace CentroSalud.UI
{
    partial class FrmPersonaInfo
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
            pnlPie = new Panel();
            btnCerrar = new Button();
            dgvInfo = new DataGridView();
            pnlEncabezado.SuspendLayout();
            pnlPie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInfo).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(0, 121, 107);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(982, 68);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(16, 0, 0, 0);
            lblTitulo.Size = new Size(982, 68);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "label1";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPie
            // 
            pnlPie.Controls.Add(btnCerrar);
            pnlPie.Dock = DockStyle.Bottom;
            pnlPie.Location = new Point(0, 377);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(982, 56);
            pnlPie.TabIndex = 1;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.BackColor = Color.FromArgb(84, 110, 122);
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 10F);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(870, 10);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 36);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // dgvInfo
            // 
            dgvInfo.AllowUserToAddRows = false;
            dgvInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInfo.Dock = DockStyle.Fill;
            dgvInfo.Location = new Point(0, 68);
            dgvInfo.Name = "dgvInfo";
            dgvInfo.ReadOnly = true;
            dgvInfo.RowHeadersWidth = 51;
            dgvInfo.Size = new Size(982, 309);
            dgvInfo.TabIndex = 2;
            // 
            // FrmPersonaInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 433);
            Controls.Add(dgvInfo);
            Controls.Add(pnlPie);
            Controls.Add(pnlEncabezado);
            MinimizeBox = false;
            Name = "FrmPersonaInfo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Información";
            Load += FrmPersonaInfo_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlPie.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Panel pnlPie;
        private Button btnCerrar;
        private DataGridView dgvInfo;
    }
}