using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface ISustitucionService
{
    Task<List<Sustitucion>> ListaAsync(int idMedico);
    Task<Sustitucion?> ActualAsync(int idMedico);                      // la sustitución en curso, o null
    Task<Sustitucion> DarDeAltaAsync(int idMedico, DateTime fechaAlta);
    Task<bool> DarDeBajaAsync(int idMedico, DateTime fechaBaja);
    Task<bool> EliminarAsync(int idSustitucion);
}
