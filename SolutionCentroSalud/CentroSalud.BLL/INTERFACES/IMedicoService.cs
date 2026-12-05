using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface IMedicoService
{
    Task<List<Medico>> ListaAsync(string criterio = "");
    Task<Medico> CrearAsync(Medico modelo);
    Task<bool> EditarAsync(Medico modelo);
    Task<bool> EliminarAsync(int idMedico);
}
