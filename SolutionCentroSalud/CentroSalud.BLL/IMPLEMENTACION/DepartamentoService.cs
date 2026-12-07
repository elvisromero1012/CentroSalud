using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class DepartamentoService : IDepartamentoService
{
    private readonly IGenericRepository<Departamento> _repositorio;
    private readonly IGenericRepository<Empleado> _repositorioEmpleados;

    public DepartamentoService(
        IGenericRepository<Departamento> repositorio,
        IGenericRepository<Empleado> repositorioEmpleados)
    {
        _repositorio = repositorio;
        _repositorioEmpleados = repositorioEmpleados;
    }

    public async Task<List<Departamento>> ListaAsync()
    {
        IQueryable<Departamento> consulta = await _repositorio.GetAllAsync();
        return await consulta.OrderBy(d => d.Nombre).ToListAsync();
    }

    public async Task<Departamento> CrearAsync(Departamento modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Nombre))
            throw new ArgumentException("El nombre del departamento es obligatorio.");

        Departamento? existente = await _repositorio.GetAsync(d => d.Nombre == modelo.Nombre);
        if (existente != null)
            throw new InvalidOperationException("Ya existe un departamento con ese nombre.");

        return await _repositorio.AddAsync(modelo);
    }

    public async Task<bool> EditarAsync(Departamento modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Nombre))
            throw new ArgumentException("El nombre del departamento es obligatorio.");

        Departamento? existente = await _repositorio.GetAsync(d => d.IdDepartamento == modelo.IdDepartamento);
        if (existente == null)
            throw new KeyNotFoundException("El departamento no existe.");

        existente.Nombre = modelo.Nombre;
        existente.Descripcion = modelo.Descripcion;
        existente.Activo = modelo.Activo;

        return await _repositorio.UpdateAsync(existente);
    }

    public async Task<bool> EliminarAsync(int idDepartamento)
    {
        Departamento? existente = await _repositorio.GetAsync(d => d.IdDepartamento == idDepartamento);
        if (existente == null)
            throw new KeyNotFoundException("El departamento no existe.");

        IQueryable<Empleado> empleados = await _repositorioEmpleados.GetAllAsync(e => e.IdDepartamento == idDepartamento);
        if (await empleados.AnyAsync())
            throw new InvalidOperationException("No se puede eliminar el departamento porque tiene empleados asociados.");

        return await _repositorio.DeleteAsync(existente);
    }
}