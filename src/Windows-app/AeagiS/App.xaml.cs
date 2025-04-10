using AeagiS.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Diagnostics;
using System.IO;

namespace AeagiS;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // 1. Инициализация БД
        var dbFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AeagiS");
        Directory.CreateDirectory(dbFolder);

        var dbPath = Path.Combine(dbFolder, "local.db");
        DatabaseHelper.InitializeDatabase($"Data Source={dbPath};Pooling=False;");

        // 2. Базовая инициализация WPF
        base.OnStartup(e);

        // 3. Регистрация сервисов
        var services = new ServiceCollection();
        services.AddSingleton<IAuthService, LocalAuthService>();

        var provider = services.BuildServiceProvider();
        Resources.Add("Services", provider);
    }

    private void InitializeDatabase()
    {
        // Определяем путь к БД в LocalAppData
        var dbFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AeagiS");

        var dbPath = Path.Combine(dbFolder, "local.db");

        // Создаем папку если не существует
        Directory.CreateDirectory(dbFolder);

        // Настройка подключения с повторными попытками
        var connectionString = $"Data Source={dbPath};Pooling=False;";

        // Переносим существующую БД (если нужно)
        if (!File.Exists(dbPath))
        {
            TryMigrateFromOldLocation(dbPath);
        }

        // Инициализируем БД
        DatabaseHelper.InitializeDatabase(connectionString);
    }

    private void TryMigrateFromOldLocation(string newPath)
    {
        try
        {
            var oldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "local.db");
            if (File.Exists(oldPath))
            {
                File.Copy(oldPath, newPath);
            }
        }
        catch { /* Игнорируем ошибки миграции */ }
    }
}

