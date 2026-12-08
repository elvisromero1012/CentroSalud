using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Interfaces;
using CentroSalud.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentroSalud.BLL.Implementation;

public class MedicoService : IMedicoService
{
    private readonly IGenericRepository<Medico> _repositorio;
    private readonly IGenericRepository<Cita> _repositorioCitas;

    public MedicoService(
        IGenericRepository<Medico> repositorio,
        IGenericRepository<Cita> repositorioCitas)
    {
        _repositorio = repositorio;
        _repositorioCitas = repositorioCitas;
    }

    public async Task<List<Medico>> ListaAsync(string criterio = "")
    {
        IQueryable<Medico> consulta =
            await _repositorio.GetAllAsync(m =>
                m.Cedula.Contains(criterio) ||
                m.Nombres.Contains(criterio) ||
                m.Apellidos.Contains(criterio) ||
                (m.Exequatur != null && m.Exequatur.Contains(criterio)));

        return await consulta
            .Include(m => m.Especialidad)
            .OrderBy(m => m.Apellidos)
            .ToListAsync();
    }

    public async Task<Medico> CrearAsync(Medico modelo)
    {
        Validar(modelo);

        Medico? existente =
            await _repositorio.GetAsync(m => m.Cedula == modelo.Cedula);

        if (existente != null)
            throw new InvalidOperationException(
                "Ya existe un médico con esa cédula.");

        return await _repositorio.AddAsync(modelo);
    }

    public async Task<bool> EditarAsync(Medico modelo)
    {
        Validar(modelo);

        Medico? existente =
            await _repositorio.GetAsync(
                m => m.IdMedico == modelo.IdMedico);

        if (existente == null)
            throw new KeyNotFoundException("El médico no existe.");

        Medico? duplicado =
            await _repositorio.GetAsync(m =>
                m.Cedula == modelo.Cedula &&
                m.IdMedico != modelo.IdMedico);

        if (duplicado != null)
            throw new InvalidOperationException(
                "Ya existe otro médico con esa cédula.");

        existente.Cedula = modelo.Cedula;
        existente.Nombres = modelo.Nombres;
        existente.Apellidos = modelo.Apellidos;
        existente.Exequatur = modelo.Exequatur;
        existente.Telefono = modelo.Telefono;
        existente.Correo = modelo.Correo;
        existente.Direccion = modelo.Direccion;
        existente.Poblacion = modelo.Poblacion;
        existente.Provincia = modelo.Provincia;
        existente.CodigoPostal = modelo.CodigoPostal;
        existente.NumeroSeguridadSocial = modelo.NumeroSeguridadSocial;
        existente.TipoMedico = modelo.TipoMedico;
        existente.IdEspecialidad = modelo.IdEspecialidad;
        existente.UrlFoto = modelo.UrlFoto;
        existente.NombreFoto = modelo.NombreFoto;
        existente.Activo = modelo.Activo;

        return await _repositorio.UpdateAsync(existente);
    }

    public async Task<bool> EliminarAsync(int idMedico)
    {
        Medico? existente =
            await _repositorio.GetAsync(m => m.IdMedico == idMedico);

        if (existente == null)
            throw new KeyNotFoundException("El médico no existe.");

        IQueryable<Cita> citas =
            await _repositorioCitas.GetAllAsync(
                c => c.IdMedico == idMedico);

        if (await citas.AnyAsync())
            throw new InvalidOperationException(
                "No se puede eliminar porque tiene citas registradas.");

        return await _repositorio.DeleteAsync(existente);
    }

    private static void Validar(Medico modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Cedula))
            throw new ArgumentException("La cédula es obligatoria.");

        if (string.IsNullOrWhiteSpace(modelo.Nombres))
            throw new ArgumentException("Los nombres son obligatorios.");

        if (string.IsNullOrWhiteSpace(modelo.Apellidos))
            throw new ArgumentException("Los apellidos son obligatorios.");

        if (modelo.IdEspecialidad <= 0)
            throw new ArgumentException("Debe seleccionar una especialidad.");
    }
}
