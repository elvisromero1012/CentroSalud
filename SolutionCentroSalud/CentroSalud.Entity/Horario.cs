using System.ComponentModel.DataAnnotations;

namespace CentroSalud.Entity;

/// <summary>Horario de consulta de un médico en un día de la semana (un médico tiene hasta 7 horarios).</summary>
public class Horario
{
    [Key]
    public int IdHorario { get; set; }
    public int IdMedico { get; set; }

    // 1 = lunes, 2 = martes ... 7 = domingo
    public int DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }

    // Enlace: el médico dueño de este horario
    public virtual Medico? Medico { get; set; }
}
