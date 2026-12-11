using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSalud.UI;

public partial class FrmPersonaInfo : Form
{
    private readonly Especialidad _ficha;
    private int _total;
    private readonly Utilidad _utilidad;
    private bool _eliminando;   // evita eliminar dos veces a la vez

    public FrmPersonaInfo(Especialidad ficha)
    {
        InitializeComponent();
        _ficha = ficha;
        _utilidad = new Utilidad(dgvInfo);

        Tema.Aplicar(this);
        Tema.EstilizarGrid(dgvInfo);
        dgvInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        dgvInfo.CellClick += dgvInfo_CellClick;   // clic en el icono de eliminar
        Idioma.Registrar(this, ActualizarTitulo);
    }

    private void ActualizarTitulo()
    {
        lblTitulo.Text = Idioma.T("Información") + " · " + _ficha.Nombre + " (" + _total + ")";
    }

    private async void FrmPersonaInfo_Load(object sender, EventArgs e)
    {
        await CargarAsync();
    }

    // Llena la tabla; se vuelve a llamar después de eliminar a alguien
    private async Task CargarAsync()
    {
        try
        {
            var proveedor = Program.ServiceProvider;
            dgvInfo.Columns.Clear();
            dgvInfo.Rows.Clear();
            int total = 0;

            switch (_ficha.TipoPersona)
            {
                case "Médico":
                    total = await CargarMedicosAsync(proveedor.GetRequiredService<IMedicoService>());
                    break;
                case "Empleado":
                    total = await CargarEmpleadosAsync(proveedor.GetRequiredService<IEmpleadoService>());
                    break;
                case "Paciente":
                    total = await CargarPacientesAsync(
                        proveedor.GetRequiredService<IPacienteService>(),
                        proveedor.GetRequiredService<IMedicoService>());
                    break;
            }

            _total = total;
            ActualizarTitulo();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T("No se pudo cargar la información") + ": " + Idioma.T(ex.Message), "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AgregarColumnas(params string[] cabeceras)
    {
        foreach (string cabecera in cabeceras)
            dgvInfo.Columns.Add(cabecera, Idioma.T(cabecera));
    }

    private async Task<int> CargarMedicosAsync(IMedicoService servicio)
    {
        List<Medico> lista = (await servicio.ListaAsync())
            .Where(m => m.IdEspecialidad == _ficha.IdEspecialidad).ToList();

        AgregarColumnas("Nombre", "NIF / Cédula", "Nº colegiado", "Tipo", "Teléfono",
            "Dirección", "Población", "Provincia", "C. postal", "Nº seg. social");
        _utilidad.AgregarColumnaImagenDinamica("dgvEliminar");

        foreach (Medico m in lista)
        {
            int fila = dgvInfo.Rows.Add(m.Nombres + " " + m.Apellidos, m.Cedula, m.Exequatur, m.TipoMedico,
                m.Telefono, m.Direccion, m.Poblacion, m.Provincia, m.CodigoPostal, m.NumeroSeguridadSocial);
            dgvInfo.Rows[fila].Tag = m.IdMedico;
            _utilidad.AgregarImagenDesdeArchivo(@"Icons\Delete.png", fila, "dgvEliminar");
        }

        return lista.Count;
    }

    private async Task<int> CargarEmpleadosAsync(IEmpleadoService servicio)
    {
        List<Empleado> lista = (await servicio.ListaAsync())
            .Where(x => x.IdEspecialidad == _ficha.IdEspecialidad).ToList();

        AgregarColumnas("Nombre", "NIF / Cédula", "Categoría", "Departamento", "Teléfono",
            "Dirección", "Población", "Provincia", "C. postal", "Nº seg. social", "Ingreso");
        _utilidad.AgregarColumnaImagenDinamica("dgvEliminar");

        foreach (Empleado x in lista)
        {
            int fila = dgvInfo.Rows.Add(x.Nombres + " " + x.Apellidos, x.Cedula, x.Cargo, x.Departamento?.Nombre,
                x.Telefono, x.Direccion, x.Poblacion, x.Provincia, x.CodigoPostal,
                x.NumeroSeguridadSocial, x.FechaIngreso.ToString("dd/MM/yyyy"));
            dgvInfo.Rows[fila].Tag = x.IdEmpleado;
            _utilidad.AgregarImagenDesdeArchivo(@"Icons\Delete.png", fila, "dgvEliminar");
        }

        return lista.Count;
    }

    private async Task<int> CargarPacientesAsync(IPacienteService servicio, IMedicoService medicoService)
    {
        List<Paciente> lista = (await servicio.ListaAsync())
            .Where(p => p.IdEspecialidad == _ficha.IdEspecialidad).ToList();

        Dictionary<int, string> medicos = (await medicoService.ListaAsync())
            .ToDictionary(m => m.IdMedico, m => m.Nombres + " " + m.Apellidos);

        AgregarColumnas("Nombre", "NIF / Cédula", "Teléfono", "Dirección", "C. postal",
            "Nº seg. social", "Médico asignado", "Nacimiento");
        _utilidad.AgregarColumnaImagenDinamica("dgvEliminar");

        foreach (Paciente p in lista)
        {
            string medico = p.IdMedico != null && medicos.TryGetValue(p.IdMedico.Value, out string? nombre)
                ? nombre
                : "(Sin asignar)";

            int fila = dgvInfo.Rows.Add(p.Nombres + " " + p.Apellidos, p.Cedula, p.Telefono, p.Direccion,
                p.CodigoPostal, p.NumeroSeguridadSocial, medico, p.FechaNacimiento.ToString("dd/MM/yyyy"));
            dgvInfo.Rows[fila].Tag = p.IdPaciente;
            _utilidad.AgregarImagenDesdeArchivo(@"Icons\Delete.png", fila, "dgvEliminar");
        }

        return lista.Count;
    }

    // Elimina a la persona de la fila donde se hizo clic en el icono de eliminar
    private async void dgvInfo_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (dgvInfo.Columns[e.ColumnIndex].Name != "dgvEliminar") return;
        if (dgvInfo.Rows[e.RowIndex].Tag is not int id) return;
        if (_eliminando) return;

        string nombre = Convert.ToString(dgvInfo.Rows[e.RowIndex].Cells[0].Value) ?? "";
        DialogResult respuesta = MessageBox.Show(
            $"¿Está seguro de que desea eliminar a {nombre}?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        _eliminando = true;
        try
        {
            var proveedor = Program.ServiceProvider;
            switch (_ficha.TipoPersona)
            {
                case "Médico":
                    await proveedor.GetRequiredService<IMedicoService>().EliminarAsync(id);
                    break;
                case "Empleado":
                    await proveedor.GetRequiredService<IEmpleadoService>().EliminarAsync(id);
                    break;
                case "Paciente":
                    await proveedor.GetRequiredService<IPacienteService>().EliminarAsync(id);
                    break;
            }

            MessageBox.Show(_ficha.TipoPersona + " eliminado.", "Centro de Salud",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "No se pudo eliminar",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _eliminando = false;
        }
    }

    private void btnCerrar_Click(object sender, EventArgs e)
    {
        Close();
    }
}