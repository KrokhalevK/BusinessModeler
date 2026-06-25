using BusinessModeler.ViewModels;
using BusinessModeler.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;

namespace BusinessModeler;

public partial class App : Application
{
    private readonly IHost _host;

    public App()
    {
        _host = Host
            .CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                RegisterServices(services);
            })
            .Build();
    }

    private void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<MainViewModel>();

        services.AddSingleton<MainWindow>();
    }

    protected override async void OnStartup(
        StartupEventArgs e)
    {
        await _host.StartAsync();

        var window =
            _host.Services.GetRequiredService<MainWindow>();

        window.DataContext =
            _host.Services.GetRequiredService<MainViewModel>();

        window.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(
        ExitEventArgs e)
    {
        await _host.StopAsync();

        _host.Dispose();

        base.OnExit(e);
    }
}