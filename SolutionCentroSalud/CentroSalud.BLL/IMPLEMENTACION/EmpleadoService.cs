using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class EmpleadoService : IEmpleadoService
{
    private readonly IGenericRepository<Empleado> _repositorio;

    public EmpleadoService(IGenericRepository<Empleado> repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Empleado>> ListaAsync(string criterio = "")
    {
        IQueryable<Empleado> consulta = await _repositorio.GetAllAsync(e =>
            e.Cedula.Contains(criterio) ||
            e.Nombres.Contains(criterio) ||
            e.Apellidos.Contains(criterio) ||
            (e.Cargo != null && e.Cargo.Contains(criterio)));

        return await consulta
            .Include(e => e.Departamento)
            .OrderBy(e => e.Apellidos)
            .ToListAsync();
    }

    public async Task<Empleado> CrearAsync(Empleado modelo)
    {
        Validar(modelo);

        Empleado? existente = await _repositorio.GetAsync(e => e.Cedula == modelo.Cedula);
        if (existente != null)
            throw new InvalidOperationException("Ya existe un empleado con esa cédula.");

        return await _repositorio.AddAsync(modelo);
    }

    public async Task<bool> EditarAsync(Empleado modelo)
    {
        Validar(modelo);

        Empleado? existente = await _repositorio.GetAsync(e => e.IdEmpleado == modelo.IdEmpleado);
        if (existente == null)
            throw new KeyNotFoundException("El empleado no existe.");

        Empleado? duplicado = await _repositorio.GetAsync(e =>
            e.Cedula == modelo.Cedula && e.IdEmpleado != modelo.IdEmpleado);
        if (duplicado != null)
            throw new InvalidOperationException("Ya existe otro empleado con esa cédula.");

        existente.Cedula = modelo.Cedula;
        existente.Nombres = modelo.Nombres;
        existente.Apellidos = modelo.Apellidos;
        existente.Cargo = modelo.Cargo;
        existente.Telefono = modelo.Telefono;
        existente.Correo = modelo.Correo;
        existente.Direccion = modelo.Direccion;
        existente.Poblacion = modelo.Poblacion;
        existente.Provincia = modelo.Provincia;
        existente.CodigoPostal = modelo.CodigoPostal;
        existente.NumeroSeguridadSocial = modelo.NumeroSeguridadSocial;
        existente.IdEspecialidad = modelo.IdEspecialidad;
        existente.FechaIngreso = modelo.FechaIngreso;
        existente.IdDepartamento = modelo.IdDepartamento;
        existente.Activo = modelo.Activo;

        return await _repositorio.UpdateAsync(existente);
    }

    public async Task<bool> EliminarAsync(int idEmpleado)
    {
        Empleado? existente = await _repositorio.GetAsync(e => e.IdEmpleado == idEmpleado);
        if (existente == null)
            throw new KeyNotFoundException("El empleado no existe.");

        return await _repositorio.DeleteAsync(existente);
    }

    private static void Validar(Empleado modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Cedula))
            throw new ArgumentException("La cédula del empleado es obligatoria.");
        if (string.IsNullOrWhiteSpace(modelo.Nombres))
            throw new ArgumentException("Los nombres del empleado son obligatorios.");
        if (string.IsNullOrWhiteSpace(modelo.Apellidos))
            throw new ArgumentException("Los apellidos del empleado son obligatorios.");
        if (modelo.IdDepartamento <= 0)
            throw new ArgumentException("Debe seleccionar un departamento.");
        if (modelo.FechaIngreso > DateTime.Today)
            throw new ArgumentException("La fecha de ingreso no puede ser futura.");
    }
}