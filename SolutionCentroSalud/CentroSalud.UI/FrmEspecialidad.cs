using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSalud.UI;

public partial class FrmEspecialidad : Form
{
    private readonly IEspecialidadService _especialidadService;
    private readonly Utilidad _utilidad;
    private List<Especialidad> _lista = new();
    private Dictionary<int, int> _medicosPor = new();
    private Dictionary<int, int> _empleadosPor = new();
    private Dictionary<int, int> _pacientesPor = new();

    public FrmEspecialidad(IEspecialidadService especialidadService)
    {
        InitializeComponent();
        _especialidadService = especialidadService;

        Tema.Aplicar(this);
        Tema.EstilizarGrid(dgvEspecialidad);
        _utilidad = new Utilidad(dgvEspecialidad);

        cmbFiltroTipo.Items.AddRange(new object[] { "Todos", "Médico", "Empleado", "Paciente", "Sin tipo" });
        cmbFiltroTipo.SelectedIndex = 0;
    }

    private async void FrmEspecialidad_Load(object sender, EventArgs e)
    {
        await CargarEspecialidadesAsync();
    }

    private async Task CargarEspecialidadesAsync()
    {
        try
        {
            _lista = await _especialidadService.ListaAsync();

            // Cuántas personas tiene cada ficha, según su tipo
            var proveedor = Program.ServiceProvider;
            List<Medico> medicos = await proveedor.GetRequiredService<IMedicoService>().ListaAsync();
            List<Empleado> empleados = await proveedor.GetRequiredService<IEmpleadoService>().ListaAsync();
            List<Paciente> pacientes = await proveedor.GetRequiredService<IPacienteService>().ListaAsync();

            _medicosPor = medicos
                .GroupBy(m => m.IdEspecialidad)
                .ToDictionary(g => g.Key, g => g.Count());
            _empleadosPor = empleados
                .Where(x => x.IdEspecialidad != null)
                .GroupBy(x => x.IdEspecialidad!.Value)
                .ToDictionary(g => g.Key, g => g.Count());
            _pacientesPor = pacientes
                .Where(p => p.IdEspecialidad != null)
                .GroupBy(p => p.IdEspecialidad!.Value)
                .ToDictionary(g => g.Key, g => g.Count());

            PintarGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al cargar las especialidades: " + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static int Cuenta(Dictionary<int, int> datos, int id)
        => datos.TryGetValue(id, out int cantidad) ? cantidad : 0;

    private string TextoTipo(Especialidad ficha)
    {
        return ficha.TipoPersona switch
        {
            "Médico" => $"Médico ({Cuenta(_medicosPor, ficha.IdEspecialidad)})",
            "Empleado" => $"Empleado ({Cuenta(_empleadosPor, ficha.IdEspecialidad)})",
            "Paciente" => $"Paciente ({Cuenta(_pacientesPor, ficha.IdEspecialidad)})",
            _ => "—"
        };
    }

    private void PintarGrid()
    {
        string filtro = cmbFiltroTipo.SelectedItem?.ToString() ?? "Todos";
        IEnumerable<Especialidad> datos = filtro switch
        {
            "Todos" => _lista,
            "Sin tipo" => _lista.Where(x => x.TipoPersona == null),
            _ => _lista.Where(x => x.TipoPersona == filtro)
        };

        dgvEspecialidad.Rows.Clear();
        dgvEspecialidad.Columns.Clear();

        dgvEspecialidad.Columns.Add("dgvIdEspecialidad", "Nº");
        dgvEspecialidad.Columns.Add("dgvNombre", "Nombre");
        dgvEspecialidad.Columns.Add("dgvDescripcion", "Descripción");
        dgvEspecialidad.Columns.Add("dgvTipo", "Tipo");
        dgvEspecialidad.Columns.Add("dgvEstado", "Estado");
        _utilidad.AgregarColumnaImagenDinamica("dgvInfo");
        _utilidad.AgregarColumnaImagenDinamica("dgvEditar");
        _utilidad.AgregarColumnaImagenDinamica("dgvEliminar");
        dgvEspecialidad.Columns["dgvIdEspecialidad"]!.FillWeight = 20;

        foreach (Especialidad especialidad in datos)
        {
            int fila = dgvEspecialidad.Rows.Add();
            dgvEspecialidad.Rows[fila].Cells["dgvIdEspecialidad"].Value = especialidad.IdEspecialidad;
            dgvEspecialidad.Rows[fila].Cells["dgvNombre"].Value = especialidad.Nombre;
            dgvEspecialidad.Rows[fila].Cells["dgvDescripcion"].Value = especialidad.Descripcion;
            dgvEspecialidad.Rows[fila].Cells["dgvTipo"].Value = TextoTipo(especialidad);
            dgvEspecialidad.Rows[fila].Cells["dgvTipo"].Style.ForeColor =
                especialidad.TipoPersona == null ? Tema.TextoSuave : Tema.Primario;
            dgvEspecialidad.Rows[fila].Cells["dgvEstado"].Value = especialidad.Activo ? "Activo" : "Inactivo";
            dgvEspecialidad.Rows[fila].Cells["dgvEstado"].Style.ForeColor =
                especialidad.Activo ? Tema.Exito : Tema.TextoSuave;

            _utilidad.AgregarImagenDesdeArchivo(@"Icons\info.png", fila, "dgvInfo");
            _utilidad.AgregarImagenDesdeArchivo(@"Icons\Edit.png", fila, "dgvEditar");
            _utilidad.AgregarImagenDesdeArchivo(@"Icons\Delete.png", fila, "dgvEliminar");
        }
    }

    private void cmbFiltroTipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        PintarGrid();
    }

    private async void btnAgregar_Click(object sender, EventArgs e)
    {
        using var dialogo = new FrmEspecialidadDetalle(_especialidadService, null);
        dialogo.ShowDialog(this);               // ventana modal
        await CargarEspecialidadesAsync();
    }

    private async void dgvEspecialidad_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        string columna = dgvEspecialidad.Columns[e.ColumnIndex].Name;
        int id = Convert.ToInt32(dgvEspecialidad.Rows[e.RowIndex].Cells["dgvIdEspecialidad"].Value);
        Especialidad? seleccionada = _lista.FirstOrDefault(x => x.IdEspecialidad == id);

        if (columna == "dgvInfo")
        {
            if (seleccionada == null) return;

            if (seleccionada.TipoPersona == null)
            {
                MessageBox.Show(
                    "Esta ficha no tiene un tipo asignado.\nEdítala y elige Médico, Empleado o Paciente.",
                    "Centro de Salud", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var info = new FrmPersonaInfo(seleccionada);
            info.ShowDialog(this);
            await CargarEspecialidadesAsync();
        }
        else if (columna == "dgvEditar")
        {
            using var dialogo = new FrmEspecialidadDetalle(_especialidadService, seleccionada);
            dialogo.ShowDialog(this);
            await CargarEspecialidadesAsync();
        }
        else if (columna == "dgvEliminar")
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar la especialidad?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                await _especialidadService.EliminarAsync(id);
                MessageBox.Show("Especialidad eliminada.", "Centro de Salud",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarEspecialidadesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}