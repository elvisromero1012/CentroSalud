using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface IVacacionService
{
    // tipoPersona es "Médico" o "Empleado"
    Task<List<Vacacion>> ListaAsync(string tipoPersona, int idPersona);
    Task<Vacacion> CrearAsync(Vacacion modelo);
    Task<bool> EliminarAsync(int idVacacion);
}
