using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class HorarioService : IHorarioService
{
    private readonly IGenericRepository<Horario> _repositorio;

    public HorarioService(IGenericRepository<Horario> repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Horario>> ListaAsync(int idMedico)
    {
        IQueryable<Horario> consulta =
            await _repositorio.GetAllAsync(h => h.IdMedico == idMedico);

        return await consulta.OrderBy(h => h.DiaSemana).ToListAsync();
    }

    public async Task<Horario> GuardarAsync(Horario modelo)
    {
        Validar(modelo);

        // Cada médico tiene un solo horario por día: si ya existe, se cambian las horas
        Horario? existente = await _repositorio.GetAsync(h =>
            h.IdMedico == modelo.IdMedico && h.DiaSemana == modelo.DiaSemana);

        if (existente == null)
            return await _repositorio.AddAsync(modelo);

        existente.HoraInicio = modelo.HoraInicio;
        existente.HoraFin = modelo.HoraFin;
        await _repositorio.UpdateAsync(existente);
        return existente;
    }

    public async Task<bool> EliminarAsync(int idHorario)
    {
        Horario? existente = await _repositorio.GetAsync(h => h.IdHorario == idHorario);

        if (existente == null)
            throw new KeyNotFoundException("El horario no existe.");

        return await _repositorio.DeleteAsync(existente);
    }

    private static void Validar(Horario modelo)
    {
        if (modelo.IdMedico <= 0)
            throw new ArgumentException("Debe seleccionar un médico.");

        if (modelo.DiaSemana < 1 || modelo.DiaSemana > 7)
            throw new ArgumentException("El día de la semana no es válido.");

        if (modelo.HoraFin <= modelo.HoraInicio)
            throw new ArgumentException("La hora de fin debe ser posterior a la hora de inicio.");
    }
}
