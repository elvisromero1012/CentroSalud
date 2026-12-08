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

    private bool _guardando;   // evita que se ejecute Guardar dos veces a la vez

    private async void btnGuardar_Click(object sender, EventArgs e)
    {
        if (_guardando) return;
        _guardando = true;
        btnGuardar.Enabled = false;
        btnCancelar.Enabled = false;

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
            // Se muestra también el error real (InnerException), por ejemplo
            // "Cannot open database ..." o "server was not found"
            Exception raiz = ex;
            while (raiz.InnerException != null) raiz = raiz.InnerException;

            string mensaje = ReferenceEquals(raiz, ex)
                ? ex.Message
                : ex.Message + "\n\nDetalle: " + raiz.Message;

            MessageBox.Show(mensaje, "No se pudo guardar",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _guardando = false;
            if (!IsDisposed)
            {
                btnGuardar.Enabled = true;
                btnCancelar.Enabled = true;
            }
        }
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        Close();
    }
}