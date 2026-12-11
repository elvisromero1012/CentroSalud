using CentroSalud.BLL.Implementation;
using CentroSalud.BLL.Interfaces;
using CentroSalud.DAL.Data;
using CentroSalud.DAL.Implementation;
using CentroSalud.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSalud.InversionOfControl;

public static class DependencyInjection
{
    public static void InyectarDependencia(this IServiceCollection services, IConfiguration configuration)
    {
        // Base de datos: la cadena se lee de appsettings.json
        services.AddDbContext<DbCentroSaludContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("cadenaSQL")),
            ServiceLifetime.Transient);

        // Repositorios (DAL)
        services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddTransient<ICitaRepository, CitaRepository>();

        // Servicios (BLL)
        services.AddTransient<IEspecialidadService, EspecialidadService>();
        services.AddTransient<IMedicoService, MedicoService>();
        services.AddTransient<IPacienteService, PacienteService>();
        services.AddTransient<IEmpleadoService, EmpleadoService>();
        services.AddTransient<IDepartamentoService, DepartamentoService>();
        services.AddTransient<ICitaService, CitaService>();
        services.AddTransient<IHorarioService, HorarioService>();
        services.AddTransient<ISustitucionService, SustitucionService>();
        services.AddTransient<IVacacionService, VacacionService>();
    }
}