using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;

namespace CentroSalud.UI;

public partial class FrmEspecialidad : Form
{
    private readonly IEspecialidadService _especialidadService;
    private readonly Utilidad _utilidad;
    private List<Especialidad> _lista = new();

    public FrmEspecialidad(IEspecialidadService especialidadService)
    {
        InitializeComponent();
        _especialidadService = especialidadService;

        Tema.Aplicar(this);
        Tema.EstilizarGrid(dgvEspecialidad);
        _utilidad = new Utilidad(dgvEspecialidad);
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

            dgvEspecialidad.Rows.Clear();
            dgvEspecialidad.Columns.Clear();

            dgvEspecialidad.Columns.Add("dgvIdEspecialidad", "Nº");
            dgvEspecialidad.Columns.Add("dgvNombre", "Nombre");
            dgvEspecialidad.Columns.Add("dgvDescripcion", "Descripción");
            dgvEspecialidad.Columns.Add("dgvEstado", "Estado");
            _utilidad.AgregarColumnaImagenDinamica("dgvEditar");
            _utilidad.AgregarColumnaImagenDinamica("dgvEliminar");
            dgvEspecialidad.Columns["dgvIdEspecialidad"]!.FillWeight = 20;

            foreach (Especialidad especialidad in _lista)
            {
                int fila = dgvEspecialidad.Rows.Add();
                dgvEspecialidad.Rows[fila].Cells["dgvIdEspecialidad"].Value = especialidad.IdEspecialidad;
                dgvEspecialidad.Rows[fila].Cells["dgvNombre"].Value = especialidad.Nombre;
                dgvEspecialidad.Rows[fila].Cells["dgvDescripcion"].Value = especialidad.Descripcion;
                dgvEspecialidad.Rows[fila].Cells["dgvEstado"].Value = especialidad.Activo ? "Activo" : "Inactivo";
                dgvEspecialidad.Rows[fila].Cells["dgvEstado"].Style.ForeColor =
                    especialidad.Activo ? Tema.Exito : Tema.TextoSuave;

                _utilidad.AgregarImagenDesdeArchivo(@"Icons\editar.png", fila, "dgvEditar");
                _utilidad.AgregarImagenDesdeArchivo(@"Icons\eliminar.png", fila, "dgvEliminar");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al cargar las especialidades: " + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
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

        if (columna == "dgvEditar")
        {
            Especialidad? seleccionada = _lista.FirstOrDefault(x => x.IdEspecialidad == id);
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