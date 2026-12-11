using System.ComponentModel.DataAnnotations;

namespace CentroSalud.Entity;

/// <summary>
/// Un periodo de sustitución de un médico sustituto.
/// Los datos del médico no se borran al terminar: solo se le pone fecha de baja.
/// Un médico puede tener varios periodos (varias altas y varias bajas).
/// Mientras FechaBaja sea null, la sustitución está en curso.
/// </summary>
public class Sustitucion
{
    [Key]
    public int IdSustitucion { get; set; }
    public int IdMedico { get; set; }
    public DateTime FechaAlta { get; set; }
    public DateTime? FechaBaja { get; set; }

    public virtual Medico? Medico { get; set; }
}
