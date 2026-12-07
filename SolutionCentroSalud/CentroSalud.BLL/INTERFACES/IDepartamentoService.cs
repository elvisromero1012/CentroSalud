using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface IDepartamentoService
{
    Task<List<Departamento>> ListaAsync();
    Task<Departamento> CrearAsync(Departamento modelo);
    Task<bool> EditarAsync(Departamento modelo);
    Task<bool> EliminarAsync(int idDepartamento);
}