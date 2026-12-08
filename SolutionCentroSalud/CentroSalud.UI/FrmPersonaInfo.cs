using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSalud.UI;

public partial class FrmPersonaInfo : Form
{
    private readonly Especialidad _ficha;

    public FrmPersonaInfo(Especialidad ficha)
    {
        InitializeComponent();
        _ficha = ficha;

        Tema.Aplicar(this);
        Tema.EstilizarGrid(dgvInfo);
        dgvInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        lblTitulo.Text = "Información · " + ficha.Nombre;
    }

    private async void FrmPersonaInfo_Load(object sender, EventArgs e)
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

            lblTitulo.Text = $"{_ficha.TipoPersona}s de «{_ficha.Nombre}» ({total})";
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo cargar la información: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AgregarColumnas(params string[] cabeceras)
    {
        foreach (string cabecera in cabeceras)
            dgvInfo.Columns.Add(cabecera, cabecera);
    }

    private async Task<int> CargarMedicosAsync(IMedicoService servicio)
    {
        List<Medico> lista = (await servicio.ListaAsync())
            .Where(m => m.IdEspecialidad == _ficha.IdEspecialidad).ToList();

        AgregarColumnas("Nombre", "NIF / Cédula", "Nº colegiado", "Tipo", "Teléfono",
            "Dirección", "Población", "Provincia", "C. postal", "Nº seg. social");

        foreach (Medico m in lista)
            dgvInfo.Rows.Add(m.Nombres + " " + m.Apellidos, m.Cedula, m.Exequatur, m.TipoMedico,
                m.Telefono, m.Direccion, m.Poblacion, m.Provincia, m.CodigoPostal, m.NumeroSeguridadSocial);

        return lista.Count;
    }

    private async Task<int> CargarEmpleadosAsync(IEmpleadoService servicio)
    {
        List<Empleado> lista = (await servicio.ListaAsync())
            .Where(x => x.IdEspecialidad == _ficha.IdEspecialidad).ToList();

        AgregarColumnas("Nombre", "NIF / Cédula", "Categoría", "Departamento", "Teléfono",
            "Dirección", "Población", "Provincia", "C. postal", "Nº seg. social", "Ingreso");

        foreach (Empleado x in lista)
            dgvInfo.Rows.Add(x.Nombres + " " + x.Apellidos, x.Cedula, x.Cargo, x.Departamento?.Nombre,
                x.Telefono, x.Direccion, x.Poblacion, x.Provincia, x.CodigoPostal,
                x.NumeroSeguridadSocial, x.FechaIngreso.ToString("dd/MM/yyyy"));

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

        foreach (Paciente p in lista)
        {
            string medico = p.IdMedico != null && medicos.TryGetValue(p.IdMedico.Value, out string? nombre)
                ? nombre
                : "(Sin asignar)";

            dgvInfo.Rows.Add(p.Nombres + " " + p.Apellidos, p.Cedula, p.Telefono, p.Direccion,
                p.CodigoPostal, p.NumeroSeguridadSocial, medico, p.FechaNacimiento.ToString("dd/MM/yyyy"));
        }

        return lista.Count;
    }

    private void btnCerrar_Click(object sender, EventArgs e)
    {
        Close();
    }
}
