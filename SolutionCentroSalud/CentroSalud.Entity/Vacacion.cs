using System.ComponentModel.DataAnnotations;

namespace CentroSalud.Entity;

/// <summary>
/// Periodo de vacaciones de un médico O de un empleado (solo uno de los dos campos Id se usa).
/// No se guarda si ya fueron disfrutadas o no: eso se calcula comparando las fechas con el día de hoy.
/// </summary>
public class Vacacion
{
    [Key]
    public int IdVacacion { get; set; }

    public int? IdMedico { get; set; }
    public int? IdEmpleado { get; set; }

    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public string? Observaciones { get; set; }

    public virtual Medico? Medico { get; set; }
    public virtual Empleado? Empleado { get; set; }
}
