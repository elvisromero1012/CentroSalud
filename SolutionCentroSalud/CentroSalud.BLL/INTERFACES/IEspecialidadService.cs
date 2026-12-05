using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface IEspecialidadService
{
    Task<List<Especialidad>> ListaAsync();
    Task<Especialidad> CrearAsync(Especialidad modelo);
    Task<bool> EditarAsync(Especialidad modelo);
    Task<bool> EliminarAsync(int idEspecialidad);
}
