using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;

namespace CentroSalud.UI;

public partial class FrmEspecialidadDetalle : Form
{
    private readonly IEspecialidadService _especialidadService;
    private Especialidad? _modelo;
    private int _agregadas;

    public FrmEspecialidadDetalle(IEspecialidadService especialidadService, Especialidad? modelo)
    {
        InitializeComponent();
        _especialidadService = especialidadService;
        _modelo = modelo;

        Tema.Aplicar(this);
        Text = modelo == null ? "Agregar especialidad" : "Editar especialidad";
        lblTitulo.Text = Text;

        cmbTipoPersona.Items.AddRange(new object[] { "Ninguno", "Médico", "Empleado", "Paciente" });
        cmbTipoPersona.SelectedIndex = 0;

        // Si es edición, se llenan los campos con los datos actuales
        if (modelo != null)
        {
            txtNombre.Text = modelo.Nombre;
            txtDescripcion.Text = modelo.Descripcion;
            chkActivo.Checked = modelo.Activo;
            cmbTipoPersona.SelectedItem = modelo.TipoPersona ?? "Ninguno";
            // El tipo solo se puede elegir mientras la ficha no tenga uno
            cmbTipoPersona.Enabled = modelo.TipoPersona == null;
        }

        ActualizarBoton();
    }

    private void ActualizarBoton()
    {
        bool hayTipo = cmbTipoPersona.SelectedIndex > 0;
        btnDatosPersona.Enabled = hayTipo;
        btnDatosPersona.Text = hayTipo
            ? "Agregar " + cmbTipoPersona.SelectedItem!.ToString()!.ToLower() + "..."
            : "Agregar persona...";
    }

    private void cmbTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        ActualizarBoton();
    }

    // Guarda la ficha (crea o edita). Si era nueva, la ventana pasa a modo edición.
    private async Task<Especialidad> GuardarFichaAsync()
    {
        string? tipo = cmbTipoPersona.SelectedIndex > 0
            ? cmbTipoPersona.SelectedItem!.ToString()
            : null;

        var ficha = new Especialidad
        {
            IdEspecialidad = _modelo?.IdEspecialidad ?? 0,
            Nombre = txtNombre.Text.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                ? null
                : txtDescripcion.Text.Trim(),
            Activo = chkActivo.Checked,
            TipoPersona = tipo
        };

        if (_modelo == null)
        {
            Especialidad creada = await _especialidadService.CrearAsync(ficha);
            _modelo = creada;
            Text = "Editar especialidad";
            lblTitulo.Text = Text;
            return creada;
        }

        await _especialidadService.EditarAsync(ficha);
        _modelo = ficha;
        return ficha;
    }

    private async void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            await GuardarFichaAsync();

            MessageBox.Show("Especialidad guardada con éxito.", "Centro de Salud",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            // El BLL lanza mensajes claros, por ejemplo "El nombre es obligatorio"
            MessageBox.Show(ex.Message, "No se pudo guardar",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnDatosPersona_Click(object sender, EventArgs e)
    {
        try
        {
            // La ficha tiene que existir antes de agregarle personas
            Especialidad ficha = await GuardarFichaAsync();
            cmbTipoPersona.Enabled = false;

            using var datos = new FrmPersonaDatos(ficha.TipoPersona!, ficha);
            if (datos.ShowDialog(this) == DialogResult.OK)
            {
                _agregadas++;
                lblResumen.Text = $"Agregado: {datos.Resumen} ({_agregadas} en esta sesión)";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "No se pudo continuar",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        Close();
    }
}