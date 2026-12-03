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
        // Base de datos: la cadena de conexión se lee de appsettings.json
        services.AddDbContext<DbCentroSaludContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("cadenaSQL")));

        // Repositorios (capa DAL)
        services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddTransient<ICitaRepository, CitaRepository>();

        // Servicios (capa BLL)
        services.AddScoped<IEspecialidadService, EspecialidadService>();
        services.AddScoped<IMedicoService, MedicoService>();
        services.AddScoped<IPacienteService, PacienteService>();
        services.AddScoped<IEmpleadoService, EmpleadoService>();
        services.AddScoped<ICitaService, CitaService>();
    }
}