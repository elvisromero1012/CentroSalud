using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;

namespace CentroSalud.UI;

public partial class FrmEspecialidadDetalle : Form
{
    private readonly IEspecialidadService _especialidadService;
    private readonly Especialidad? _modelo;

    public FrmEspecialidadDetalle(IEspecialidadService especialidadService, Especialidad? modelo)
    {
        InitializeComponent();
        _especialidadService = especialidadService;
        _modelo = modelo;

        Tema.Aplicar(this);
        Text = modelo == null ? "Agregar especialidad" : "Editar especialidad";
        lblTitulo.Text = Text;

        // Si es edición, se llenan los campos con los datos actuales
        if (modelo != null)
        {
            txtNombre.Text = modelo.Nombre;
            txtDescripcion.Text = modelo.Descripcion;
            chkActivo.Checked = modelo.Activo;
        }
    }

    private async void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            var especialidad = new Especialidad
            {
                IdEspecialidad = _modelo?.IdEspecialidad ?? 0,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                    ? null
                    : txtDescripcion.Text.Trim(),
                Activo = chkActivo.Checked
            };

            if (_modelo == null)
                await _especialidadService.CrearAsync(especialidad);
            else
                await _especialidadService.EditarAsync(especialidad);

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

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        Close();
    }
}