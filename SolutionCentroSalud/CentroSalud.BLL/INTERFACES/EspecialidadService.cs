using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class EspecialidadService : IEspecialidadService
{
    private readonly IGenericRepository<Especialidad> _repositorio;
    private readonly IGenericRepository<Medico> _repositorioMedicos;

    public EspecialidadService(
        IGenericRepository<Especialidad> repositorio,
        IGenericRepository<Medico> repositorioMedicos)
    {
        _repositorio = repositorio;
        _repositorioMedicos = repositorioMedicos;
    }

    public async Task<List<Especialidad>> ListaAsync()
    {
        IQueryable<Especialidad> consulta =
            await _repositorio.GetAllAsync();

        return await consulta.OrderBy(e => e.Nombre).ToListAsync();
    }

    public async Task<Especialidad> CrearAsync(Especialidad modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        Especialidad? existente =
            await _repositorio.GetAsync(e => e.Nombre == modelo.Nombre);

        if (existente != null)
            throw new InvalidOperationException("La especialidad ya existe.");

        return await _repositorio.AddAsync(modelo);
    }

    public async Task<bool> EditarAsync(Especialidad modelo)
    {
        Especialidad? existente =
            await _repositorio.GetAsync(
                e => e.IdEspecialidad == modelo.IdEspecialidad);

        if (existente == null)
            throw new KeyNotFoundException("La especialidad no existe.");

        existente.Nombre = modelo.Nombre;
        existente.Descripcion = modelo.Descripcion;
        existente.Activo = modelo.Activo;

        return await _repositorio.UpdateAsync(existente);
    }

    public async Task<bool> EliminarAsync(int idEspecialidad)
    {
        Especialidad? existente =
            await _repositorio.GetAsync(
                e => e.IdEspecialidad == idEspecialidad);

        if (existente == null)
            throw new KeyNotFoundException("La especialidad no existe.");

        IQueryable<Medico> medicos =
            await _repositorioMedicos.GetAllAsync(
                m => m.IdEspecialidad == idEspecialidad);

        if (await medicos.AnyAsync())
            throw new InvalidOperationException(
                "No se puede eliminar porque tiene médicos asociados.");

        return await _repositorio.DeleteAsync(existente);
    }
}
