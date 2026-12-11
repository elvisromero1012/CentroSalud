using CentroSalud.Entity;

namespace CentroSalud.BLL.Interfaces;

public interface IHorarioService
{
    Task<List<Horario>> ListaAsync(int idMedico);
    Task<Horario> GuardarAsync(Horario modelo);   // crea el horario del día, o lo reemplaza si ya existía
    Task<bool> EliminarAsync(int idHorario);
}
