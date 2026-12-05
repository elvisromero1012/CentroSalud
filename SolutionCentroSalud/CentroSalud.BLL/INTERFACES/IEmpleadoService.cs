using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface IEmpleadoService
{
    Task<List<Empleado>> ListaAsync(string criterio = "");
    Task<Empleado> CrearAsync(Empleado modelo);
    Task<bool> EditarAsync(Empleado modelo);
    Task<bool> EliminarAsync(int idEmpleado);
}