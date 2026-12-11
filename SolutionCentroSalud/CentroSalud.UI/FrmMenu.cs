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

        Idioma.Registrar(this, TextosDinamicos);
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
        MessageBox.Show(
            Idioma.T("Sistema de gestión del Centro de Salud") + "\n" +
            Idioma.T("Equipo IV - INF325 Programación Visual"),
            Idioma.T("Acerca de"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Textos que se arman por código (el resto lo traduce Idioma solo)
    private void TextosDinamicos()
    {
        lblEstado.Text = Idioma.T("Centro de Salud") + "  |  " + DateTime.Now.ToString("dd/MM/yyyy");
        mnuEspanol.Checked = Idioma.EsEspanol;      // marca el idioma activo
        mnuIngles.Checked = !Idioma.EsEspanol;
    }

    private void mnuEspanol_Click(object sender, EventArgs e)
    {
        Idioma.Cambiar("es");
    }

    private void mnuIngles_Click(object sender, EventArgs e)
    {
        Idioma.Cambiar("en");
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