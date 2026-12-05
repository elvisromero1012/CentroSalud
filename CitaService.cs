using System.Globalization;
using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class CitaService : ICitaService
{
    private readonly IGenericRepository<Medico> _repositorioMedicos;
    private readonly IGenericRepository<Paciente> _repositorioPacientes;
    private readonly ICitaRepository _repositorioCitas;

    public CitaService(
        IGenericRepository<Medico> repositorioMedicos,
        IGenericRepository<Paciente> repositorioPacientes,
        ICitaRepository repositorioCitas)
    {
        _repositorioMedicos = repositorioMedicos;
        _repositorioPacientes = repositorioPacientes;
        _repositorioCitas = repositorioCitas;
    }

    public async Task<Cita> RegistrarAsync(Cita modelo)
    {
        if (modelo.IdPaciente <= 0)
            throw new ArgumentException("Debe seleccionar un paciente.");
        if (modelo.IdMedico <= 0)
            throw new ArgumentException("Debe seleccionar un médico.");
        if (string.IsNullOrWhiteSpace(modelo.Motivo))
            throw new ArgumentException("El motivo de la cita es obligatorio.");
        if (modelo.FechaHora <= DateTime.Now)
            throw new ArgumentException("La fecha y hora de la cita deben ser futuras.");

        Paciente? paciente = await _repositorioPacientes.GetAsync(p =>
            p.IdPaciente == modelo.IdPaciente && p.Activo);
        if (paciente == null)
            throw new KeyNotFoundException("El paciente no existe o está inactivo.");

        Medico? medico = await _repositorioMedicos.GetAsync(m =>
            m.IdMedico == modelo.IdMedico && m.Activo);
        if (medico == null)
            throw new KeyNotFoundException("El médico no existe o está inactivo.");

        // El repositorio valida que el médico esté libre y genera el número de cita
        return await _repositorioCitas.RegistrarCitaAsync(modelo);
    }

    public async Task<Cita> DetalleAsync(string numeroCita)
    {
        IQueryable<Cita> consulta = await _repositorioCitas.GetAllAsync(c => c.NumeroCita == numeroCita);

        Cita? cita = await consulta
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
                .ThenInclude(m => m!.Especialidad)
            .FirstOrDefaultAsync();

        if (cita == null)
            throw new KeyNotFoundException("No se encontró una cita con ese número.");

        return cita;
    }

    // Si viene el número de cita, busca por él; si no, filtra por rango de fechas (dd/MM/yyyy)
    public async Task<List<Cita>> HistorialAsync(string? numeroCita, string? fechaInicio, string? fechaFin)
    {
        IQueryable<Cita> consulta = await _repositorioCitas.GetAllAsync();

        IQueryable<Cita> conDatos = consulta
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
                .ThenInclude(m => m!.Especialidad);

        if (!string.IsNullOrWhiteSpace(numeroCita))
        {
            return await conDatos.Where(c => c.NumeroCita == numeroCita).ToListAsync();
        }

        CultureInfo cultura = new CultureInfo("es-DO");

        if (!DateTime.TryParseExact(fechaInicio, "dd/MM/yyyy", cultura, DateTimeStyles.None, out DateTime inicio) ||
            !DateTime.TryParseExact(fechaFin, "dd/MM/yyyy", cultura, DateTimeStyles.None, out DateTime fin))
        {
            throw new FormatException("Las fechas deben tener el formato dd/MM/yyyy.");
        }

        return await conDatos
            .Where(c => c.FechaHora.Date >= inicio.Date && c.FechaHora.Date <= fin.Date)
            .OrderBy(c => c.FechaHora)
            .ToListAsync();
    }

    public async Task<List<Cita>> ReporteAsync(DateTime fechaInicio, DateTime fechaFin)
    {
        if (fechaFin.Date < fechaInicio.Date)
            throw new ArgumentException("La fecha final no puede ser anterior a la inicial.");

        return await _repositorioCitas.ReporteCitasAsync(fechaInicio, fechaFin);
    }

    public async Task<bool> CancelarAsync(int idCita)
    {
        Cita? cita = await _repositorioCitas.GetAsync(c => c.IdCita == idCita);
        if (cita == null)
            throw new KeyNotFoundException("La cita no existe.");
        if (cita.Estado == "Atendida")
            throw new InvalidOperationException("No se puede cancelar una cita que ya fue atendida.");

        cita.Estado = "Cancelada";
        return await _repositorioCitas.UpdateAsync(cita);
    }

    public async Task<List<Medico>> ObtenerMedicosAsync(string criterio)
    {
        IQueryable<Medico> consulta = await _repositorioMedicos.GetAllAsync(m =>
            m.Activo &&
            (m.Cedula.Contains(criterio) ||
             m.Nombres.Contains(criterio) ||
             m.Apellidos.Contains(criterio)));

        return await consulta.Include(m => m.Especialidad).ToListAsync();
    }

    public async Task<List<Paciente>> ObtenerPacientesAsync(string criterio)
    {
        IQueryable<Paciente> consulta = await _repositorioPacientes.GetAllAsync(p =>
            p.Activo &&
            (p.Cedula.Contains(criterio) ||
             p.Nombres.Contains(criterio) ||
             p.Apellidos.Contains(criterio)));

        return await consulta.ToListAsync();
    }
}
