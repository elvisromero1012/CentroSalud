using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface ICitaService
{
    Task<Cita> RegistrarAsync(Cita modelo);
    Task<Cita> DetalleAsync(string numeroCita);
    Task<List<Cita>> HistorialAsync(string? numeroCita, string? fechaInicio, string? fechaFin);
    Task<List<Cita>> ReporteAsync(DateTime fechaInicio, DateTime fechaFin);
    Task<bool> CancelarAsync(int idCita);
    Task<List<Medico>> ObtenerMedicosAsync(string criterio);
    Task<List<Paciente>> ObtenerPacientesAsync(string criterio);
}
