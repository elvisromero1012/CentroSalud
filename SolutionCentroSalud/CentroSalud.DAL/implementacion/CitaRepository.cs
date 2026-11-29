using CentroSalud.DAL.Data;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.DAL.Implementation;

public class CitaRepository : GenericRepository<Cita>, ICitaRepository
{
    private readonly DbCentroSaludContext _dbContext;

    public CitaRepository(DbCentroSaludContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Cita> RegistrarCitaAsync(Cita cita)
    {
        Cita citaGenerada = new Cita();

        using (var transaction = _dbContext.Database.BeginTransaction())
        {
            try
            {
                // 1. Revisar que el médico no tenga otra cita a esa fecha y hora
                bool ocupado = await _dbContext.Citas.AnyAsync(c =>
                    c.IdMedico == cita.IdMedico &&
                    c.FechaHora == cita.FechaHora &&
                    c.Estado != "Cancelada");

                if (ocupado)
                {
                    throw new InvalidOperationException(
                        "El médico ya tiene una cita en esa fecha y hora.");
                }

                // 2. Buscar el correlativo de las citas (si no existe, se crea)
                NumeroCorrelativo? correlativo = await _dbContext.NumerosCorrelativos
                    .FirstOrDefaultAsync(n => n.Gestion == "Cita");

                if (correlativo == null)
                {
                    correlativo = new NumeroCorrelativo
                    {
                        Gestion = "Cita",
                        UltimoNumero = 0,
                        CantidadDigitos = 6
                    };
                    await _dbContext.NumerosCorrelativos.AddAsync(correlativo);
                }

                correlativo.UltimoNumero = correlativo.UltimoNumero + 1;
                correlativo.FechaActualizacion = DateTime.Now;
                await _dbContext.SaveChangesAsync();

                // 3. Armar el número con ceros a la izquierda (ej.: 000001)
                string ceros = string.Concat(Enumerable.Repeat("0", correlativo.CantidadDigitos));
                string numeroCita = ceros + correlativo.UltimoNumero.ToString();
                numeroCita = numeroCita.Substring(
                    numeroCita.Length - correlativo.CantidadDigitos,
                    correlativo.CantidadDigitos);

                cita.NumeroCita = numeroCita;

                // 4. Guardar la cita
                await _dbContext.Citas.AddAsync(cita);
                await _dbContext.SaveChangesAsync();

                citaGenerada = cita;
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        return citaGenerada;
    }

    public async Task<List<Cita>> ReporteCitasAsync(DateTime fechaInicio, DateTime fechaFin)
    {
        List<Cita> lista = await _dbContext.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
                .ThenInclude(m => m!.Especialidad)
            .Where(c => c.FechaHora.Date >= fechaInicio.Date &&
                        c.FechaHora.Date <= fechaFin.Date)
            .ToListAsync();

        return lista;
    }
}
