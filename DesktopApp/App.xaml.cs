using D365Apis.Configuration;
using D365Apis.DependencyInjection;
using DesktopApp.InjectionService;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Muslim.Application.D365;
using Muslim.Application.Users;
using Muslim.Data.EFCore.Sqlite;
using Muslim.GenericRepository.Repositories;
using Muslim.Helpers;
using Muslim.IGenericRepository;
using PointOfSale.Integration.Services;

namespace DesktopApp;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{

    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Service registrations
                services.AddAutoScoped();
                services.AutoInjectedServices();
                services.ConfigureValidator();
                services.AddSingleton<IPointOfSaleService, PointOfSaleService>();
                services.AddSingleton<ID365InfoAccessor, D365InfoAccessor>();
                services.AddScoped<ICurrentUser, CurrentUserHelper>();
                services.AddTransient(typeof(IRepository<>), typeof(Repository<>));
                services.AddD365Apis(context.Configuration);


                services.AddDbContext<SqliteDbContext>(options =>
                {
                    var configuration = context.Configuration;
                    var sqliteConnection = configuration.GetConnectionString("SqliteConnection");
                    options.UseSqlite(sqliteConnection);
                });

                services.ConfigureInjectExtensions();

                BaseRepository.SetDbContext<SqliteDbContext>();
                // Window injection
                services.AddSingleton<MainWindow>();

            })
            .Build();

        using var scope = _host.Services.CreateScope();
        var sqliteDb = scope.ServiceProvider.GetRequiredService<SqliteDbContext>();
        sqliteDb.Database.Migrate();
        sqliteDb.Database.EnsureCreated();


        // Show the MainWindow on startup
        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.WindowState = WindowState.Maximized; // Set the window state to maximized
        mainWindow.Show();
        Application.Current.MainWindow = mainWindow;
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }
}

























