using AeagiS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace AeagiS;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Регистрация сервисов
        var services = new ServiceCollection();
        services.AddSingleton<IAuthService, LocalAuthService>();

        var provider = services.BuildServiceProvider();
        Resources.Add("Services", provider);
    }
}

