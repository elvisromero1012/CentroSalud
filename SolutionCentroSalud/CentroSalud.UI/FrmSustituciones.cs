using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;

namespace CentroSalud.UI;

// Ventana armada por código (sin Designer). Muestra las altas y bajas de un médico sustituto.
public class FrmSustituciones : Form
{
    private readonly IMedicoService _medicoService;
    private readonly ISustitucionService _sustitucionService;

    private readonly ComboBox cmbMedico = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 340 };
    private readonly Label lblSituacion = new() { AutoSize = true, Margin = new Padding(16, 8, 3, 3) };
    private readonly DataGridView dgvSustituciones = new();
    private readonly DateTimePicker dtpFecha = new()
    {
        Format = DateTimePickerFormat.Short,
        Width = 120,
        Value = DateTime.Today
    };
    private readonly Button btnAlta = Tema.CrearBoton("Dar de alta", Tema.Primario);
    private readonly Button btnBaja = Tema.CrearBoton("Dar de baja", Tema.Gris);
    private readonly Button btnEliminar = Tema.CrearBoton("Eliminar", Tema.Peligro);

    private List<Sustitucion> _lista = new();
    private Sustitucion? _actual;          // la sustitución en curso (null si no hay)
    private bool _hayMedicos;
    private bool _cargando;

    public FrmSustituciones(IMedicoService medicoService, ISustitucionService sustitucionService)
    {
        _medicoService = medicoService;
        _sustitucionService = sustitucionService;

        Text = "Sustituciones";
        Size = new Size(860, 560);
        MinimumSize = new Size(720, 420);
        Tema.Aplicar(this);

        Tema.EstilizarGrid(dgvSustituciones);
        dgvSustituciones.Dock = DockStyle.Fill;
        dgvSustituciones.Columns.Add("dgvNumero", "Nº");
        dgvSustituciones.Columns.Add("dgvAlta", "Fecha de alta");
        dgvSustituciones.Columns.Add("dgvBaja", "Fecha de baja");
        dgvSustituciones.Columns.Add("dgvEstado", "Estado");

        var panelMedico = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(12, 10, 12, 4)
        };
        panelMedico.Controls.Add(new Label { Text = "Médico sustituto:", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        panelMedico.Controls.Add(cmbMedico);
        panelMedico.Controls.Add(lblSituacion);

        var panelEdicion = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Tema.Superficie
        };
        panelEdicion.Controls.Add(new Label { Text = "Fecha:", AutoSize = true, Margin = new Padding(8, 8, 3, 3) });
        panelEdicion.Controls.Add(dtpFecha);
        panelEdicion.Controls.Add(btnAlta);
        panelEdicion.Controls.Add(btnBaja);
        panelEdicion.Controls.Add(btnEliminar);

        cmbMedico.SelectedIndexChanged += cmbMedico_SelectedIndexChanged;
        btnAlta.Click += btnAlta_Click;
        btnBaja.Click += btnBaja_Click;
        btnEliminar.Click += btnEliminar_Click;

        Controls.Add(dgvSustituciones);
        Controls.Add(panelEdicion);
        Controls.Add(panelMedico);
        Controls.Add(Tema.CrearEncabezado("Sustituciones",
            "Altas y bajas de los médicos sustitutos"));

        Idioma.Registrar(this, Refrescar);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await CargarMedicosAsync();
    }

    private async Task CargarMedicosAsync()
    {
        try
        {
            // Solo los médicos cuyo tipo es "Sustituto"
            List<Medico> medicos = (await _medicoService.ListaAsync())
                .Where(m => m.TipoMedico == "Sustituto").ToList();
            var items = medicos
                .Select(m => new KeyValuePair<int, string>(m.IdMedico, m.Apellidos + ", " + m.Nombres))
                .ToList();

            _cargando = true;
            cmbMedico.DisplayMember = "Value";
            cmbMedico.ValueMember = "Key";
            cmbMedico.DataSource = items;
            _cargando = false;

            _hayMedicos = items.Count > 0;
            await CargarSustitucionesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("Error"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CargarSustitucionesAsync()
    {
        try
        {
            if (cmbMedico.SelectedValue is int idMedico)
            {
                _lista = await _sustitucionService.ListaAsync(idMedico);
                _actual = await _sustitucionService.ActualAsync(idMedico);
            }
            else
            {
                _lista = new List<Sustitucion>();
                _actual = null;
            }
            Refrescar();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("Error"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Pinta la tabla, el mensaje de situación y activa o desactiva los botones
    private void Refrescar()
    {
        dgvSustituciones.Rows.Clear();
        for (int i = 0; i < _lista.Count; i++)
        {
            Sustitucion s = _lista[i];
            int fila = dgvSustituciones.Rows.Add(
                _lista.Count - i,
                s.FechaAlta.ToString("dd/MM/yyyy"),
                s.FechaBaja?.ToString("dd/MM/yyyy") ?? "—",
                Idioma.T(s.FechaBaja == null ? "En curso" : "Finalizada"));
            dgvSustituciones.Rows[fila].Tag = s.IdSustitucion;
            dgvSustituciones.Rows[fila].Cells["dgvEstado"].Style.ForeColor =
                s.FechaBaja == null ? Tema.Exito : Tema.TextoSuave;
        }

        if (!_hayMedicos)
        {
            lblSituacion.Text = Idioma.T("No hay médicos sustitutos registrados.");
            lblSituacion.ForeColor = Tema.TextoSuave;
        }
        else if (_actual != null)
        {
            lblSituacion.Text = string.Format(Idioma.T("Sustitución en curso desde {0}"),
                _actual.FechaAlta.ToString("dd/MM/yyyy"));
            lblSituacion.ForeColor = Tema.Exito;
        }
        else
        {
            lblSituacion.Text = Idioma.T("Sin sustitución en curso");
            lblSituacion.ForeColor = Tema.TextoSuave;
        }

        btnAlta.Enabled = _hayMedicos && _actual == null;
        btnBaja.Enabled = _hayMedicos && _actual != null;
        btnEliminar.Enabled = _hayMedicos;
    }

    private async void cmbMedico_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cargando) return;
        await CargarSustitucionesAsync();
    }

    private async void btnAlta_Click(object? sender, EventArgs e)
    {
        if (cmbMedico.SelectedValue is not int idMedico) return;

        try
        {
            await _sustitucionService.DarDeAltaAsync(idMedico, dtpFecha.Value);
            await CargarSustitucionesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo guardar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnBaja_Click(object? sender, EventArgs e)
    {
        if (cmbMedico.SelectedValue is not int idMedico) return;

        try
        {
            await _sustitucionService.DarDeBajaAsync(idMedico, dtpFecha.Value);
            await CargarSustitucionesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo guardar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (dgvSustituciones.CurrentRow?.Tag is not int id)
        {
            MessageBox.Show(Idioma.T("Seleccione una fila de la tabla."), Idioma.T("Centro de Salud"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult respuesta = MessageBox.Show(
            Idioma.T("¿Está seguro de que desea eliminar el registro seleccionado?"),
            Idioma.T("Confirmar"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        try
        {
            await _sustitucionService.EliminarAsync(id);
            await CargarSustitucionesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo eliminar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
