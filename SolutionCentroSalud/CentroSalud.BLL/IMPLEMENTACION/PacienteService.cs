using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class PacienteService : IPacienteService
{
    private readonly IGenericRepository<Paciente> _repositorio;
    private readonly IGenericRepository<Cita> _repositorioCitas;

    public PacienteService(
        IGenericRepository<Paciente> repositorio,
        IGenericRepository<Cita> repositorioCitas)
    {
        _repositorio = repositorio;
        _repositorioCitas = repositorioCitas;
    }

    public async Task<List<Paciente>> ListaAsync(string criterio = "")
    {
        IQueryable<Paciente> consulta = await _repositorio.GetAllAsync(p =>
            p.Cedula.Contains(criterio) ||
            p.Nombres.Contains(criterio) ||
            p.Apellidos.Contains(criterio) ||
            (p.Telefono != null && p.Telefono.Contains(criterio)));

        return await consulta.OrderBy(p => p.Apellidos).ToListAsync();
    }

    public async Task<Paciente> CrearAsync(Paciente modelo)
    {
        Validar(modelo);

        Paciente? existente = await _repositorio.GetAsync(p => p.Cedula == modelo.Cedula);
        if (existente != null)
            throw new InvalidOperationException("Ya existe un paciente con esa cédula.");

        return await _repositorio.AddAsync(modelo);
    }

    public async Task<bool> EditarAsync(Paciente modelo)
    {
        Validar(modelo);

        Paciente? existente = await _repositorio.GetAsync(p => p.IdPaciente == modelo.IdPaciente);
        if (existente == null)
            throw new KeyNotFoundException("El paciente no existe.");

        Paciente? duplicado = await _repositorio.GetAsync(p =>
            p.Cedula == modelo.Cedula && p.IdPaciente != modelo.IdPaciente);
        if (duplicado != null)
            throw new InvalidOperationException("Ya existe otro paciente con esa cédula.");

        existente.Cedula = modelo.Cedula;
        existente.Nombres = modelo.Nombres;
        existente.Apellidos = modelo.Apellidos;
        existente.FechaNacimiento = modelo.FechaNacimiento;
        existente.Sexo = modelo.Sexo;
        existente.Telefono = modelo.Telefono;
        existente.Direccion = modelo.Direccion;
        existente.Correo = modelo.Correo;
        existente.CodigoPostal = modelo.CodigoPostal;
        existente.NumeroSeguridadSocial = modelo.NumeroSeguridadSocial;
        existente.IdMedico = modelo.IdMedico;
        existente.IdEspecialidad = modelo.IdEspecialidad;
        existente.TipoSangre = modelo.TipoSangre;
        existente.Seguro = modelo.Seguro;
        existente.ContactoEmergencia = modelo.ContactoEmergencia;
        existente.Activo = modelo.Activo;

        return await _repositorio.UpdateAsync(existente);
    }

    public async Task<bool> EliminarAsync(int idPaciente)
    {
        Paciente? existente = await _repositorio.GetAsync(p => p.IdPaciente == idPaciente);
        if (existente == null)
            throw new KeyNotFoundException("El paciente no existe.");

        IQueryable<Cita> citas = await _repositorioCitas.GetAllAsync(c => c.IdPaciente == idPaciente);
        if (await citas.AnyAsync())
            throw new InvalidOperationException("No se puede eliminar el paciente porque tiene citas registradas.");

        return await _repositorio.DeleteAsync(existente);
    }

    private static void Validar(Paciente modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Cedula))
            throw new ArgumentException("La cédula del paciente es obligatoria.");
        if (string.IsNullOrWhiteSpace(modelo.Nombres))
            throw new ArgumentException("Los nombres del paciente son obligatorios.");
        if (string.IsNullOrWhiteSpace(modelo.Apellidos))
            throw new ArgumentException("Los apellidos del paciente son obligatorios.");
        if (modelo.FechaNacimiento == default)
            throw new ArgumentException("Debe indicar la fecha de nacimiento.");
        if (modelo.FechaNacimiento > DateTime.Today)
            throw new ArgumentException("La fecha de nacimiento no puede ser futura.");
    }
}