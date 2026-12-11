using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class VacacionService : IVacacionService
{
    private readonly IGenericRepository<Vacacion> _repositorio;

    public VacacionService(IGenericRepository<Vacacion> repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Vacacion>> ListaAsync(string tipoPersona, int idPersona)
    {
        IQueryable<Vacacion> consulta = tipoPersona == "Médico"
            ? await _repositorio.GetAllAsync(v => v.IdMedico == idPersona)
            : await _repositorio.GetAllAsync(v => v.IdEmpleado == idPersona);

        return await consulta.OrderByDescending(v => v.FechaInicio).ToListAsync();
    }

    public async Task<Vacacion> CrearAsync(Vacacion modelo)
    {
        // Debe pertenecer a un médico o a un empleado, nunca a los dos
        if ((modelo.IdMedico == null) == (modelo.IdEmpleado == null))
            throw new ArgumentException("Debe seleccionar una persona.");

        if (modelo.FechaFin.Date < modelo.FechaInicio.Date)
            throw new ArgumentException("La fecha de fin no puede ser anterior a la fecha de inicio.");

        modelo.FechaInicio = modelo.FechaInicio.Date;
        modelo.FechaFin = modelo.FechaFin.Date;

        // No puede cruzarse con otras vacaciones de la misma persona
        List<Vacacion> existentes = modelo.IdMedico != null
            ? await ListaAsync("Médico", modelo.IdMedico.Value)
            : await ListaAsync("Empleado", modelo.IdEmpleado!.Value);

        bool seCruza = existentes.Any(v =>
            v.FechaInicio.Date <= modelo.FechaFin && v.FechaFin.Date >= modelo.FechaInicio);

        if (seCruza)
            throw new InvalidOperationException("Ya tiene vacaciones registradas en esas fechas.");

        return await _repositorio.AddAsync(modelo);
    }

    public async Task<bool> EliminarAsync(int idVacacion)
    {
        Vacacion? existente = await _repositorio.GetAsync(v => v.IdVacacion == idVacacion);

        if (existente == null)
            throw new KeyNotFoundException("Las vacaciones no existen.");

        return await _repositorio.DeleteAsync(existente);
    }
}
