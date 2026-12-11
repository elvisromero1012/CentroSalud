using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;

namespace CentroSalud.UI;

// Esta ventana se arma por código (no tiene Designer): todos los controles se crean aquí abajo.
// Muestra el horario de consulta de un médico, un renglón por día de la semana.
public class FrmHorarios : Form
{
    private static readonly string[] Dias =
        { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

    private readonly IMedicoService _medicoService;
    private readonly IHorarioService _horarioService;

    private readonly ComboBox cmbMedico = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 340 };
    private readonly DataGridView dgvHorarios = new();
    private readonly ComboBox cmbDia = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly DateTimePicker dtpInicio = CrearHora(8);
    private readonly DateTimePicker dtpFin = CrearHora(14);
    private readonly Button btnGuardar = Tema.CrearBoton("Guardar", Tema.Primario);
    private readonly Button btnEliminar = Tema.CrearBoton("Eliminar", Tema.Peligro);

    private List<Horario> _lista = new();
    private bool _cargando;   // true mientras se llena la lista de médicos (para no disparar eventos)

    public FrmHorarios(IMedicoService medicoService, IHorarioService horarioService)
    {
        _medicoService = medicoService;
        _horarioService = horarioService;

        Text = "Horarios de consulta";
        Size = new Size(860, 560);
        MinimumSize = new Size(720, 420);
        Tema.Aplicar(this);

        // Tabla
        Tema.EstilizarGrid(dgvHorarios);
        dgvHorarios.Dock = DockStyle.Fill;
        dgvHorarios.Columns.Add("dgvDia", "Día");
        dgvHorarios.Columns.Add("dgvDesde", "Desde");
        dgvHorarios.Columns.Add("dgvHasta", "Hasta");
        dgvHorarios.CellClick += dgvHorarios_CellClick;

        // Franja superior: elegir el médico
        var panelMedico = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(12, 10, 12, 4)
        };
        panelMedico.Controls.Add(Etiqueta("Médico:"));
        panelMedico.Controls.Add(cmbMedico);

        // Franja inferior: día, horas y botones
        var panelEdicion = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Tema.Superficie
        };
        panelEdicion.Controls.Add(Etiqueta("Día:"));
        panelEdicion.Controls.Add(cmbDia);
        panelEdicion.Controls.Add(Etiqueta("Desde:"));
        panelEdicion.Controls.Add(dtpInicio);
        panelEdicion.Controls.Add(Etiqueta("Hasta:"));
        panelEdicion.Controls.Add(dtpFin);
        panelEdicion.Controls.Add(btnGuardar);
        panelEdicion.Controls.Add(btnEliminar);

        btnGuardar.Click += btnGuardar_Click;
        btnEliminar.Click += btnEliminar_Click;
        cmbMedico.SelectedIndexChanged += cmbMedico_SelectedIndexChanged;

        // El control que llena el centro se agrega primero; los de arriba y abajo después
        Controls.Add(dgvHorarios);
        Controls.Add(panelEdicion);
        Controls.Add(panelMedico);
        Controls.Add(Tema.CrearEncabezado("Horarios de consulta",
            "Días y horas en que cada médico pasa consulta"));

        Idioma.Registrar(this, TextosDinamicos);
    }

    private static DateTimePicker CrearHora(int hora) => new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "HH:mm",
        ShowUpDown = true,
        Width = 80,
        Value = DateTime.Today.AddHours(hora)
    };

    private static Label Etiqueta(string texto) => new()
    {
        Text = texto,
        AutoSize = true,
        Margin = new Padding(8, 8, 3, 3)
    };

    // Lo que depende del idioma y no lo traduce Idioma solo (se llama al abrir y al cambiar de idioma)
    private void TextosDinamicos()
    {
        _cargando = true;
        Idioma.LlenarCombo(cmbDia, Dias);
        _cargando = false;
        PintarGrid();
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
            List<Medico> medicos = await _medicoService.ListaAsync();
            var items = medicos
                .Select(m => new KeyValuePair<int, string>(m.IdMedico, m.Apellidos + ", " + m.Nombres))
                .ToList();

            _cargando = true;
            cmbMedico.DisplayMember = "Value";
            cmbMedico.ValueMember = "Key";
            cmbMedico.DataSource = items;
            _cargando = false;

            btnGuardar.Enabled = items.Count > 0;
            btnEliminar.Enabled = items.Count > 0;
            await CargarHorariosAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("Error"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CargarHorariosAsync()
    {
        if (cmbMedico.SelectedValue is not int idMedico)
        {
            _lista = new List<Horario>();
            PintarGrid();
            return;
        }

        try
        {
            _lista = await _horarioService.ListaAsync(idMedico);
            PintarGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("Error"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PintarGrid()
    {
        dgvHorarios.Rows.Clear();
        foreach (Horario h in _lista)
        {
            int fila = dgvHorarios.Rows.Add(
                Idioma.T(Dias[h.DiaSemana - 1]),
                h.HoraInicio.ToString(@"hh\:mm"),
                h.HoraFin.ToString(@"hh\:mm"));
            dgvHorarios.Rows[fila].Tag = h.IdHorario;   // para saber cuál se elimina
        }
    }

    private async void cmbMedico_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cargando) return;
        await CargarHorariosAsync();
    }

    // Al hacer clic en una fila, sus datos pasan a los controles de abajo para poder cambiarlos
    private void dgvHorarios_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvHorarios.Rows[e.RowIndex].Tag is not int id) return;

        Horario? h = _lista.FirstOrDefault(x => x.IdHorario == id);
        if (h == null) return;

        cmbDia.SelectedIndex = h.DiaSemana - 1;
        dtpInicio.Value = DateTime.Today.Add(h.HoraInicio);
        dtpFin.Value = DateTime.Today.Add(h.HoraFin);
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (cmbMedico.SelectedValue is not int idMedico) return;

        try
        {
            await _horarioService.GuardarAsync(new Horario
            {
                IdMedico = idMedico,
                DiaSemana = cmbDia.SelectedIndex + 1,
                HoraInicio = new TimeSpan(dtpInicio.Value.Hour, dtpInicio.Value.Minute, 0),
                HoraFin = new TimeSpan(dtpFin.Value.Hour, dtpFin.Value.Minute, 0)
            });
            await CargarHorariosAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo guardar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (dgvHorarios.CurrentRow?.Tag is not int id)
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
            await _horarioService.EliminarAsync(id);
            await CargarHorariosAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo eliminar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
