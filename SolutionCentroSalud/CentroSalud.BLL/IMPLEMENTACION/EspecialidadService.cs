using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class EspecialidadService : IEspecialidadService
{
    private readonly IGenericRepository<Especialidad> _repositorio;
    private readonly IGenericRepository<Medico> _repositorioMedicos;
    private readonly IGenericRepository<Empleado> _repositorioEmpleados;
    private readonly IGenericRepository<Paciente> _repositorioPacientes;

    public EspecialidadService(
        IGenericRepository<Especialidad> repositorio,
        IGenericRepository<Medico> repositorioMedicos,
        IGenericRepository<Empleado> repositorioEmpleados,
        IGenericRepository<Paciente> repositorioPacientes)
    {
        _repositorio = repositorio;
        _repositorioMedicos = repositorioMedicos;
        _repositorioEmpleados = repositorioEmpleados;
        _repositorioPacientes = repositorioPacientes;
    }

    public async Task<List<Especialidad>> ListaAsync()
    {
        IQueryable<Especialidad> consulta = await _repositorio.GetAllAsync();
        return await consulta.OrderBy(e => e.Nombre).ToListAsync();
    }

    public async Task<Especialidad> CrearAsync(Especialidad modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Nombre))
            throw new ArgumentException("El nombre de la especialidad es obligatorio.");

        Especialidad? existente = await _repositorio.GetAsync(e => e.Nombre == modelo.Nombre);
        if (existente != null)
            throw new InvalidOperationException("Ya existe una especialidad con ese nombre.");

        return await _repositorio.AddAsync(modelo);
    }

    public async Task<bool> EditarAsync(Especialidad modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Nombre))
            throw new ArgumentException("El nombre de la especialidad es obligatorio.");

        Especialidad? existente = await _repositorio.GetAsync(e => e.IdEspecialidad == modelo.IdEspecialidad);
        if (existente == null)
            throw new KeyNotFoundException("La especialidad no existe.");

        existente.Nombre = modelo.Nombre;
        existente.Descripcion = modelo.Descripcion;
        existente.Activo = modelo.Activo;
        existente.TipoPersona = modelo.TipoPersona;

        return await _repositorio.UpdateAsync(existente);
    }

    public async Task<bool> EliminarAsync(int idEspecialidad)
    {
        Especialidad? existente = await _repositorio.GetAsync(e => e.IdEspecialidad == idEspecialidad);
        if (existente == null)
            throw new KeyNotFoundException("La especialidad no existe.");

        IQueryable<Medico> medicos = await _repositorioMedicos.GetAllAsync(m => m.IdEspecialidad == idEspecialidad);
        if (await medicos.AnyAsync())
            throw new InvalidOperationException("No se puede eliminar porque tiene médicos asociados.");

        IQueryable<Empleado> empleados = await _repositorioEmpleados.GetAllAsync(e => e.IdEspecialidad == idEspecialidad);
        if (await empleados.AnyAsync())
            throw new InvalidOperationException("No se puede eliminar porque tiene empleados asociados.");

        IQueryable<Paciente> pacientes = await _repositorioPacientes.GetAllAsync(p => p.IdEspecialidad == idEspecialidad);
        if (await pacientes.AnyAsync())
            throw new InvalidOperationException("No se puede eliminar porque tiene pacientes asociados.");

        return await _repositorio.DeleteAsync(existente);
    }
}