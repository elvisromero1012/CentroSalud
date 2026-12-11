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

    // Opciones del filtro, tal como se guardan en la base de datos (siempre en español)
    private static readonly string[] _filtros = { "Todos", "Médico", "Empleado", "Paciente", "Sin tipo" };

    // Columnas de la persona en el archivo (todas las filas llevan todas las columnas)
    private static readonly string[] _columnasPersona =
    {
        "PersonaCedula", "PersonaNombres", "PersonaApellidos", "PersonaTelefono",
        "PersonaDireccion", "PersonaPoblacion", "PersonaProvincia", "PersonaCodigoPostal",
        "PersonaNss", "PersonaExequatur", "PersonaTipoMedico", "PersonaCargo",
        "PersonaDepartamento", "PersonaFechaIngreso", "PersonaFechaNacimiento", "PersonaMedicoCedula"
    };

    public FrmEspecialidad(IEspecialidadService especialidadService)
    {
        InitializeComponent();
        _especialidadService = especialidadService;

        Tema.Aplicar(this);
        Tema.EstilizarGrid(dgvEspecialidad);
        _utilidad = new Utilidad(dgvEspecialidad);

        // La ventana se traduce sola y se vuelve a traducir cada vez que cambie el idioma
        Idioma.Registrar(this, TextosDinamicos);
    }

    // Lo que se arma por código (lista del filtro y tabla)
    private void TextosDinamicos()
    {
        Idioma.LlenarCombo(cmbFiltroTipo, _filtros);
        PintarGrid();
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
            MessageBox.Show(Idioma.T("Error al cargar las especialidades") + ": " + Idioma.T(ex.Message),
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static int Cuenta(Dictionary<int, int> datos, int id)
        => datos.TryGetValue(id, out int cantidad) ? cantidad : 0;

    private int ContarPersonas(Especialidad ficha)
    {
        return ficha.TipoPersona switch
        {
            "Médico" => Cuenta(_medicosPor, ficha.IdEspecialidad),
            "Empleado" => Cuenta(_empleadosPor, ficha.IdEspecialidad),
            "Paciente" => Cuenta(_pacientesPor, ficha.IdEspecialidad),
            _ => 0
        };
    }

    private string TextoTipo(Especialidad ficha)
    {
        if (ficha.TipoPersona == null) return "—";
        return $"{Idioma.T(ficha.TipoPersona)} ({ContarPersonas(ficha)})";
    }

    // Las especialidades que se muestran según el filtro elegido
    private List<Especialidad> ListaFiltrada()
    {
        string filtro = Idioma.Canonico(cmbFiltroTipo.SelectedItem?.ToString() ?? "Todos");
        return filtro switch
        {
            "Todos" => _lista.ToList(),
            "Sin tipo" => _lista.Where(x => x.TipoPersona == null).ToList(),
            _ => _lista.Where(x => x.TipoPersona == filtro).ToList()
        };
    }

    private void PintarGrid()
    {
        dgvEspecialidad.Rows.Clear();
        dgvEspecialidad.Columns.Clear();

        dgvEspecialidad.Columns.Add("dgvIdEspecialidad", "Nº");
        dgvEspecialidad.Columns.Add("dgvNombre", Idioma.T("Nombre"));
        dgvEspecialidad.Columns.Add("dgvDescripcion", Idioma.T("Descripción"));
        dgvEspecialidad.Columns.Add("dgvTipo", Idioma.T("Tipo"));
        dgvEspecialidad.Columns.Add("dgvEstado", Idioma.T("Estado"));
        _utilidad.AgregarColumnaImagenDinamica("dgvInfo");
        _utilidad.AgregarColumnaImagenDinamica("dgvGuardar");     // cuarto icono
        _utilidad.AgregarColumnaImagenDinamica("dgvEditar");
        _utilidad.AgregarColumnaImagenDinamica("dgvEliminar");
        dgvEspecialidad.Columns["dgvIdEspecialidad"]!.FillWeight = 20;

        foreach (Especialidad especialidad in ListaFiltrada())
        {
            int fila = dgvEspecialidad.Rows.Add();
            dgvEspecialidad.Rows[fila].Cells["dgvIdEspecialidad"].Value = especialidad.IdEspecialidad;
            dgvEspecialidad.Rows[fila].Cells["dgvNombre"].Value = especialidad.Nombre;
            dgvEspecialidad.Rows[fila].Cells["dgvDescripcion"].Value = especialidad.Descripcion;
            dgvEspecialidad.Rows[fila].Cells["dgvTipo"].Value = TextoTipo(especialidad);
            dgvEspecialidad.Rows[fila].Cells["dgvTipo"].Style.ForeColor =
                especialidad.TipoPersona == null ? Tema.TextoSuave : Tema.Primario;
            dgvEspecialidad.Rows[fila].Cells["dgvEstado"].Value =
                Idioma.T(especialidad.Activo ? "Activo" : "Inactivo");
            dgvEspecialidad.Rows[fila].Cells["dgvEstado"].Style.ForeColor =
                especialidad.Activo ? Tema.Exito : Tema.TextoSuave;

            _utilidad.AgregarImagenDesdeArchivo(@"Icons\info.png", fila, "dgvInfo");
            _utilidad.AgregarImagenDesdeArchivo(@"Icons\Save.png", fila, "dgvGuardar");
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
                    Idioma.T("Esta ficha no tiene un tipo asignado.\nEdítala y elige Médico, Empleado o Paciente."),
                    Idioma.T("Centro de Salud"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var info = new FrmPersonaInfo(seleccionada);
            info.ShowDialog(this);
        }
        else if (columna == "dgvGuardar")
        {
            // Guarda esta especialidad en un archivo
            if (seleccionada != null)
                await GuardarArchivoAsync(new List<Especialidad> { seleccionada }, seleccionada.Nombre);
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
                Idioma.T("¿Está seguro de que desea eliminar la especialidad?"),
                Idioma.T("Confirmar"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                await _especialidadService.EliminarAsync(id);
                MessageBox.Show(Idioma.T("Especialidad eliminada."), Idioma.T("Centro de Salud"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarEspecialidadesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo eliminar"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    // ---------- GUARDAR EN ARCHIVO ----------

    // Guarda las especialidades indicadas (con sus personas) en un archivo JSON, CSV o TXT
    private async Task GuardarArchivoAsync(List<Especialidad> especialidades, string nombreSugerido)
    {
        if (especialidades.Count == 0)
        {
            MessageBox.Show(Idioma.T("No hay especialidades para guardar."), Idioma.T("Centro de Salud"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialogo = new SaveFileDialog
        {
            Title = Idioma.T("Guardar especialidades"),
            FileName = nombreSugerido,
            Filter = "JSON (*.json)|*.json|CSV (*.csv)|*.csv|TXT (*.txt)|*.txt"
        };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var proveedor = Program.ServiceProvider;
            List<Medico> medicos = await proveedor.GetRequiredService<IMedicoService>().ListaAsync();
            List<Empleado> empleados = await proveedor.GetRequiredService<IEmpleadoService>().ListaAsync();
            List<Paciente> pacientes = await proveedor.GetRequiredService<IPacienteService>().ListaAsync();
            Dictionary<int, string> departamentos = (await proveedor.GetRequiredService<IDepartamentoService>().ListaAsync())
                .ToDictionary(d => d.IdDepartamento, d => d.Nombre);
            Dictionary<int, string> cedulaMedico = medicos.ToDictionary(m => m.IdMedico, m => m.Cedula);

            // El archivo siempre usa los mismos nombres de campo, sin importar el idioma.
            // Una fila por persona; la especialidad se repite en cada fila.
            var registros = new List<Dictionary<string, string>>();
            int totalPersonas = 0;

            foreach (Especialidad x in especialidades)
            {
                var filas = new List<Dictionary<string, string>>();

                switch (x.TipoPersona)
                {
                    case "Médico":
                        foreach (Medico m in medicos.Where(m => m.IdEspecialidad == x.IdEspecialidad))
                        {
                            var f = NuevaFila(x);
                            LlenarComunes(f, m.Cedula, m.Nombres, m.Apellidos, m.Telefono, m.Direccion,
                                m.Poblacion, m.Provincia, m.CodigoPostal, m.NumeroSeguridadSocial);
                            f["PersonaExequatur"] = m.Exequatur ?? "";
                            f["PersonaTipoMedico"] = m.TipoMedico ?? "";
                            filas.Add(f);
                        }
                        break;

                    case "Empleado":
                        foreach (Empleado e in empleados.Where(e => e.IdEspecialidad == x.IdEspecialidad))
                        {
                            var f = NuevaFila(x);
                            LlenarComunes(f, e.Cedula, e.Nombres, e.Apellidos, e.Telefono, e.Direccion,
                                e.Poblacion, e.Provincia, e.CodigoPostal, e.NumeroSeguridadSocial);
                            f["PersonaCargo"] = e.Cargo ?? "";
                            f["PersonaDepartamento"] = departamentos.TryGetValue(e.IdDepartamento, out string? d) ? d : "";
                            f["PersonaFechaIngreso"] = e.FechaIngreso.ToString("yyyy-MM-dd");
                            filas.Add(f);
                        }
                        break;

                    case "Paciente":
                        foreach (Paciente p in pacientes.Where(p => p.IdEspecialidad == x.IdEspecialidad))
                        {
                            var f = NuevaFila(x);
                            LlenarComunes(f, p.Cedula, p.Nombres, p.Apellidos, p.Telefono, p.Direccion,
                                null, null, p.CodigoPostal, p.NumeroSeguridadSocial);
                            f["PersonaFechaNacimiento"] = p.FechaNacimiento.ToString("yyyy-MM-dd");
                            f["PersonaMedicoCedula"] = p.IdMedico != null && cedulaMedico.TryGetValue(p.IdMedico.Value, out string? c) ? c : "";
                            filas.Add(f);
                        }
                        break;
                }

                totalPersonas += filas.Count;
                if (filas.Count == 0) filas.Add(NuevaFila(x));   // especialidad sin personas
                registros.AddRange(filas);
            }

            Archivos.Guardar(dialogo.FileName, registros);

            MessageBox.Show(
                string.Format(Idioma.T("Se guardaron {0} especialidad(es) en:\n{1}"), especialidades.Count, dialogo.FileName)
                + "\n" + totalPersonas + " " + Idioma.T("persona(s)"),
                Idioma.T("Guardar especialidades"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("Guardar especialidades"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Una fila con los datos de la especialidad y las columnas de persona vacías
    private static Dictionary<string, string> NuevaFila(Especialidad x)
    {
        var fila = new Dictionary<string, string>
        {
            ["Nombre"] = x.Nombre,
            ["Descripcion"] = x.Descripcion ?? "",
            ["Tipo"] = x.TipoPersona ?? "",
            ["Activo"] = x.Activo ? "true" : "false"
        };
        foreach (string columna in _columnasPersona) fila[columna] = "";
        return fila;
    }

    // Datos que tienen en común médicos, empleados y pacientes
    private static void LlenarComunes(Dictionary<string, string> f, string cedula, string nombres,
        string apellidos, string? telefono, string? direccion, string? poblacion,
        string? provincia, string? codigoPostal, string? nss)
    {
        f["PersonaCedula"] = cedula;
        f["PersonaNombres"] = nombres;
        f["PersonaApellidos"] = apellidos;
        f["PersonaTelefono"] = telefono ?? "";
        f["PersonaDireccion"] = direccion ?? "";
        f["PersonaPoblacion"] = poblacion ?? "";
        f["PersonaProvincia"] = provincia ?? "";
        f["PersonaCodigoPostal"] = codigoPostal ?? "";
        f["PersonaNss"] = nss ?? "";
    }

    private static DateTime? Fecha(string texto)
        => DateTime.TryParseExact(texto, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
               System.Globalization.DateTimeStyles.None, out DateTime fecha) ? fecha : null;

    // ---------- CARGAR DESDE ARCHIVO ----------
    private async void btnCargar_Click(object sender, EventArgs e)
    {
        using var dialogo = new OpenFileDialog
        {
            Title = Idioma.T("Cargar especialidades"),
            Filter = "JSON / CSV / TXT (*.json;*.csv;*.txt)|*.json;*.csv;*.txt"
        };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            List<Dictionary<string, string>> registros = Archivos.Cargar(dialogo.FileName);
            if (registros.Count == 0)
            {
                MessageBox.Show(Idioma.T("El archivo no tiene datos."), Idioma.T("Cargar especialidades"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int nuevas = 0;
            int personasNuevas = 0;
            var omitidas = new List<string>();

            var proveedor = Program.ServiceProvider;
            List<Departamento> departamentos = await proveedor.GetRequiredService<IDepartamentoService>().ListaAsync();
            List<Medico> medicos = await proveedor.GetRequiredService<IMedicoService>().ListaAsync();

            // Cada grupo = una especialidad con sus filas de personas
            foreach (var grupo in registros.GroupBy(r => Valor(r, "Nombre")))
            {
                string nombre = grupo.Key;
                var primero = grupo.First();
                Especialidad ficha;

                try
                {
                    string tipo = Valor(primero, "Tipo");
                    if (tipo != "" && tipo != "Médico" && tipo != "Empleado" && tipo != "Paciente")
                        throw new ArgumentException("El tipo debe ser Médico, Empleado o Paciente.");

                    Especialidad? existente = _lista.FirstOrDefault(x =>
                        x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

                    if (existente != null)
                    {
                        // Ya existe: no se duplica, solo se le agregan las personas del archivo
                        if (tipo != "" && existente.TipoPersona != tipo)
                            throw new InvalidOperationException("La especialidad ya existe con otro tipo.");
                        ficha = existente;
                    }
                    else
                    {
                        string descripcion = Valor(primero, "Descripcion");

                        // El servicio valida (nombre obligatorio, no repetido, etc.)
                        ficha = await _especialidadService.CrearAsync(new Especialidad
                        {
                            Nombre = nombre,
                            Descripcion = descripcion == "" ? null : descripcion,
                            TipoPersona = tipo == "" ? null : tipo,
                            Activo = EsActivo(Valor(primero, "Activo"))
                        });
                        _lista.Add(ficha);
                        nuevas++;
                    }
                }
                catch (Exception ex)
                {
                    // Una especialidad con problemas no detiene a las demás
                    omitidas.Add(nombre + ": " + Idioma.T(ex.Message));
                    continue;
                }

                // Las personas de esta especialidad
                foreach (var fila in grupo.Where(f => Valor(f, "PersonaCedula") != ""))
                {
                    try
                    {
                        await CrearPersonaAsync(ficha, fila, departamentos, medicos);
                        personasNuevas++;
                    }
                    catch (Exception ex)
                    {
                        omitidas.Add(Valor(fila, "PersonaNombres") + " " + Valor(fila, "PersonaApellidos")
                            + ": " + Idioma.T(ex.Message));
                    }
                }
            }

            string mensaje = string.Format(Idioma.T("Carga terminada.\nNuevas: {0}\nOmitidas: {1}"),
                nuevas, omitidas.Count);
            mensaje += "\n" + Idioma.T("Personas") + ": " + personasNuevas;
            if (omitidas.Count > 0)
                mensaje += "\n\n" + string.Join("\n", omitidas.Take(5));

            MessageBox.Show(mensaje, Idioma.T("Cargar especialidades"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            await CargarEspecialidadesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("Cargar especialidades"),
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Crea una persona (médico, empleado o paciente) dentro de la especialidad
    private async Task CrearPersonaAsync(Especialidad ficha, Dictionary<string, string> f,
        List<Departamento> departamentos, List<Medico> medicos)
    {
        var proveedor = Program.ServiceProvider;
        string? Opcional(string campo) { string v = Valor(f, campo); return v == "" ? null : v; }

        switch (ficha.TipoPersona)
        {
            case "Médico":
                {
                    Medico medico = await proveedor.GetRequiredService<IMedicoService>().CrearAsync(new Medico
                    {
                        Cedula = Valor(f, "PersonaCedula"),
                        Nombres = Valor(f, "PersonaNombres"),
                        Apellidos = Valor(f, "PersonaApellidos"),
                        Telefono = Opcional("PersonaTelefono"),
                        Direccion = Opcional("PersonaDireccion"),
                        Poblacion = Opcional("PersonaPoblacion"),
                        Provincia = Opcional("PersonaProvincia"),
                        CodigoPostal = Opcional("PersonaCodigoPostal"),
                        NumeroSeguridadSocial = Opcional("PersonaNss"),
                        Exequatur = Opcional("PersonaExequatur"),
                        TipoMedico = Opcional("PersonaTipoMedico"),
                        IdEspecialidad = ficha.IdEspecialidad,
                        Activo = true
                    });
                    medicos.Add(medico);          // para que los pacientes del archivo lo encuentren
                    break;
                }

            case "Empleado":
                {
                    string nombreDep = Valor(f, "PersonaDepartamento");
                    if (nombreDep == "") nombreDep = "General";

                    Departamento? dep = departamentos.FirstOrDefault(d =>
                        d.Nombre.Equals(nombreDep, StringComparison.OrdinalIgnoreCase));
                    if (dep == null)
                    {
                        dep = await proveedor.GetRequiredService<IDepartamentoService>().CrearAsync(
                            new Departamento { Nombre = nombreDep, Descripcion = nombreDep, Activo = true });
                        departamentos.Add(dep);
                    }

                    await proveedor.GetRequiredService<IEmpleadoService>().CrearAsync(new Empleado
                    {
                        Cedula = Valor(f, "PersonaCedula"),
                        Nombres = Valor(f, "PersonaNombres"),
                        Apellidos = Valor(f, "PersonaApellidos"),
                        Telefono = Opcional("PersonaTelefono"),
                        Direccion = Opcional("PersonaDireccion"),
                        Poblacion = Opcional("PersonaPoblacion"),
                        Provincia = Opcional("PersonaProvincia"),
                        CodigoPostal = Opcional("PersonaCodigoPostal"),
                        NumeroSeguridadSocial = Opcional("PersonaNss"),
                        Cargo = Opcional("PersonaCargo"),
                        FechaIngreso = Fecha(Valor(f, "PersonaFechaIngreso")) ?? DateTime.Today,
                        IdDepartamento = dep.IdDepartamento,
                        IdEspecialidad = ficha.IdEspecialidad,
                        Activo = true
                    });
                    break;
                }

            case "Paciente":
                {
                    DateTime nacimiento = Fecha(Valor(f, "PersonaFechaNacimiento"))
                        ?? throw new ArgumentException("Debe indicar la fecha de nacimiento.");

                    string cedulaMedico = Valor(f, "PersonaMedicoCedula");
                    int? idMedico = cedulaMedico == ""
                        ? null
                        : medicos.FirstOrDefault(m => m.Cedula == cedulaMedico)?.IdMedico;

                    await proveedor.GetRequiredService<IPacienteService>().CrearAsync(new Paciente
                    {
                        Cedula = Valor(f, "PersonaCedula"),
                        Nombres = Valor(f, "PersonaNombres"),
                        Apellidos = Valor(f, "PersonaApellidos"),
                        Telefono = Opcional("PersonaTelefono"),
                        Direccion = Opcional("PersonaDireccion"),
                        CodigoPostal = Opcional("PersonaCodigoPostal"),
                        NumeroSeguridadSocial = Opcional("PersonaNss"),
                        FechaNacimiento = nacimiento,
                        IdMedico = idMedico,
                        IdEspecialidad = ficha.IdEspecialidad,
                        Activo = true
                    });
                    break;
                }

            default:
                throw new ArgumentException("El tipo debe ser Médico, Empleado o Paciente.");
        }
    }

    private static string Valor(Dictionary<string, string> registro, string campo)
        => registro.TryGetValue(campo, out string? valor) ? valor?.Trim() ?? "" : "";

    // Si el archivo no trae el campo, la especialidad queda activa
    private static bool EsActivo(string texto)
        => texto == "" ||
           texto.Equals("true", StringComparison.OrdinalIgnoreCase) ||
           texto.Equals("si", StringComparison.OrdinalIgnoreCase) ||
           texto.Equals("sí", StringComparison.OrdinalIgnoreCase) ||
           texto == "1";
}