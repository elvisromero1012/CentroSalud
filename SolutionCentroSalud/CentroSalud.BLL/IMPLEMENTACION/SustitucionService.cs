using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class SustitucionService : ISustitucionService
{
    private readonly IGenericRepository<Sustitucion> _repositorio;
    private readonly IGenericRepository<Medico> _repositorioMedicos;

    public SustitucionService(
        IGenericRepository<Sustitucion> repositorio,
        IGenericRepository<Medico> repositorioMedicos)
    {
        _repositorio = repositorio;
        _repositorioMedicos = repositorioMedicos;
    }

    public async Task<List<Sustitucion>> ListaAsync(int idMedico)
    {
        IQueryable<Sustitucion> consulta =
            await _repositorio.GetAllAsync(s => s.IdMedico == idMedico);

        return await consulta.OrderByDescending(s => s.FechaAlta).ToListAsync();
    }

    // Regla del enunciado: si la última fecha de alta es posterior a la última fecha de baja,
    // el médico está sustituyendo ahora mismo. Devuelve ese periodo, o null si no hay.
    public async Task<Sustitucion?> ActualAsync(int idMedico)
    {
        List<Sustitucion> lista = await ListaAsync(idMedico);
        if (lista.Count == 0) return null;

        DateTime ultimaAlta = lista.Max(s => s.FechaAlta);
        DateTime? ultimaBaja = lista.Max(s => s.FechaBaja);   // null si todavía no tiene ninguna baja

        if (ultimaBaja == null || ultimaAlta > ultimaBaja)
            return lista.First(s => s.FechaAlta == ultimaAlta);

        return null;
    }

    public async Task<Sustitucion> DarDeAltaAsync(int idMedico, DateTime fechaAlta)
    {
        Medico? medico = await _repositorioMedicos.GetAsync(m => m.IdMedico == idMedico);

        if (medico == null)
            throw new KeyNotFoundException("El médico no existe.");

        if (medico.TipoMedico != "Sustituto")
            throw new InvalidOperationException("Solo los médicos sustitutos pueden tener sustituciones.");

        if (await ActualAsync(idMedico) != null)
            throw new InvalidOperationException("Este médico ya tiene una sustitución en curso.");

        // La nueva alta debe ser posterior a la última baja
        List<Sustitucion> lista = await ListaAsync(idMedico);
        DateTime? ultimaBaja = lista.Count == 0 ? null : lista.Max(s => s.FechaBaja);

        if (ultimaBaja != null && fechaAlta.Date <= ultimaBaja.Value.Date)
            throw new InvalidOperationException("La fecha de alta debe ser posterior a la última fecha de baja.");

        return await _repositorio.AddAsync(new Sustitucion
        {
            IdMedico = idMedico,
            FechaAlta = fechaAlta.Date,
            FechaBaja = null
        });
    }

    public async Task<bool> DarDeBajaAsync(int idMedico, DateTime fechaBaja)
    {
        Sustitucion? actual = await ActualAsync(idMedico);

        if (actual == null)
            throw new InvalidOperationException("Este médico no tiene una sustitución en curso.");

        if (fechaBaja.Date < actual.FechaAlta.Date)
            throw new ArgumentException("La fecha de baja no puede ser anterior a la fecha de alta.");

        // Se busca de nuevo (con seguimiento) para poder modificarla
        Sustitucion? existente = await _repositorio.GetAsync(s => s.IdSustitucion == actual.IdSustitucion);

        if (existente == null)
            throw new KeyNotFoundException("La sustitución no existe.");

        existente.FechaBaja = fechaBaja.Date;
        return await _repositorio.UpdateAsync(existente);
    }

    public async Task<bool> EliminarAsync(int idSustitucion)
    {
        Sustitucion? existente = await _repositorio.GetAsync(s => s.IdSustitucion == idSustitucion);

        if (existente == null)
            throw new KeyNotFoundException("La sustitución no existe.");

        return await _repositorio.DeleteAsync(existente);
    }
}
