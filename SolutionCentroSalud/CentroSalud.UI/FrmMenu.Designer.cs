namespace CentroSalud.UI
{
    partial class FrmMenu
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
            menuPrincipal = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            gestiónToolStripMenuItem = new ToolStripMenuItem();
            mnuEspecialidades = new ToolStripMenuItem();
            mnuIdioma = new ToolStripMenuItem();
            mnuEspanol = new ToolStripMenuItem();
            mnuIngles = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            mnuAcercaDe = new ToolStripMenuItem();
            barraEstado = new StatusStrip();
            lblEstado = new ToolStripStatusLabel();
            menuPrincipal.SuspendLayout();
            barraEstado.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.BackColor = Color.White;
            menuPrincipal.Font = new Font("Segoe UI", 10F);
            menuPrincipal.ImageScalingSize = new Size(20, 20);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, gestiónToolStripMenuItem, mnuIdioma, ayudaToolStripMenuItem });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(1082, 31);
            menuPrincipal.TabIndex = 1;
            menuPrincipal.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuSalir });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(81, 27);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(126, 28);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;
            // 
            // gestiónToolStripMenuItem
            // 
            gestiónToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuEspecialidades });
            gestiónToolStripMenuItem.Name = "gestiónToolStripMenuItem";
            gestiónToolStripMenuItem.Size = new Size(82, 27);
            gestiónToolStripMenuItem.Text = "Gestión";
            // 
            // mnuEspecialidades
            // 
            mnuEspecialidades.Name = "mnuEspecialidades";
            mnuEspecialidades.Size = new Size(203, 28);
            mnuEspecialidades.Text = "Especialidades";
            mnuEspecialidades.Click += mnuEspecialidades_Click;
            // 
            // mnuIdioma
            // 
            mnuIdioma.DropDownItems.AddRange(new ToolStripItem[] { mnuEspanol, mnuIngles });
            mnuIdioma.Name = "mnuIdioma";
            mnuIdioma.Size = new Size(77, 27);
            mnuIdioma.Text = "Idioma";
            // 
            // mnuEspanol
            // 
            mnuEspanol.Name = "mnuEspanol";
            mnuEspanol.Click += mnuEspanol_Click;
            mnuEspanol.Size = new Size(224, 28);
            mnuEspanol.Text = "Español";
            // 
            // mnuIngles
            // 
            mnuIngles.Name = "mnuIngles";
            mnuIngles.Click += mnuIngles_Click;
            mnuIngles.Size = new Size(224, 28);
            mnuIngles.Text = "English";
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuAcercaDe });
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Size = new Size(72, 27);
            ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // mnuAcercaDe
            // 
            mnuAcercaDe.Name = "mnuAcercaDe";
            mnuAcercaDe.Size = new Size(169, 28);
            mnuAcercaDe.Text = "Acerca de";
            mnuAcercaDe.Click += mnuAcercaDe_Click;
            // 
            // barraEstado
            // 
            barraEstado.BackColor = Color.FromArgb(0, 89, 79);
            barraEstado.ImageScalingSize = new Size(20, 20);
            barraEstado.Items.AddRange(new ToolStripItem[] { lblEstado });
            barraEstado.Location = new Point(0, 627);
            barraEstado.Name = "barraEstado";
            barraEstado.Size = new Size(1082, 26);
            barraEstado.TabIndex = 2;
            barraEstado.Text = "statusStrip1";
            // 
            // lblEstado
            // 
            lblEstado.BackColor = Color.White;
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(115, 20);
            lblEstado.Text = "Centro de Salud";
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 653);
            Controls.Add(barraEstado);
            Controls.Add(menuPrincipal);
            IsMdiContainer = true;
            MainMenuStrip = menuPrincipal;
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Centro de Salud";
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            barraEstado.ResumeLayout(false);
            barraEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem mnuSalir;
        private ToolStripMenuItem gestiónToolStripMenuItem;
        private ToolStripMenuItem mnuEspecialidades;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private ToolStripMenuItem mnuAcercaDe;
        private StatusStrip barraEstado;
        private ToolStripStatusLabel lblEstado;
        private ToolStripMenuItem mnuIdioma;
        private ToolStripMenuItem mnuEspanol;
        private ToolStripMenuItem mnuIngles;
    }
}