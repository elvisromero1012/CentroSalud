using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;

namespace CentroSalud.UI;

// Ventana armada por código (sin Designer). Vacaciones de médicos y de empleados.
// Una vacación es "Disfrutada" si ya terminó, "En curso" si es hoy y "Planificada" si todavía no empieza.
public class FrmVacaciones : Form
{
    private readonly IMedicoService _medicoService;
    private readonly IEmpleadoService _empleadoService;
    private readonly IVacacionService _vacacionService;

    private readonly ComboBox cmbTipo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly ComboBox cmbPersona = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 320 };
    private readonly Label lblResumen = new() { AutoSize = true, Margin = new Padding(16, 8, 3, 3) };
    private readonly DataGridView dgvVacaciones = new();
    private readonly DateTimePicker dtpInicio = new() { Format = DateTimePickerFormat.Short, Width = 120, Value = DateTime.Today };
    private readonly DateTimePicker dtpFin = new() { Format = DateTimePickerFormat.Short, Width = 120, Value = DateTime.Today.AddDays(14) };
    private readonly TextBox txtNota = new() { Width = 220 };
    private readonly Button btnAgregar = Tema.CrearBoton("Agregar", Tema.Primario);
    private readonly Button btnEliminar = Tema.CrearBoton("Eliminar", Tema.Peligro);

    private List<Vacacion> _lista = new();
    private bool _cargando;

    public FrmVacaciones(IMedicoService medicoService, IEmpleadoService empleadoService, IVacacionService vacacionService)
    {
        _medicoService = medicoService;
        _empleadoService = empleadoService;
        _vacacionService = vacacionService;

        Text = "Vacaciones";
        Size = new Size(960, 580);
        MinimumSize = new Size(800, 440);
        Tema.Aplicar(this);

        Tema.EstilizarGrid(dgvVacaciones);
        dgvVacaciones.Dock = DockStyle.Fill;
        dgvVacaciones.Columns.Add("dgvInicio", "Inicio");
        dgvVacaciones.Columns.Add("dgvFin", "Fin");
        dgvVacaciones.Columns.Add("dgvDias", "Días");
        dgvVacaciones.Columns.Add("dgvEstado", "Estado");
        dgvVacaciones.Columns.Add("dgvNota", "Observaciones");

        var panelPersona = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(12, 10, 12, 4)
        };
        panelPersona.Controls.Add(new Label { Text = "Tipo:", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        panelPersona.Controls.Add(cmbTipo);
        panelPersona.Controls.Add(new Label { Text = "Persona:", AutoSize = true, Margin = new Padding(12, 8, 3, 3) });
        panelPersona.Controls.Add(cmbPersona);
        panelPersona.Controls.Add(lblResumen);

        var panelEdicion = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Tema.Superficie
        };
        panelEdicion.Controls.Add(new Label { Text = "Inicio:", AutoSize = true, Margin = new Padding(8, 8, 3, 3) });
        panelEdicion.Controls.Add(dtpInicio);
        panelEdicion.Controls.Add(new Label { Text = "Fin:", AutoSize = true, Margin = new Padding(8, 8, 3, 3) });
        panelEdicion.Controls.Add(dtpFin);
        panelEdicion.Controls.Add(new Label { Text = "Observaciones:", AutoSize = true, Margin = new Padding(8, 8, 3, 3) });
        panelEdicion.Controls.Add(txtNota);
        panelEdicion.Controls.Add(btnAgregar);
        panelEdicion.Controls.Add(btnEliminar);

        cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
        cmbPersona.SelectedIndexChanged += cmbPersona_SelectedIndexChanged;
        btnAgregar.Click += btnAgregar_Click;
        btnEliminar.Click += btnEliminar_Click;

        Controls.Add(dgvVacaciones);
        Controls.Add(panelEdicion);
        Controls.Add(panelPersona);
        Controls.Add(Tema.CrearEncabezado("Vacaciones",
            "Periodos de vacaciones planificados y ya disfrutados"));

        Idioma.Registrar(this, TextosDinamicos);
    }

    // "Médico" o "Empleado" según lo que esté elegido (0 = médico, 1 = empleado)
    private string TipoActual => cmbTipo.SelectedIndex == 1 ? "Empleado" : "Médico";

    private void TextosDinamicos()
    {
        _cargando = true;
        Idioma.LlenarCombo(cmbTipo, "Médico", "Empleado");
        _cargando = false;
        PintarGrid();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await CargarPersonasAsync();
    }

    private async Task CargarPersonasAsync()
    {
        try
        {
            var items = new List<KeyValuePair<int, string>>();

            if (TipoActual == "Médico")
            {
                foreach (Medico m in await _medicoService.ListaAsync())
                    items.Add(new(m.IdMedico, m.Apellidos + ", " + m.Nombres));
            }
            else
            {
                foreach (Empleado x in await _empleadoService.ListaAsync())
                    items.Add(new(x.IdEmpleado, x.Apellidos + ", " + x.Nombres));
            }

            _cargando = true;
            cmbPersona.DisplayMember = "Value";
            cmbPersona.ValueMember = "Key";
            cmbPersona.DataSource = items;
            _cargando = false;

            btnAgregar.Enabled = items.Count > 0;
            btnEliminar.Enabled = items.Count > 0;
            await CargarVacacionesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("Error"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CargarVacacionesAsync()
    {
        if (cmbPersona.SelectedValue is not int idPersona)
        {
            _lista = new List<Vacacion>();
            PintarGrid();
            return;
        }

        try
        {
            _lista = await _vacacionService.ListaAsync(TipoActual, idPersona);
            PintarGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("Error"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Estado según las fechas (se calcula, no se guarda)
    private static string Estado(Vacacion v)
    {
        if (v.FechaFin.Date < DateTime.Today) return "Disfrutada";
        if (v.FechaInicio.Date > DateTime.Today) return "Planificada";
        return "En curso";
    }

    private void PintarGrid()
    {
        dgvVacaciones.Rows.Clear();
        int disfrutados = 0, planificados = 0;

        foreach (Vacacion v in _lista)
        {
            int dias = (v.FechaFin.Date - v.FechaInicio.Date).Days + 1;
            string estado = Estado(v);

            if (estado == "Disfrutada") disfrutados += dias;
            else planificados += dias;

            int fila = dgvVacaciones.Rows.Add(
                v.FechaInicio.ToString("dd/MM/yyyy"),
                v.FechaFin.ToString("dd/MM/yyyy"),
                dias,
                Idioma.T(estado),
                v.Observaciones);
            dgvVacaciones.Rows[fila].Tag = v.IdVacacion;
            dgvVacaciones.Rows[fila].Cells["dgvEstado"].Style.ForeColor =
                estado == "Disfrutada" ? Tema.TextoSuave : estado == "En curso" ? Tema.Exito : Tema.Primario;
        }

        lblResumen.Text = string.Format(Idioma.T("Días disfrutados: {0}  |  Días planificados: {1}"),
            disfrutados, planificados);
    }

    private async void cmbTipo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cargando) return;
        await CargarPersonasAsync();
    }

    private async void cmbPersona_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cargando) return;
        await CargarVacacionesAsync();
    }

    private async void btnAgregar_Click(object? sender, EventArgs e)
    {
        if (cmbPersona.SelectedValue is not int idPersona) return;

        var vacacion = new Vacacion
        {
            FechaInicio = dtpInicio.Value.Date,
            FechaFin = dtpFin.Value.Date,
            Observaciones = string.IsNullOrWhiteSpace(txtNota.Text) ? null : txtNota.Text.Trim()
        };

        // Se llena el Id que corresponde: el del médico o el del empleado
        if (TipoActual == "Médico") vacacion.IdMedico = idPersona;
        else vacacion.IdEmpleado = idPersona;

        try
        {
            await _vacacionService.CrearAsync(vacacion);
            txtNota.Clear();
            await CargarVacacionesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo guardar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (dgvVacaciones.CurrentRow?.Tag is not int id)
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
            await _vacacionService.EliminarAsync(id);
            await CargarVacacionesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo eliminar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
