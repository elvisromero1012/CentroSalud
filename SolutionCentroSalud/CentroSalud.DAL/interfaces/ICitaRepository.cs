using CentroSalud.Entity;

namespace CentroSalud.DAL.Interfaces;

public interface ICitaRepository : IGenericRepository<Cita>
{
    Task<Cita> RegistrarCitaAsync(Cita cita);
    Task<List<Cita>> ReporteCitasAsync(DateTime fechaInicio, DateTime fechaFin);
}
