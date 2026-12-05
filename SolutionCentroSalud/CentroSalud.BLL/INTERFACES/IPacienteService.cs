using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface IPacienteService
{
    Task<List<Paciente>> ListaAsync(string criterio = "");
    Task<Paciente> CrearAsync(Paciente modelo);
    Task<bool> EditarAsync(Paciente modelo);
    Task<bool> EliminarAsync(int idPaciente);
}