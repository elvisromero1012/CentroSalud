using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;

namespace CentroSalud.UI;

public partial class FrmEspecialidadDetalle : Form
{
    private readonly IEspecialidadService _especialidadService;
    private Especialidad? _modelo;
    private int _agregadas;
    private string? _ultimoNombre;

    // Tipos de ficha tal como se guardan en la base de datos (siempre en español)
    private static readonly string[] _tipos = { "Ninguno", "Médico", "Empleado", "Paciente" };

    public FrmEspecialidadDetalle(IEspecialidadService especialidadService, Especialidad? modelo)
    {
        InitializeComponent();
        _especialidadService = especialidadService;
        _modelo = modelo;

        Tema.Aplicar(this);

        // Si es edición, se llenan los campos con los datos actuales
        Idioma.LlenarCombo(cmbTipoPersona, _tipos);
        if (modelo != null)
        {
            txtNombre.Text = modelo.Nombre;
            txtDescripcion.Text = modelo.Descripcion;
            chkActivo.Checked = modelo.Activo;

            int posicion = Array.IndexOf(_tipos, modelo.TipoPersona);
            if (posicion > 0) cmbTipoPersona.SelectedIndex = posicion;

            // El tipo solo se puede elegir mientras la ficha no tenga uno
            cmbTipoPersona.Enabled = modelo.TipoPersona == null;
        }

        // La ventana se traduce sola y se vuelve a traducir cada vez que cambie el idioma
        Idioma.Registrar(this, TextosDinamicos);
    }

    private void TextosDinamicos()
    {
        Text = Idioma.T(_modelo == null ? "Agregar especialidad" : "Editar especialidad");
        lblTitulo.Text = Text;

        Idioma.LlenarCombo(cmbTipoPersona, _tipos);
        ActualizarBoton();

        if (_ultimoNombre != null)
            lblResumen.Text = string.Format(Idioma.T("Agregado: {0} ({1} en esta sesión)"), _ultimoNombre, _agregadas);
    }

    private void ActualizarBoton()
    {
        int indice = cmbTipoPersona.SelectedIndex;
        bool hayTipo = indice > 0;

        btnDatosPersona.Enabled = hayTipo;
        btnDatosPersona.Text = hayTipo
            ? Idioma.T("Agregar " + _tipos[indice].ToLower() + "...")
            : Idioma.T("Agregar persona...");
    }

    private void cmbTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        ActualizarBoton();
    }

    // Guarda la ficha (crea o edita). Si era nueva, la ventana pasa a modo edición.
    private async Task<Especialidad> GuardarFichaAsync()
    {
        int indice = cmbTipoPersona.SelectedIndex;

        var ficha = new Especialidad
        {
            IdEspecialidad = _modelo?.IdEspecialidad ?? 0,
            Nombre = txtNombre.Text.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                ? null
                : txtDescripcion.Text.Trim(),
            Activo = chkActivo.Checked,
            TipoPersona = indice > 0 ? _tipos[indice] : null
        };

        if (_modelo == null)
        {
            Especialidad creada = await _especialidadService.CrearAsync(ficha);
            _modelo = creada;
            TextosDinamicos();                  // el título pasa a "Editar especialidad"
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

            MessageBox.Show(Idioma.T("Especialidad guardada con éxito."), Idioma.T("Centro de Salud"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            // El BLL lanza mensajes claros, por ejemplo "El nombre es obligatorio"
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo guardar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnDatosPersona_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                throw new ArgumentException("El nombre de la especialidad es obligatorio.");

            // La ficha NO se guarda todavía: se guarda cuando la persona pulsa Aceptar.
            // Si la ficha es nueva y la persona falla, se borra para no dejar basura.
            bool fichaEraNueva = _modelo == null;
            string tipo = _tipos[cmbTipoPersona.SelectedIndex];

            using var datos = new FrmPersonaDatos(
                tipo,
                txtNombre.Text.Trim(),
                async () =>                                   // obtenerFicha
                {
                    Especialidad ficha = await GuardarFichaAsync();
                    cmbTipoPersona.Enabled = false;
                    return ficha;
                },
                async () =>                                   // deshacerFicha
                {
                    if (!fichaEraNueva || _modelo == null) return;
                    await _especialidadService.EliminarAsync(_modelo.IdEspecialidad);
                    _modelo = null;
                    cmbTipoPersona.Enabled = true;
                    TextosDinamicos();
                });

            if (datos.ShowDialog(this) == DialogResult.OK)
            {
                _agregadas++;
                _ultimoNombre = datos.Resumen;
                lblResumen.Text = string.Format(Idioma.T("Agregado: {0} ({1} en esta sesión)"),
                    _ultimoNombre, _agregadas);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo continuar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        Close();
    }
}
