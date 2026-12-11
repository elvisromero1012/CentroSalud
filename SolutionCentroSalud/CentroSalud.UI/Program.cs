using CentroSalud.InversionOfControl;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSalud.UI;

internal static class Program
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;
    public static IConfiguration Configuration { get; private set; } = null!;

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();
        services.InyectarDependencia(Configuration);

        // Formularios: cada formulario nuevo se registra aquí
        services.AddTransient<FrmMenu>();
        services.AddTransient<FrmEspecialidad>();
        services.AddTransient<FrmHorarios>();
        services.AddTransient<FrmSustituciones>();
        services.AddTransient<FrmVacaciones>();

        ServiceProvider = services.BuildServiceProvider();

        Application.Run(ServiceProvider.GetRequiredService<FrmMenu>());
    }
}