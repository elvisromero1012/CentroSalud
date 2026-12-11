namespace CentroSalud.UI.Utilities;

public static class Idioma
{
    public static string Actual { get; private set; } = "es";
    public static bool EsEspanol => Actual == "es";

    // Aviso que reciben todas las ventanas cuando cambia el idioma
    public static event Action? IdiomaCambiado;

    // Diccionario: texto en español -> texto en inglés
    private static readonly Dictionary<string, string> _esAEn = new()
    {
        // Aplicación y menús
        ["Centro de Salud"] = "Health Center",
        ["Archivo"] = "File",
        ["Salir"] = "Exit",
        ["Gestión"] = "Management",
        ["Especialidades"] = "Specialties",
        ["Idioma"] = "Language",
        ["Ayuda"] = "Help",
        ["Acerca de"] = "About",
        ["Sistema de gestión del Centro de Salud"] = "Health Center management system",
        ["Equipo IV - INF325 Programación Visual"] = "Team IV - INF325 Visual Programming",

        // Botones y textos comunes
        ["Aceptar"] = "OK",
        ["Cancelar"] = "Cancel",
        ["Guardar"] = "Save",
        ["Cerrar"] = "Close",
        ["Confirmar"] = "Confirm",
        ["Nombre"] = "Name",
        ["Nombres"] = "First names",
        ["Apellidos"] = "Last names",
        ["Descripción"] = "Description",
        ["Estado"] = "Status",
        ["Tipo"] = "Type",
        ["Activo"] = "Active",
        ["Inactivo"] = "Inactive",
        ["Todos"] = "All",
        ["Sin tipo"] = "No type",
        ["Ninguno"] = "None",
        ["Médico"] = "Doctor",
        ["Empleado"] = "Employee",
        ["Paciente"] = "Patient",
        ["Información"] = "Information",

        // Especialidades
        ["Mostrar:"] = "Show:",
        ["+ Agregar especialidad"] = "+ Add specialty",
        ["Cargar datos"] = "Load data",
        ["Guardar lista"] = "Save list",
        ["Agregar especialidad"] = "Add specialty",
        ["Editar especialidad"] = "Edit specialty",
        ["Registrar como"] = "Register as",
        ["Agregar persona..."] = "Add person...",
        ["Agregar médico..."] = "Add doctor...",
        ["Agregar empleado..."] = "Add employee...",
        ["Agregar paciente..."] = "Add patient...",
        ["Agregado: {0} ({1} en esta sesión)"] = "Added: {0} ({1} in this session)",
        ["Error al cargar las especialidades"] = "Error loading specialties",
        ["Esta ficha no tiene un tipo asignado.\nEdítala y elige Médico, Empleado o Paciente."] =
            "This record has no type assigned.\nEdit it and choose Doctor, Employee or Patient.",
        ["¿Está seguro de que desea eliminar la especialidad?"] = "Are you sure you want to delete this specialty?",
        ["Especialidad eliminada."] = "Specialty deleted.",
        ["No se pudo eliminar"] = "Could not delete",
        ["Especialidad guardada con éxito."] = "Specialty saved successfully.",
        ["No se pudo guardar"] = "Could not save",
        ["No se pudo continuar"] = "Could not continue",

        // Guardar y cargar archivos
        ["Guardar especialidades"] = "Save specialties",
        ["Cargar especialidades"] = "Load specialties",
        ["No hay especialidades para guardar."] = "There are no specialties to save.",
        ["Se guardaron {0} especialidad(es) en:\n{1}"] = "{0} specialty record(s) saved to:\n{1}",
        ["El archivo no tiene datos."] = "The file has no data.",
        ["Carga terminada.\nNuevas: {0}\nOmitidas: {1}"] = "Load finished.\nNew: {0}\nSkipped: {1}",
        ["El tipo debe ser Médico, Empleado o Paciente."] = "The type must be Doctor, Employee or Patient.",
        ["Solo se pueden cargar archivos .json, .csv o .txt."] = "Only .json, .csv or .txt files can be loaded.",
        ["persona(s)"] = "person(s)",
        ["Personas"] = "People",
        ["La especialidad ya existe con otro tipo."] = "The specialty already exists with a different type.",

        // Ventana de datos de la persona
        ["NIF / Cédula"] = "ID number (NIF)",
        ["Nº seguridad social"] = "Social security no.",
        ["Teléfono"] = "Phone",
        ["Dirección"] = "Address",
        ["Población"] = "City",
        ["Provincia"] = "Province",
        ["Código postal"] = "Postal code",
        ["Nº colegiado"] = "License no.",
        ["Tipo de médico"] = "Doctor type",
        ["Categoría"] = "Category",
        ["Departamento"] = "Department",
        ["Fecha de ingreso"] = "Hire date",
        ["Fecha de nacimiento"] = "Date of birth",
        ["Médico asignado"] = "Assigned doctor",
        ["(Sin asignar)"] = "(Unassigned)",
        ["Titular"] = "Permanent",
        ["Interino"] = "Interim",
        ["Sustituto"] = "Substitute",
        ["ATS"] = "Nurse (ATS)",
        ["ATS de zona"] = "Area nurse (ATS)",
        ["Auxiliar de enfermería"] = "Nursing assistant",
        ["Celador"] = "Hospital porter",
        ["Administrativo"] = "Administrative staff",
        ["Agregar médico"] = "Add doctor",
        ["Agregar empleado"] = "Add employee",
        ["Agregar paciente"] = "Add patient",
        ["Médico guardado con éxito."] = "Doctor saved successfully.",
        ["Empleado guardado con éxito."] = "Employee saved successfully.",
        ["Paciente guardado con éxito."] = "Patient saved successfully.",
        ["No se pudieron cargar las listas"] = "Could not load the lists",
        ["El nombre es obligatorio."] = "The name is required.",
        ["Los apellidos son obligatorios."] = "The last names are required.",
        ["El NIF / cédula es obligatorio."] = "The ID number is required.",
        ["El teléfono solo puede contener números."] = "The phone can only contain numbers.",
        ["El código postal debe tener 5 dígitos."] = "The postal code must have 5 digits.",
        ["El número de seguridad social solo puede tener números."] = "The social security number can only contain numbers.",

        // Ventana de información
        ["C. postal"] = "ZIP code",
        ["Nº seg. social"] = "Soc. sec. no.",
        ["Ingreso"] = "Hired",
        ["Nacimiento"] = "Born",
        ["No se pudo cargar la información"] = "Could not load the information",

        // Mensajes del negocio (BLL)
        ["El nombre de la especialidad es obligatorio."] = "The specialty name is required.",
        ["Ya existe una especialidad con ese nombre."] = "A specialty with that name already exists.",
        ["La especialidad no existe."] = "The specialty does not exist.",
        ["No se puede eliminar porque tiene médicos asociados."] = "It cannot be deleted because it has doctors.",
        ["No se puede eliminar porque tiene empleados asociados."] = "It cannot be deleted because it has employees.",
        ["No se puede eliminar porque tiene pacientes asociados."] = "It cannot be deleted because it has patients.",
        ["La cédula del médico es obligatoria."] = "The doctor's ID number is required.",
        ["Los nombres del médico son obligatorios."] = "The doctor's first names are required.",
        ["Los apellidos del médico son obligatorios."] = "The doctor's last names are required.",
        ["Debe seleccionar una especialidad."] = "You must select a specialty.",
        ["Ya existe un médico con esa cédula."] = "A doctor with that ID number already exists.",
        ["La cédula del paciente es obligatoria."] = "The patient's ID number is required.",
        ["Los nombres del paciente son obligatorios."] = "The patient's first names are required.",
        ["Los apellidos del paciente son obligatorios."] = "The patient's last names are required.",
        ["Debe indicar la fecha de nacimiento."] = "You must enter the date of birth.",
        ["La fecha de nacimiento no puede ser futura."] = "The date of birth cannot be in the future.",
        ["Ya existe un paciente con esa cédula."] = "A patient with that ID number already exists.",
        ["La cédula del empleado es obligatoria."] = "The employee's ID number is required.",
        ["Los nombres del empleado son obligatorios."] = "The employee's first names are required.",
        ["Los apellidos del empleado son obligatorios."] = "The employee's last names are required.",
        ["Debe seleccionar un departamento."] = "You must select a department.",
        ["La fecha de ingreso no puede ser futura."] = "The hire date cannot be in the future.",
        ["Ya existe un empleado con esa cédula."] = "An employee with that ID number already exists.",

        // Horarios, Sustituciones y Vacaciones
        ["Horarios"] = "Schedules",
        ["Horarios de consulta"] = "Consultation schedules",
        ["Días y horas en que cada médico pasa consulta"] = "Days and hours when each doctor sees patients",
        ["Sustituciones"] = "Substitutions",
        ["Altas y bajas de los médicos sustitutos"] = "Start and end dates of substitute doctors",
        ["Vacaciones"] = "Vacations",
        ["Periodos de vacaciones planificados y ya disfrutados"] = "Planned and already taken vacation periods",
        ["Médico sustituto:"] = "Substitute doctor:",
        ["Tipo:"] = "Type:",
        ["Persona:"] = "Person:",
        ["Día"] = "Day",
        ["Días"] = "Days",
        ["Desde"] = "From",
        ["Hasta"] = "To",
        ["Desde:"] = "From:",
        ["Hasta:"] = "To:",
        ["Día:"] = "Day:",
        ["Lunes"] = "Monday",
        ["Martes"] = "Tuesday",
        ["Miércoles"] = "Wednesday",
        ["Jueves"] = "Thursday",
        ["Viernes"] = "Friday",
        ["Sábado"] = "Saturday",
        ["Domingo"] = "Sunday",
        ["Nº"] = "No.",
        ["Fecha de alta"] = "Start date",
        ["Fecha de baja"] = "End date",
        ["Fecha:"] = "Date:",
        ["Inicio"] = "Start",
        ["Fin"] = "End",
        ["Inicio:"] = "Start:",
        ["Fin:"] = "End:",
        ["Observaciones"] = "Notes",
        ["Observaciones:"] = "Notes:",
        ["En curso"] = "In progress",
        ["Finalizada"] = "Finished",
        ["Disfrutada"] = "Taken",
        ["Planificada"] = "Planned",
        ["Agregar"] = "Add",
        ["Eliminar"] = "Delete",
        ["Dar de alta"] = "Register start",
        ["Dar de baja"] = "Register end",
        ["Error"] = "Error",
        ["Seleccione una fila de la tabla."] = "Select a row in the table.",
        ["¿Está seguro de que desea eliminar el registro seleccionado?"] = "Are you sure you want to delete the selected record?",
        ["No hay médicos sustitutos registrados."] = "There are no substitute doctors registered.",
        ["Sin sustitución en curso"] = "No substitution in progress",
        ["Sustitución en curso desde {0}"] = "Substitution in progress since {0}",
        ["Días disfrutados: {0}  |  Días planificados: {1}"] = "Days taken: {0}  |  Days planned: {1}",
        ["Debe seleccionar un médico."] = "You must select a doctor.",
        ["Debe seleccionar una persona."] = "You must select a person.",
        ["El día de la semana no es válido."] = "The day of the week is not valid.",
        ["La hora de fin debe ser posterior a la hora de inicio."] = "The end time must be later than the start time.",
        ["El horario no existe."] = "The schedule does not exist.",
        ["El médico no existe."] = "The doctor does not exist.",
        ["Solo los médicos sustitutos pueden tener sustituciones."] = "Only substitute doctors can have substitutions.",
        ["Este médico ya tiene una sustitución en curso."] = "This doctor already has a substitution in progress.",
        ["Este médico no tiene una sustitución en curso."] = "This doctor has no substitution in progress.",
        ["La fecha de alta debe ser posterior a la última fecha de baja."] = "The start date must be later than the last end date.",
        ["La fecha de baja no puede ser anterior a la fecha de alta."] = "The end date cannot be earlier than the substitution start date.",
        ["La sustitución no existe."] = "The substitution does not exist.",
        ["La fecha de fin no puede ser anterior a la fecha de inicio."] = "The end date cannot be earlier than the start date.",
        ["Ya tiene vacaciones registradas en esas fechas."] = "Vacations are already registered on those dates.",
        ["Las vacaciones no existen."] = "The vacation does not exist."
    };

    // Diccionario inverso (inglés -> español), para poder volver al español
    private static readonly Dictionary<string, string> _enAEs = _esAEn
        .GroupBy(par => par.Value)
        .ToDictionary(grupo => grupo.Key, grupo => grupo.First().Key);

    // Cambia el idioma y avisa a todas las ventanas abiertas
    public static void Cambiar(string codigo)
    {
        if (codigo == Actual) return;
        Actual = codigo;
        IdiomaCambiado?.Invoke();
    }

    // Traduce un texto escrito en español (si el idioma es inglés)
    public static string T(string texto)
    {
        if (EsEspanol || string.IsNullOrEmpty(texto)) return texto;
        return _esAEn.TryGetValue(texto, out string? ingles) ? ingles : texto;
    }

    // Devuelve el texto en español aunque lo que se vea sea inglés (para guardar o comparar)
    public static string Canonico(string texto)
    {
        if (EsEspanol || string.IsNullOrEmpty(texto)) return texto;
        return _enAEs.TryGetValue(texto, out string? español) ? español : texto;
    }

    // Llena una lista desplegable con los valores en español, mostrándolos traducidos
    public static void LlenarCombo(ComboBox combo, params string[] valoresEspanol)
    {
        int indice = combo.SelectedIndex;
        combo.Items.Clear();
        foreach (string valor in valoresEspanol)
            combo.Items.Add(T(valor));
        combo.SelectedIndex = indice >= 0 ? indice : 0;
    }

    // Cada ventana llama a esto UNA vez en su constructor
    public static void Registrar(Form formulario, Action? textosDinamicos = null)
    {
        Action aplicar = () =>
        {
            Traducir(formulario);
            textosDinamicos?.Invoke();
        };

        IdiomaCambiado += aplicar;
        formulario.FormClosed += (s, e) => IdiomaCambiado -= aplicar;
        aplicar();
    }

    // ---------- Traducción automática de una ventana ----------
    private static void Traducir(Form formulario)
    {
        formulario.Text = Convertir(formulario.Text);
        TraducirControles(formulario.Controls);
    }

    private static void TraducirControles(Control.ControlCollection controles)
    {
        foreach (Control control in controles)
        {
            switch (control)
            {
                case Label or ButtonBase or GroupBox:        // etiquetas, botones, casillas
                    control.Text = Convertir(control.Text);
                    break;
                case ToolStrip barra:                        // menús y barra de estado
                    TraducirItems(barra.Items);
                    break;
                case DataGridView tabla:                     // cabeceras de las tablas
                    foreach (DataGridViewColumn columna in tabla.Columns)
                        columna.HeaderText = Convertir(columna.HeaderText);
                    break;
            }

            if (control.HasChildren)
                TraducirControles(control.Controls);
        }
    }

    private static void TraducirItems(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            item.Text = Convertir(item.Text);
            if (item is ToolStripDropDownItem desplegable)
                TraducirItems(desplegable.DropDownItems);
        }
    }

    // Busca el texto en el diccionario (ignora el "&" de las teclas rápidas del menú)
    private static string Convertir(string? texto)
    {
        if (string.IsNullOrEmpty(texto)) return texto ?? "";

        var mapa = EsEspanol ? _enAEs : _esAEn;
        bool conAtajo = texto.Contains('&');
        string limpio = texto.Replace("&", "");

        if (!mapa.TryGetValue(limpio, out string? traducido)) return texto;
        return conAtajo ? "&" + traducido : traducido;
    }
}