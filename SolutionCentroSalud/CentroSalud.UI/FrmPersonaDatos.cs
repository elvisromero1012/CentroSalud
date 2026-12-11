using CentroSalud.BLL.Interfaces;
using CentroSalud.Entity;
using CentroSalud.UI.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSalud.UI;

public partial class FrmPersonaDatos : Form
{
    private readonly string _tipo;              // "Médico", "Empleado" o "Paciente"
    private readonly string _nombreFicha;
    private Especialidad _ficha = null!;      // se obtiene (y se guarda) al pulsar Aceptar
    private readonly Func<Task<Especialidad>> _obtenerFicha;
    private readonly Func<Task> _deshacerFicha;
    private bool _guardando;                  // evita que Aceptar se ejecute dos veces a la vez
    private readonly IMedicoService _medicoService;
    private readonly IEmpleadoService _empleadoService;
    private readonly IPacienteService _pacienteService;
    private readonly IDepartamentoService _departamentoService;

    // Nombre de la persona guardada (lo lee la ventana que nos abrió)
    public string? Resumen { get; private set; }

    public FrmPersonaDatos(string tipo, string nombreFicha, Func<Task<Especialidad>> obtenerFicha, Func<Task> deshacerFicha)
    {
        InitializeComponent();
        _tipo = tipo;
        _nombreFicha = nombreFicha;
        _obtenerFicha = obtenerFicha;
        _deshacerFicha = deshacerFicha;

        var proveedor = Program.ServiceProvider;
        _medicoService = proveedor.GetRequiredService<IMedicoService>();
        _empleadoService = proveedor.GetRequiredService<IEmpleadoService>();
        _pacienteService = proveedor.GetRequiredService<IPacienteService>();
        _departamentoService = proveedor.GetRequiredService<IDepartamentoService>();

        Tema.Aplicar(this);
        dtpIngreso.MaxDate = DateTime.Today;
        dtpNacimiento.MaxDate = DateTime.Today;
        dtpNacimiento.Value = DateTime.Today.AddYears(-30);

        Acomodar();
        Idioma.Registrar(this, TextosDinamicos);
    }

    private void TextosDinamicos()
    {
        Text = Idioma.T("Agregar " + _tipo.ToLower());
        lblTitulo.Text = Text + " · " + _nombreFicha;

        Idioma.LlenarCombo(cmbTipoMedico, "Titular", "Interino", "Sustituto");
        Idioma.LlenarCombo(cmbCategoria, "ATS", "ATS de zona", "Auxiliar de enfermería", "Celador", "Administrativo");
    }

    // Muestra solo los campos del tipo elegido y los ordena de arriba abajo
    private void Acomodar()
    {
        var filas = new List<(Label, Control, bool)>
        {
            (lblNombres, txtNombres, true),
            (lblApellidos, txtApellidos, true),
            (lblNif, txtNif, true),
            (lblNss, txtNss, true),
            (lblTelefono, txtTelefono, true),
            (lblDireccion, txtDireccion, true),
            (lblPoblacion, txtPoblacion, _tipo != "Paciente"),
            (lblProvincia, txtProvincia, _tipo != "Paciente"),
            (lblCodigoPostal, txtCodigoPostal, true),
            (lblColegiado, txtColegiado, _tipo == "Médico"),
            (lblTipoMedico, cmbTipoMedico, _tipo == "Médico"),
            (lblCategoria, cmbCategoria, _tipo == "Empleado"),
            (lblDepartamento, cmbDepartamento, _tipo == "Empleado"),
            (lblIngreso, dtpIngreso, _tipo == "Empleado"),
            (lblNacimiento, dtpNacimiento, _tipo == "Paciente"),
            (lblMedico, cmbMedico, _tipo == "Paciente")
        };

        int y = 84;
        foreach (var (etiqueta, control, visible) in filas)
        {
            etiqueta.Visible = visible;
            control.Visible = visible;
            if (!visible) continue;

            etiqueta.Location = new Point(24, y + 4);
            control.Location = new Point(200, y);
            control.Width = 300;
            y += 42;
        }

        btnAceptar.Location = new Point(280, y + 12);
        btnCancelar.Location = new Point(400, y + 12);
        ClientSize = new Size(540, y + 68);
    }

    private async void FrmPersonaDatos_Load(object sender, EventArgs e)
    {
        try
        {
            if (_tipo == "Empleado")
            {
                List<Departamento> departamentos = await _departamentoService.ListaAsync();
                if (departamentos.Count == 0)
                {
                    // Si todavía no hay departamentos se crea uno general
                    await _departamentoService.CrearAsync(new Departamento
                    {
                        Nombre = "General",
                        Descripcion = "Departamento general",
                        Activo = true
                    });
                    departamentos = await _departamentoService.ListaAsync();
                }
                cmbDepartamento.DataSource = departamentos;
                cmbDepartamento.DisplayMember = "Nombre";
                cmbDepartamento.ValueMember = "IdDepartamento";
            }
            else if (_tipo == "Paciente")
            {
                var medicos = new List<KeyValuePair<int, string>> { new(0, Idioma.T("(Sin asignar)")) };
                foreach (Medico m in await _medicoService.ListaAsync())
                    medicos.Add(new(m.IdMedico, m.Nombres + " " + m.Apellidos));

                cmbMedico.DataSource = medicos;
                cmbMedico.DisplayMember = "Value";
                cmbMedico.ValueMember = "Key";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(Idioma.T("No se pudieron cargar las listas") + ": " + Idioma.T(ex.Message), "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnAceptar_Click(object sender, EventArgs e)
    {
        if (_guardando) return;
        _guardando = true;
        btnAceptar.Enabled = false;
        btnCancelar.Enabled = false;
        bool fichaGuardada = false;

        try
        {
            ValidarComunes();

            // La ficha se guarda AHORA y no antes, para que Cancelar no deje nada en la base de datos
            _ficha = await _obtenerFicha();
            fichaGuardada = true;

            switch (_tipo)
            {
                case "Médico": await GuardarMedicoAsync(); break;
                case "Empleado": await GuardarEmpleadoAsync(); break;
                case "Paciente": await GuardarPacienteAsync(); break;
            }

            MessageBox.Show(Idioma.T(_tipo + " guardado con éxito."), Idioma.T("Centro de Salud"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            if (fichaGuardada)
            {
                // Si la persona no se pudo guardar y la ficha se acababa de crear, se deshace la ficha
                try { await _deshacerFicha(); }
                catch { /* si esto falla, solo se muestra el error original */ }
            }

            MessageBox.Show(Idioma.T(ex.Message), Idioma.T("No se pudo guardar"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _guardando = false;
            if (!IsDisposed)
            {
                btnAceptar.Enabled = true;
                btnCancelar.Enabled = true;
            }
        }
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private static string? Texto(TextBox caja)
        => string.IsNullOrWhiteSpace(caja.Text) ? null : caja.Text.Trim();

    private void ValidarComunes()
    {
        if (string.IsNullOrWhiteSpace(txtNombres.Text))
            throw new ArgumentException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            throw new ArgumentException("Los apellidos son obligatorios.");
        if (string.IsNullOrWhiteSpace(txtNif.Text))
            throw new ArgumentException("El NIF / cédula es obligatorio.");

        string telefono = txtTelefono.Text.Trim();
        if (telefono.Length > 0 && !telefono.All(c => char.IsDigit(c) || c is ' ' or '-' or '+' or '(' or ')'))
            throw new ArgumentException("El teléfono solo puede contener números.");

        string postal = txtCodigoPostal.Text.Trim();
        if (postal.Length > 0 && (postal.Length != 5 || !postal.All(char.IsDigit)))
            throw new ArgumentException("El código postal debe tener 5 dígitos.");

        string nss = txtNss.Text.Trim();
        if (nss.Length > 0 && !nss.All(c => char.IsDigit(c) || c is '/' or '-' or ' '))
            throw new ArgumentException("El número de seguridad social solo puede tener números.");
    }

    private async Task GuardarMedicoAsync()
    {
        var medico = new Medico
        {
            Cedula = txtNif.Text.Trim(),
            Nombres = txtNombres.Text.Trim(),
            Apellidos = txtApellidos.Text.Trim(),
            Exequatur = Texto(txtColegiado),
            Telefono = Texto(txtTelefono),
            Direccion = Texto(txtDireccion),
            Poblacion = Texto(txtPoblacion),
            Provincia = Texto(txtProvincia),
            CodigoPostal = Texto(txtCodigoPostal),
            NumeroSeguridadSocial = Texto(txtNss),
            TipoMedico = Idioma.Canonico(cmbTipoMedico.Text),
            IdEspecialidad = _ficha.IdEspecialidad,
            Activo = true
        };

        Medico creado = await _medicoService.CrearAsync(medico);
        Resumen = creado.Nombres + " " + creado.Apellidos;
    }

    private async Task GuardarEmpleadoAsync()
    {
        if (cmbDepartamento.SelectedValue is not int idDepartamento)
            throw new ArgumentException("Debe seleccionar un departamento.");

        var empleado = new Empleado
        {
            Cedula = txtNif.Text.Trim(),
            Nombres = txtNombres.Text.Trim(),
            Apellidos = txtApellidos.Text.Trim(),
            Cargo = Idioma.Canonico(cmbCategoria.Text),
            Telefono = Texto(txtTelefono),
            Direccion = Texto(txtDireccion),
            Poblacion = Texto(txtPoblacion),
            Provincia = Texto(txtProvincia),
            CodigoPostal = Texto(txtCodigoPostal),
            NumeroSeguridadSocial = Texto(txtNss),
            FechaIngreso = dtpIngreso.Value.Date,
            IdDepartamento = idDepartamento,
            IdEspecialidad = _ficha.IdEspecialidad,
            Activo = true
        };

        Empleado creado = await _empleadoService.CrearAsync(empleado);
        Resumen = creado.Nombres + " " + creado.Apellidos;
    }

    private async Task GuardarPacienteAsync()
    {
        int idMedico = cmbMedico.SelectedValue is int valor ? valor : 0;

        var paciente = new Paciente
        {
            Cedula = txtNif.Text.Trim(),
            Nombres = txtNombres.Text.Trim(),
            Apellidos = txtApellidos.Text.Trim(),
            FechaNacimiento = dtpNacimiento.Value.Date,
            Telefono = Texto(txtTelefono),
            Direccion = Texto(txtDireccion),
            CodigoPostal = Texto(txtCodigoPostal),
            NumeroSeguridadSocial = Texto(txtNss),
            IdMedico = idMedico > 0 ? idMedico : null,
            IdEspecialidad = _ficha.IdEspecialidad,
            Activo = true
        };

        Paciente creado = await _pacienteService.CrearAsync(paciente);
        Resumen = creado.Nombres + " " + creado.Apellidos;
    }
}
