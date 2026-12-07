using CentroSalud.UI.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSalud.UI;

public partial class FrmMenu : Form
{
    public FrmMenu()
    {
        InitializeComponent();
        Tema.Aplicar(this);

        // Los valores vienen de appsettings.json
        Text = Program.Configuration["Settings:FormTitle"] ?? "Centro de Salud";
        bool maximizado = bool.TryParse(Program.Configuration["Settings:Maximized"], out bool valor) && valor;
        WindowState = maximizado ? FormWindowState.Maximized : FormWindowState.Normal;

        lblEstado.Text = "Centro de Salud  |  " + DateTime.Now.ToString("dd/MM/yyyy");

        // Fondo del área donde se abren las ventanas hijas
        foreach (Control control in Controls)
        {
            if (control is MdiClient cliente)
                cliente.BackColor = Tema.Fondo;
        }
    }

    private void mnuSalir_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void mnuEspecialidades_Click(object sender, EventArgs e)
    {
        AbrirHijo<FrmEspecialidad>();
    }

    private void mnuAcercaDe_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sistema de gestión del Centro de Salud\nEquipo IV - INF325 Programación Visual",
            "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Abre un formulario como ventana hija; si ya está abierto, solo lo trae al frente
    private void AbrirHijo<T>() where T : Form
    {
        foreach (Form hijo in MdiChildren)
        {
            if (hijo is T)
            {
                hijo.Activate();
                return;
            }
        }

        T formulario = Program.ServiceProvider.GetRequiredService<T>();
        formulario.MdiParent = this;
        formulario.Show();
    }
}
