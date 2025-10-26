using IAParty.Domain.DI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IAParty.UI
{
    internal static class Program
    {
        const string Appsettings = "appsettings.json";

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using var host = CreateHostBuilder().Build();
            host.Start();

            var frmMain = host.Services.GetRequiredService<FrmMain>();
            Application.Run(frmMain);

            host.StopAsync().GetAwaiter().GetResult();
        }

        static IHostBuilder CreateHostBuilder()
        {
            return Host.CreateDefaultBuilder().ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile(Appsettings, optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddDependencies();

                services.AddTransient<FrmMain>();
                services.AddTransient<FrmCall>();
                services.AddTransient<FrmPersona>();
                services.AddTransient<FrmProfile>();
            });
        }
    }
}